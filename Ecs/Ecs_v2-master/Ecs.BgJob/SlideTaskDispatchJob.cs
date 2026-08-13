using Ecs.Domain.DaerSsx.Models;
using Ecs.EfCore.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Shared.Config;
using Shared.HttpHelp;
using Shared.Logger.ILogger;
using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Ecs.BgJob
{
    /// <summary>
    /// 滑道/巷道任务下发后台。
    /// 轮询 LocationTasks 中 TaskStatus=待下发 的任务，按创建时间 FIFO 逐个下发 RCS：
    ///  1)（可选）等待下层称重位清空（DispatchCheckWeighEmpty=true 时）；
    ///  2) 绑定 A 点（容器与仓位绑定）；
    ///  3) 创建单向搬运任务（默认模板 F015，A点→SSXX 双层线下层入口）；
    ///  4) 成功后置任务为「执行中」，A/D 库位 RunStatus=select。
    /// 任务完成后由 RCS 回调（CtuCallback taskFinishF015）负责复位库位状态。
    /// </summary>
    public class SlideTaskDispatchJob : IHostedService, IDisposable
    {
        private readonly ILog _logger;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly CancellationTokenSource _cancelSource = new();

        /// <summary>本进程内已成功绑定容器类型3的库位（避免重复绑定导致 RCS 拒绝）。</summary>
        private static readonly ConcurrentDictionary<string, bool> _boundLocations = new();

        /// <summary>任务下发连续失败次数（用于退避，避免高频重试）。</summary>
        private readonly ConcurrentDictionary<string, int> _failCount = new();

        private const string PendingStatus = "待下发";
        private const string ExecutingStatus = "执行中";

        public SlideTaskDispatchJob(ILog logger, IServiceScopeFactory serviceScopeFactory)
        {
            _logger = logger;
            _serviceScopeFactory = serviceScopeFactory;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _ = Task.Run(async () =>
            {
                await Task.Delay(3000).ConfigureAwait(false);
                await WorkAsync().ConfigureAwait(false);
            });
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _cancelSource.Cancel();
            return Task.CompletedTask;
        }

        public void Dispose()
        {
        }

        private async Task WorkAsync()
        {
            var token = _cancelSource.Token;
            while (!token.IsCancellationRequested)
            {
                try
                {
                    LocationTask? pending = await GetOldestPendingTaskAsync(token);
                    if (pending == null)
                    {
                        await Task.Delay(1000, token).ConfigureAwait(false);
                        continue;
                    }

                    Console.WriteLine($"\n时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}，准备下发任务 {pending.TaskCode}（{pending.PointA}->{pending.PointD}）");

                    if (Settings.ConfigData.DispatchCheckWeighEmpty)
                    {
                        await WorkBinScaleReader.WaitUntilWeighPositionEmptyAsync(
                            _logger,
                            token,
                            _ => { },
                            "SlideTaskDispatchJob",
                            GetType().FullName);
                    }

                    // 等待称重位期间任务可能已被取消/删除，重新校验
                    bool stillPending = await IsTaskStillPendingAsync(pending.TaskCode, token);
                    if (!stillPending)
                    {
                        Console.WriteLine($"任务 {pending.TaskCode} 已不在待下发状态，跳过本次下发");
                        continue;
                    }

                    bool ok = await DispatchToRcsAsync(pending);
                    if (ok)
                    {
                        _failCount.TryRemove(pending.TaskCode, out _);
                        Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}，任务 {pending.TaskCode} 已下发 RCS，状态置为执行中");

                        // 等该任务物料通过称重位后再取下一个，避免连续下发导致压料
                        if (Settings.ConfigData.DispatchCheckWeighEmpty)
                        {
                            await WaitForBoxPassWeighAsync(token, pending.TaskCode);
                        }
                    }
                    else
                    {
                        int fails = _failCount.AddOrUpdate(pending.TaskCode, 1, (_, c) => c + 1);
                        int delay = Math.Min(2000 * (1 << Math.Min(fails - 1, 4)), 30000); // 2s→4s→8s→16s→30s 封顶
                        Console.WriteLine($"任务 {pending.TaskCode} 下发 RCS 失败(第{fails}次)，{delay}毫秒后重试");
                        _logger.Error($"SlideTaskDispatchJob：任务 {pending.TaskCode} 下发失败(第{fails}次)", GetType().FullName);
                        await Task.Delay(delay, token).ConfigureAwait(false);
                    }
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.Error($"SlideTaskDispatchJob 异常: {ex.Message}", GetType().FullName);
                    await Task.Delay(2000, token).ConfigureAwait(false);
                }
            }
        }

        /// <summary>
        /// 等上一任务的物料到达称重位并通过（有料→清空），期间不取下一个任务。
        /// 保证同一时刻称重线上只有一个物料，避免连续下发导致压料。
        /// </summary>
        private async Task WaitForBoxPassWeighAsync(CancellationToken token, string taskCode)
        {
            // 阶段1：等称重位有料（该任务的物料到达）
            while (true)
            {
                token.ThrowIfCancellationRequested();
                var w = await WorkBinScaleReader.TryReadWeightSnapshotAsync(_logger, token).ConfigureAwait(false);
                if (!w.HasValue)
                {
                    Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}，任务{taskCode}等待物料到达称重位（读取失败，5秒后重试）");
                    await Task.Delay(5000, token).ConfigureAwait(false);
                    continue;
                }
                if (w.Value > WorkBinScaleReader.WeighPositionEmptyThresholdKg)
                {
                    Console.WriteLine($"任务{taskCode}物料已到达称重位（{w.Value:F1}kg），等待通过");
                    break;
                }
                await Task.Delay(5000, token).ConfigureAwait(false);
            }

            // 阶段2：等物料通过称重位（清空）
            await WorkBinScaleReader.WaitUntilWeighPositionEmptyAsync(
                _logger,
                token,
                _ => { },
                "SlideTaskDispatchJob",
                GetType().FullName).ConfigureAwait(false);

            Console.WriteLine($"任务{taskCode}已通过称重位，可下发下一个任务");
        }

        private async Task<LocationTask?> GetOldestPendingTaskAsync(CancellationToken token)
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<EcsDbContext>();
            return await dbContext.LocationTasks
                .Where(t => t.TaskStatus == PendingStatus)
                .OrderBy(t => t.Id)
                .FirstOrDefaultAsync(token);
        }

        private async Task<bool> IsTaskStillPendingAsync(string taskCode, CancellationToken token)
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<EcsDbContext>();
            return await dbContext.LocationTasks
                .AnyAsync(t => t.TaskCode == taskCode && t.TaskStatus == PendingStatus, token);
        }

        /// <summary>绑定 A 点并下发 F015 单向搬运任务；成功后更新任务与库位状态。</summary>
        private async Task<bool> DispatchToRcsAsync(LocationTask task)
        {
            string startCode = task.PointA ?? string.Empty;
            string endCode = string.IsNullOrWhiteSpace(task.PointD) ? Settings.ConfigData.SSXXCode : task.PointD;

            // 绑定 A 点：已绑定过的库位不再重复绑定，避免 RCS 拒绝重复绑定把任务卡死
            if (!_boundLocations.ContainsKey(startCode))
            {
                var bindResult = await BindAPointAsync(startCode);
                if (!bindResult.Success)
                {
                    if (IsAlreadyBoundError(bindResult.Message))
                    {
                        Console.WriteLine($"库位 {startCode} 在 RCS 已绑定（{bindResult.Message}），视为绑定成功，不再绑定");
                        _boundLocations[startCode] = true;
                    }
                    else
                    {
                        _logger.Error($"绑定 A 点失败: {bindResult.Message}", GetType().FullName);
                        Console.WriteLine($"绑定 A 点失败: {bindResult.Message}");
                        return false;
                    }
                }
                else
                {
                    _boundLocations[startCode] = true;
                    Console.WriteLine($"库位 {startCode} 绑定容器类型3成功");
                }
            }
            else
            {
                Console.WriteLine($"库位 {startCode} 本进程已绑定过，跳过绑定，直接创建任务");
            }

            var result = await CreateRcsTaskLocalAsync(
                reqCode: Guid.NewGuid().ToString("N"),
                taskTyp: Settings.ConfigData.RCSSingleDirectionTaskType ?? "F015",
                ctnrTyp: Settings.ConfigData.RCSContainerType ?? "3",
                userCallCodePath: new[] { startCode + "${05}", endCode + "${05}" },
                taskCode: task.TaskCode,
                boxCode: null);

            if (result.Code != "0")
            {
                _logger.Error($"RCS 单向搬运任务创建失败: Code={result.Code}, Message={result.Message}", GetType().FullName);
                return false;
            }

            try
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<EcsDbContext>();

                var dbTask = await dbContext.LocationTasks
                    .FirstOrDefaultAsync(t => t.TaskCode == task.TaskCode);
                if (dbTask != null && dbTask.TaskStatus == PendingStatus)
                {
                    dbTask.TaskStatus = ExecutingStatus;
                    dbTask.UpdatedAt = DateTime.UtcNow;
                }

                var startLocation = await dbContext.StockLocations
                    .FirstOrDefaultAsync(l => l.LocationCode == startCode);
                if (startLocation != null)
                {
                    startLocation.RunStatus = "select";
                    startLocation.UpdatedAt = DateTime.UtcNow;
                }

                await dbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error($"更新任务/库位状态失败: {ex.Message}", GetType().FullName);
                return false;
            }
        }

        /// <summary>绑定 A 点（容器与仓位绑定，IndBind=1）。返回是否成功及 RCS 返回消息。</summary>
        private async Task<(bool Success, string Message)> BindAPointAsync(string aCode)
        {
            var result = await BindRcsTaskAsync(
                Guid.NewGuid().ToString("N"),
                aCode,
                Settings.ConfigData.RCSContainerType ?? "3",
                aCode,
                null,
                "1");
            if (result.Code != "0")
            {
                _logger.Error($"绑定 A 点失败: {result.Message}", GetType().FullName);
                return (false, result.Message);
            }
            return (true, result.Message);
        }

        /// <summary>判断 RCS 返回是否属于"该库位已绑定容器"类错误（重复绑定视为幂等成功）。</summary>
        private static bool IsAlreadyBoundError(string? message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return false;
            }
            string m = message.ToLowerInvariant();
            return m.Contains("已经绑定") || m.Contains("已占用") || m.Contains("已存在")
                || m.Contains("already bound") || m.Contains("occupied") || m.Contains("exist");
        }

        // 清除某库位的"已绑定"标记（任务完成/复位等场景，使下次下发重新绑定）
        public static void ClearBoundLocation(string? locationCode)
        {
            if (string.IsNullOrWhiteSpace(locationCode))
                return;
            _boundLocations.TryRemove(locationCode, out _);
        }
        private async Task<ResultAgvTaskDto> CreateRcsTaskLocalAsync(string reqCode, string taskTyp, string ctnrTyp, string[] userCallCodePath, string taskCode, string? boxCode)
        {
            var dto = new GenAgvTaskDto
            {
                ReqCode = reqCode,
                ReqTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                ClientCode = "TTECS",
                TaskTyp = taskTyp,
                UserCallCodePath = userCallCodePath,
                TaskCode = taskCode,
                CtnrTyp = ctnrTyp,
                CtnrCode = boxCode
            };

            string cmsserver = Settings.ConfigData.CMSServer ?? "http://localhost:8080";
            string agvEnable = Settings.ConfigData.AGVEnable ?? "false";

            if (agvEnable.Equals("true", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    var response = await RestApi.PostAsync<ResultAgvTaskDto>(
                        cmsserver,
                        "/rcms/services/rest/hikRpcService/genAgvSchedulingTask",
                        dto);
                    _logger.Info($"RCS 任务创建结果: {response.Message}", GetType().FullName);
                    return response;
                }
                catch (Exception ex)
                {
                    _logger.Error($"调用 RCS 接口失败: {ex.Message}", GetType().FullName);
                    return new ResultAgvTaskDto("1", $"调用 RCS 接口失败: {ex.Message}", reqCode, "");
                }
            }

            _logger.Info("AGV 功能未启用，模拟下发成功", GetType().FullName);
            return new ResultAgvTaskDto("0", "成功", reqCode, "");
        }

        private async Task<ResultAgvTaskDto> BindRcsTaskAsync(string reqCode, string stgBinCode, string ctnrTyp, string ctnrCode, string? ctnrNum, string indBind)
        {
            var dto = new BindCtnrAndBinDto
            {
                ReqCode = reqCode,
                ReqTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                ClientCode = "TTECS",
                StgBinCode = stgBinCode,
                CtnrTyp = ctnrTyp,
                CtnrCode = ctnrCode,
                CtnrNum = ctnrNum,
                IndBind = indBind
            };

            string cmsserver = Settings.ConfigData.CMSServer ?? "http://localhost:8080";
            string agvEnable = Settings.ConfigData.AGVEnable ?? "false";

            if (agvEnable.Equals("true", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    var response = await RestApi.PostAsync<ResultAgvTaskDto>(
                        cmsserver,
                        "/rcms/services/rest/hikRpcService/bindCtnrAndBin",
                        dto);
                    _logger.Info($"RCS 绑定结果: {response.Message}", GetType().FullName);
                    return response;
                }
                catch (Exception ex)
                {
                    _logger.Error($"调用 RCS 绑定接口失败: {ex.Message}", GetType().FullName);
                    return new ResultAgvTaskDto("1", $"调用 RCS 接口失败: {ex.Message}", reqCode, "");
                }
            }

            _logger.Info("AGV 功能未启用，模拟绑定成功", GetType().FullName);
            return new ResultAgvTaskDto("0", "成功", reqCode, "");
        }

        public class GenAgvTaskDto
        {
            public string ReqCode { get; set; } = string.Empty;
            public string ReqTime { get; set; } = string.Empty;
            public string ClientCode { get; set; } = string.Empty;
            public string TaskTyp { get; set; } = string.Empty;
            public string[] UserCallCodePath { get; set; } = Array.Empty<string>();
            public string TaskCode { get; set; } = string.Empty;
            public string CtnrTyp { get; set; } = string.Empty;
            public string CtnrCode { get; set; } = string.Empty;
        }

        public class ResultAgvTaskDto
        {
            public ResultAgvTaskDto()
            {
            }

            public ResultAgvTaskDto(string code, string message, string reqCode, string data)
            {
                Code = code;
                Message = message;
                ReqCode = reqCode;
                Data = data;
            }

            public string Code { get; set; } = string.Empty;
            public string Message { get; set; } = string.Empty;
            public string ReqCode { get; set; } = string.Empty;
            public string Data { get; set; } = string.Empty;
        }

        public class BindCtnrAndBinDto
        {
            public string ReqCode { get; set; } = string.Empty;
            public string ReqTime { get; set; } = string.Empty;
            public string ClientCode { get; set; } = string.Empty;
            public string StgBinCode { get; set; } = string.Empty;
            public string CtnrCode { get; set; } = string.Empty;
            public string CtnrTyp { get; set; } = string.Empty;
            public string CtnrNum { get; set; } = string.Empty;
            public string IndBind { get; set; } = string.Empty;
        }
    }
}
