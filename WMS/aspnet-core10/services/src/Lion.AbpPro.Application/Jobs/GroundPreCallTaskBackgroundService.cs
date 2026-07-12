using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using Volo.Abp;
using Volo.Abp.Uow;
using WarehouseManagement.Cells;
using WarehouseManagement.PreCallTasks;
using WarehouseManagement.StockTasks;
using WarehouseManagement.StockTasks.Dto;
using Volo.Abp.Domain.Repositories;

namespace Lion.AbpPro.Jobs
{
    /// <summary>
    /// 地面热翻斗预叫料（precalltaskground）后台服务：
    /// 每5秒检查 93-1-1～93-7-1 是否至少有一个库位「无货且未被选定」，若有则只对「待执行」的第一条地面预叫料
    /// 调用 <see cref="IStockTaskAppService.CreateGroundHotFlipperPrepareAsync"/> 下发（与 StockTasks/createGroundHotFlipperPrepare 一致）。
    /// </summary>
    public class GroundPreCallTaskBackgroundService : BackgroundService
    {
        private static readonly string[] GroundEndCellCodes =
        {
            "93-1-1", "93-2-1", "93-3-1", "93-4-1", "93-5-1", "93-6-1", "93-7-1"
        };

        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<GroundPreCallTaskBackgroundService> _logger;

        public GroundPreCallTaskBackgroundService(
            IServiceProvider serviceProvider,
            ILogger<GroundPreCallTaskBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("GroundPreCallTask后台服务已启动，每5秒检查地面93-1-1～93-7-1空位与precalltaskground未完成任务");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CheckAndExecuteAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "GroundPreCallTask后台服务执行出错");
                    Log.Error(ex, "[GroundPreCallTask后台服务] 执行出错");
                }

                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }

        private async Task CheckAndExecuteAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var unitOfWorkManager = scope.ServiceProvider.GetRequiredService<IUnitOfWorkManager>();

            using var uow = unitOfWorkManager.Begin(requiresNew: true);

            var cellRepository = scope.ServiceProvider.GetRequiredService<ICellRepository>();
            var preCallTaskGroundRepository = scope.ServiceProvider.GetRequiredService<IPreCallTaskGroundRepository>();
            var preCallTaskGroundManager = scope.ServiceProvider.GetRequiredService<PreCallTaskGroundManager>();
            var defaultLocationRepository = scope.ServiceProvider.GetRequiredService<IDefaultLocationRepository>();

            var autoDispatchConfig = await defaultLocationRepository.FirstOrDefaultAsync(
                x => x.LocationName == "热翻斗地面备料自动下发"
            );

            if (autoDispatchConfig == null || autoDispatchConfig.LocationCode != "1")
            {
                Log.Debug($"[GroundPreCallTask后台服务] 热翻斗地面备料自动下发开关未启用 - LocationCode:{(autoDispatchConfig?.LocationCode ?? "null")}，跳过");
                return;
            }

            Log.Debug($"[GroundPreCallTask后台服务] 热翻斗地面备料自动下发开关已启用 - LocationCode:{autoDispatchConfig.LocationCode}");

            var hasUsableEndCell = false;
            foreach (var code in GroundEndCellCodes)
            {
                var cell = await cellRepository.FindByCodeAsync(code);
                if (cell == null)
                {
                    continue;
                }

                if (cell.CellStatus == CellStatus.Nohave && cell.RunStatus != CellRunStatus.Selected)
                {
                    hasUsableEndCell = true;
                    break;
                }
            }

            if (!hasUsableEndCell)
            {
                Log.Debug("[GroundPreCallTask后台服务] 93-1-1～93-7-1 无满足「无货且未被选定」的库位，跳过");
                return;
            }

            Log.Information("[GroundPreCallTask后台服务] 地面终点侧有空闲条件，开始查询待执行的 PreCallTaskGround");

            var waitingTasks = await preCallTaskGroundRepository.GetListAsync(
                predicate: x => x.TaskStatus == PreCallTaskStatus.WaitingExecute,
                includeDetails: false
            );

            if (waitingTasks == null || waitingTasks.Count == 0)
            {
                Log.Debug("[GroundPreCallTask后台服务] 没有待执行的 PreCallTaskGround");
                return;
            }

            var taskToExecute = waitingTasks.OrderBy(x => x.Id).First();

            if (string.IsNullOrWhiteSpace(taskToExecute.ContainerCode))
            {
                Log.Warning($"[GroundPreCallTask后台服务] PreCallTaskGround Id:{taskToExecute.Id} 容器编号为空，跳过");
                return;
            }

            Log.Information($"[GroundPreCallTask后台服务] 待执行 Id:{taskToExecute.Id}，批次:{taskToExecute.BatchNo}，料号:{taskToExecute.MaterialCode}，容器:{taskToExecute.ContainerCode}，调用 CreateGroundHotFlipperPrepareAsync");

            try
            {
                var stockTaskAppService = scope.ServiceProvider.GetRequiredService<IStockTaskAppService>();

                var createInput = new CreateCTUTransferDto
                {
                    BoxCode = taskToExecute.ContainerCode
                };

                var stockTaskResult = await stockTaskAppService.CreateGroundHotFlipperPrepareAsync(createInput);
                Log.Information($"[GroundPreCallTask后台服务] CreateGroundHotFlipperPrepareAsync 成功，StockTaskId:{stockTaskResult.Id}");

                await preCallTaskGroundManager.SetAsExecutingAsync(taskToExecute.Id);
                Log.Information($"[GroundPreCallTask后台服务] PreCallTaskGround Id:{taskToExecute.Id} 已设为执行中");

                await uow.CompleteAsync();
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"[GroundPreCallTask后台服务] 执行 PreCallTaskGround Id:{taskToExecute.Id} 失败，容器:{taskToExecute.ContainerCode}");

                if (ex is UserFriendlyException { Message: { } msg } && msg.Contains("已存在出入库任务"))
                {
                    try
                    {
                        using var fixUow = unitOfWorkManager.Begin(requiresNew: true);
                        await preCallTaskGroundManager.SetAsExecutingAsync(taskToExecute.Id);
                        await fixUow.CompleteAsync();
                        Log.Warning($"[GroundPreCallTask后台服务] 料箱已有未完结出入库任务，已将 PreCallTaskGround Id:{taskToExecute.Id} 标为执行中，避免重复下发");
                    }
                    catch (Exception ex2)
                    {
                        Log.Error(ex2, $"[GroundPreCallTask后台服务] 料箱已有任务时同步执行状态失败 Id:{taskToExecute.Id}");
                    }
                }
            }
        }
    }
}
