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
using WarehouseManagement.PreCallTasks.Aggregates;
using WarehouseManagement.StockTasks;
using WarehouseManagement.StockTasks.Dto;
using WarehouseManagement.StockTasks.Aggregates;
using Volo.Abp.Domain.Repositories;

namespace Lion.AbpPro.Jobs
{
    /// <summary>
    /// 预叫料任务后台服务
    /// 每5秒检查一次库位92-3-1的状态，如果无货且没选定，则执行未完成的PreCallTask
    /// 根据库位92-3-2是否有料箱来决定任务类型：
    /// - 如果92-3-2有料箱，则下达空满交换任务(CreateHCKMTransferAsync)
    /// - 如果92-3-2无料箱，则下达单向搬运任务(CreateCTUTransferAsync)
    /// </summary>
    public class PreCallTaskBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<PreCallTaskBackgroundService> _logger;

        public PreCallTaskBackgroundService(
            IServiceProvider serviceProvider,
            ILogger<PreCallTaskBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("PreCallTask后台服务已启动，每5秒检查一次库位92-3-1状态");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CheckAndExecutePreCallTaskAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "PreCallTask后台服务执行出错");
                    Log.Error(ex, "[PreCallTask后台服务] 执行出错");
                }

                // 等待5秒
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }

        private async Task CheckAndExecutePreCallTaskAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var unitOfWorkManager = scope.ServiceProvider.GetRequiredService<IUnitOfWorkManager>();
            
            // 使用 UnitOfWork 确保 DbContext 生命周期正确
            using var uow = unitOfWorkManager.Begin(requiresNew: true);
            
            // 获取所需的服务
            var cellRepository = scope.ServiceProvider.GetRequiredService<ICellRepository>();
            var preCallTaskRepository = scope.ServiceProvider.GetRequiredService<IPreCallTaskRepository>();
            var preCallTaskManager = scope.ServiceProvider.GetRequiredService<PreCallTaskManager>();
            var defaultLocationRepository = scope.ServiceProvider.GetRequiredService<IDefaultLocationRepository>();

            // 0. 检查热翻斗备料自动下发开关
            var autoDispatchConfig = await defaultLocationRepository.FirstOrDefaultAsync(
                x => x.LocationName == "热翻斗备料自动下发"
            );
            
            if (autoDispatchConfig == null || autoDispatchConfig.LocationCode != "1")
            {
                Log.Debug($"[PreCallTask后台服务] 热翻斗备料自动下发开关未启用 - LocationCode:{(autoDispatchConfig?.LocationCode ?? "null")}，跳过自动下发");
                return;
            }

            Log.Debug($"[PreCallTask后台服务] 热翻斗备料自动下发开关已启用 - LocationCode:{autoDispatchConfig.LocationCode}");

            // 1. 检查库位92-3-1的状态
            var cell = await cellRepository.FindByCodeAsync("92-3-1");
            if (cell == null)
            {
                Log.Debug("[PreCallTask后台服务] 库位92-3-1不存在");
                return;
            }

            // 2. 判断是否为无货且没选定
            // 无货：CellStatus == Nohave
            // 没选定：RunStatus != Selected
            if (cell.CellStatus != CellStatus.Nohave || cell.RunStatus == CellRunStatus.Selected)
            {
                Log.Debug($"[PreCallTask后台服务] 库位92-3-1状态不满足条件 - CellStatus:{cell.CellStatus}, RunStatus:{cell.RunStatus}");
                return;
            }

            Log.Information($"[PreCallTask后台服务] 库位92-3-1满足条件 - CellStatus:{cell.CellStatus}, RunStatus:{cell.RunStatus}，开始查询待执行的PreCallTask");

            // 3. 只处理待执行；执行中/已完成不再自动重复下发
            var waitingTasks = await preCallTaskRepository.GetListAsync(
                predicate: x => x.TaskStatus == PreCallTaskStatus.WaitingExecute,
                includeDetails: false
            );

            if (waitingTasks == null || waitingTasks.Count == 0)
            {
                Log.Debug("[PreCallTask后台服务] 没有待执行的PreCallTask");
                return;
            }

            var taskToExecute = waitingTasks.OrderBy(x => x.Id).First();
            
            // 检查容器编号是否存在
            if (string.IsNullOrWhiteSpace(taskToExecute.ContainerCode))
            {
                Log.Warning($"[PreCallTask后台服务] PreCallTask Id:{taskToExecute.Id} 容器编号为空，跳过执行");
                return;
            }

            Log.Information($"[PreCallTask后台服务] 找到未完成的任务，Id:{taskToExecute.Id}，批次号:{taskToExecute.BatchNo}，料号:{taskToExecute.MaterialCode}，容器编号:{taskToExecute.ContainerCode}，开始执行");

            try
            {
                // 获取StockTaskAppService服务
                var stockTaskAppService = scope.ServiceProvider.GetRequiredService<IStockTaskAppService>();

                // 检查库位92-3-2是否有料箱
                var cell92_3_2 = await cellRepository.FindByCodeAsync("92-3-2");
                if (cell92_3_2 == null)
                {
                    Log.Warning("[PreCallTask后台服务] 库位92-3-2不存在，跳过执行");
                    return;
                }

                var createInput = new CreateCTUTransferDto
                {
                    BoxCode = taskToExecute.ContainerCode
                };

                StockTaskDto stockTaskResult;

                // 根据库位92-3-2是否有料箱来决定调用哪个接口
                if (cell92_3_2.CellStatus == CellStatus.Have || cell92_3_2.CellStatus == CellStatus.Full)
                {
                    // 库位92-3-2有料箱，调用空满交换
                    Log.Information($"[PreCallTask后台服务] 库位92-3-2有料箱(CellStatus:{cell92_3_2.CellStatus})，调用CreateHCKMTransferAsync空满交换，容器编号:{taskToExecute.ContainerCode}");
                    stockTaskResult = await stockTaskAppService.CreateHCKMTransferAsync(createInput);
                    Log.Information($"[PreCallTask后台服务] CreateHCKMTransferAsync调用成功，StockTaskId:{stockTaskResult.Id}");
                }
                else
                {
                    // 库位92-3-2无料箱，调用单向搬运
                    Log.Information($"[PreCallTask后台服务] 库位92-3-2无料箱(CellStatus:{cell92_3_2.CellStatus})，调用CreateCTUTransferAsync单向搬运，容器编号:{taskToExecute.ContainerCode}");
                    stockTaskResult = await stockTaskAppService.CreateCTUTransferAsync(createInput);
                    Log.Information($"[PreCallTask后台服务] CreateCTUTransferAsync调用成功，StockTaskId:{stockTaskResult.Id}");
                }

                // 任务下发成功后，设置为执行中
                await preCallTaskManager.SetAsExecutingAsync(taskToExecute.Id);
                Log.Information($"[PreCallTask后台服务] PreCallTask Id:{taskToExecute.Id} 已设置为执行中");
                
                // 提交 UnitOfWork
                await uow.CompleteAsync();
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"[PreCallTask后台服务] 执行PreCallTask Id:{taskToExecute.Id} 时出错，容器编号:{taskToExecute.ContainerCode}");

                if (ex is UserFriendlyException { Message: { } msg } && msg.Contains("已存在出入库任务"))
                {
                    try
                    {
                        using var fixUow = unitOfWorkManager.Begin(requiresNew: true);
                        await preCallTaskManager.SetAsExecutingAsync(taskToExecute.Id);
                        await fixUow.CompleteAsync();
                        Log.Warning($"[PreCallTask后台服务] 料箱已有未完结出入库任务，已将 PreCallTask Id:{taskToExecute.Id} 标为执行中，避免重复下发");
                    }
                    catch (Exception ex2)
                    {
                        Log.Error(ex2, $"[PreCallTask后台服务] 料箱已有任务时同步执行状态失败 Id:{taskToExecute.Id}");
                    }
                }
            }
        }
    }
}

