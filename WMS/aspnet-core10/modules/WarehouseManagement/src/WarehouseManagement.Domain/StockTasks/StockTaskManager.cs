using Lion.AbpPro.Extension.Customs.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Uow;
using Volo.Abp.Users;
using WarehouseManagement.AgvTasks;
using WarehouseManagement.AgvTasks.Aggregates;
using WarehouseManagement.AgvTasks.Dto;
using WarehouseManagement.Cells;
using WarehouseManagement.Goodss;
using WarehouseManagement.IOControls;
using WarehouseManagement.Plans;
using WarehouseManagement.StockTasks.Aggregates;
using WarehouseManagement.StockTasks.Dto;
using WarehouseManagement.StorageBoxs;
using WarehouseManagement.StorageBoxs.Aggregates;

namespace WarehouseManagement.StockTasks
{
    public class StockTaskManager : StockTaskDomainService
    {
        private readonly IYyPushRepository _yyPushRepository;
        private readonly IStockTaskRepository _stockTaskRepository;
        private readonly IStockTaskDetailRepository _stockTaskDetailRepository;
        private readonly ICellRepository _cellRepository;
        private readonly IIOControlRepository _iOControlRepository;
        private readonly GoodsManager _goodsManager;
        private readonly StorageBoxManager _storageBoxManager;
        private readonly CellManager _cellManager;
        private readonly AgvTaskManager _agvTaskManager;
        private readonly ICurrentUser _currentUser;
        private readonly YongYouApiManager _yongYouApiManager;
        private readonly IStorageBoxDetailRepository _storageBoxDetailRepository;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IDefaultLocationRepository _defaultLocationRepository;
        IServiceProvider _sp;


        //private readonly IDistributedCache<StockTask> _cache;//设置缓存

        //    public StockTaskManager(
        //IStockTaskRepository StockTaskRepository,
        //IDistributedCache<StockTaskDto> cache)
        //    {
        //        _StockTaskRepository = StockTaskRepository;
        //        _cache = cache;
        //    }

        public StockTaskManager(
            IYyPushRepository yyPushRepository,
            IStockTaskRepository stockTaskRepository, ICellRepository cellRepository,IIOControlRepository iOControlRepository
            , GoodsManager goodsManager
            , StorageBoxManager storageBoxManager
            , CellManager cellManager
            , AgvTaskManager agvTaskManager
            , ICurrentUser currentUser
            , IStockTaskDetailRepository stockTaskDetailRepository, YongYouApiManager yongYouApiManager
            , IStorageBoxDetailRepository storageBoxDetailRepository, IHttpClientFactory httpClientFactory, 
            IDefaultLocationRepository defaultLocationRepository, IHost host)
        {
            _yyPushRepository = yyPushRepository;
            _stockTaskRepository = stockTaskRepository;
            _cellRepository = cellRepository;
            _iOControlRepository = iOControlRepository;
            _goodsManager = goodsManager;
            _storageBoxManager = storageBoxManager;
            _cellManager = cellManager;
            _agvTaskManager = agvTaskManager;
            _currentUser = currentUser;
            _stockTaskDetailRepository = stockTaskDetailRepository;
            this._yongYouApiManager = yongYouApiManager;
            _storageBoxDetailRepository = storageBoxDetailRepository;
            _httpClientFactory = httpClientFactory;
            _defaultLocationRepository = defaultLocationRepository;
            _sp = host.Services;
        }

        // 获取配置值的方法
        private async Task<Dictionary<string, string>> GetConfigValuesAsync()
        {
            var configValues = new Dictionary<string, string>();
            
            // 获取U8推送开关
            var defaultu8enable = await _defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "U8推送开关");
            configValues["U8_PUSH_ENABLE"] = defaultu8enable?.LocationCode ?? "0"; // 默认为0不启用

            // 获取部门编号
            var defaultu8dep = await _defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "部门编号");
            configValues["U8DEP"] = defaultu8dep?.LocationCode ?? "";

            // 获取热处理线边仓编码
            var defaultu8rcl = await _defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "热处理线边仓编码");
            configValues["U8RCL"] = defaultu8rcl?.LocationCode ?? "";

            // 获取待基准面线边仓编码
            var defaultu8djzm = await _defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "待基准面线边仓编码");
            configValues["U8DJZM"] = defaultu8djzm?.LocationCode ?? "";

            // 获取基准面线边仓编码
            var defaultu8jzm = await _defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "基准面线边仓编码");
            configValues["U8JZM"] = defaultu8jzm?.LocationCode ?? "";

            // 获取入库类别编码
            var defaultu8rk = await _defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "入库类别编码");
            configValues["U8RK"] = defaultu8rk?.LocationCode ?? "";

            // 获取出库类别编码
            var defaultu8ck = await _defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "出库类别编码");
            configValues["U8CK"] = defaultu8ck?.LocationCode ?? "";

            // 获取U8KEY
            var defaultu8key = await _defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "U8KEY");
            configValues["U8KEY"] = defaultu8key?.LocationCode ?? "";

            // 获取U8SECRET
            var defaultu8secret = await _defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "U8SECRET");
            configValues["U8SECRET"] = defaultu8secret?.LocationCode ?? "";

            return configValues;
        }

        /// <summary>
        /// 创建入库任务
        /// </summary>
        /// <param name="manageTypeCode"></param>
        /// <param name="storageBox"></param>
        /// <param name="storageBoxDetails"></param>
        /// <param name="startCellId"></param>
        /// <param name="endCellId"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        public async Task<StockTask> CreateStockInAsync(string manageTypeCode, StorageBox storageBox, List<StorageBoxDetail> storageBoxDetails, string startCellCode, int endCellId)
        {

            //判断托盘是否存在库位任务
            if (await ValidateStockManageExist(storageBox.StorageBoxBarcode))
            {
                throw new UserFriendlyException(message: "托盘已存在出入库任务");
            }


            var startCell = await _cellRepository.FindByCodeAsync(startCellCode);
            if (startCell == null)
            {
                throw new UserFriendlyException(message: "开始库位编码错误");
            }

            if (startCell.RunStatus != CellRunStatus.Enable)
                throw new UserFriendlyException(message: "开始库位状态错误");

            //startCellCode = startCell.CellCode;

            //startCell.
            string endCellCode = null;
            if (endCellId != 0)
            {
                var endCell = await _cellRepository.FindAsync(endCellId);
                if (endCell.CellStatus != CellStatus.Nohave || endCell.RunStatus != CellRunStatus.Enable)
                    throw new UserFriendlyException(message: "目标库位状态错误");
                endCellCode = endCell.CellCode;
            }
            else
            {
                //分配CTU入库库位
                var endCell = await _cellManager.AllocationCellForCTUInAsync((int)(startCell.WarehouseId));
                if (endCell == null)
                {
                    throw new UserFriendlyException(message: "分配库位失败");
                }
                endCellId = endCell.Id;
                endCellCode = endCell.CellCode;
            }
            Log.Information($"Box:{storageBox.StorageBoxBarcode} CreateStockIn AllocationEndCell endCell {endCellId} {endCellCode}");
            //}
            StockTask entity=null;
            try
            {
                entity = new StockTask(manageTypeCode, storageBox.StorageBoxBarcode, startCell.Id, endCellId, startCell.CellCode, endCellCode);


                foreach (var item in storageBoxDetails)
                {
                    entity.AddDetail(item.Id, item.PlanListId, item.GoodsId, item.GoodsBatchNo, item.Quantity, item.GoodsProperty1, item.GoodsProperty2, null);
                }
                entity = await _stockTaskRepository.InsertAsync(entity,true);


                Log.Debug($"Task:{entity.Id} Box:{storageBox.StorageBoxBarcode} CreateStockIn Inserted StockTaskData: {JsonConvert.SerializeObject(entity)}");
                //entity.SetAsWaitingExecuted();
                await SetAsExecutingAsync(entity.Id);
                Log.Information($"Task:{entity.Id} Box:{storageBox.StorageBoxBarcode} CreateStockIn SetAsWaitingExecuted");



                return entity;
            }
            catch (Exception ex)
            {
                Log.Error($"Box:{storageBox.StorageBoxBarcode} CreateStockIn is fail ErrorMsg: {ex.Message}");
                throw new UserFriendlyException(message: "创建入库任务失败");
            }
            
        }

        /// <summary>
        /// 创建入库任务2  pda入库
        /// </summary>
        /// <param name="manageTypeCode"></param>
        /// <param name="storageBox"></param>
        /// <param name="storageBoxDetails"></param>
        /// <param name="startCellId"></param>
        /// <param name="endCellId"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        /// <param name="excludeCellYLayer4ForAllocation">仅组盘入库 createBindBoxIn：自动分配 CTU 终点时排除 Cell_y=4。</param>
        /// <param name="preferDescendingCellYForAllocation">仅组盘入库 createBindBoxIn：自动分配 CTU 终点时同 z、x 下 Cell_y 从大到小。</param>
        public async Task<StockTask> CreateStockInAsync2(string manageTypeCode, StorageBox storageBox, List<StorageBoxDetail> storageBoxDetails, string startCellCode, int endCellId, string outWarehouse, string inWarehouse,
            bool excludeCellYLayer4ForAllocation = false, bool preferDescendingCellYForAllocation = false)
        {

            //判断托盘是否存在库位任务
            if (await ValidateStockManageExist(storageBox.StorageBoxBarcode))
            {
                throw new UserFriendlyException(message: "托盘已存在出入库任务");
            }


            var startCell = await _cellRepository.FindByCodeAsync(startCellCode);
            if (startCell == null)
            {
                throw new UserFriendlyException(message: "开始库位编码错误");
            }

            if (startCell.RunStatus != CellRunStatus.Enable)
                throw new UserFriendlyException(message: "开始库位状态错误");

            //startCellCode = startCell.CellCode;

            //startCell.
            string endCellCode = null;
            if (endCellId != 0)
            {
                var endCell = await _cellRepository.FindAsync(endCellId);
                if (endCell.CellStatus != CellStatus.Nohave || endCell.RunStatus != CellRunStatus.Enable)
                    throw new UserFriendlyException(message: "目标库位状态错误");
                endCellCode = endCell.CellCode;
            }
            else
            {
                //分配CTU入库库位（组盘/PDA：无预选库位时 z 大优先；可选按物料名称排除第四层或 y 降序）
                var endCell = await _cellManager.AllocationCellForCTUInAsync((int)(startCell.WarehouseId), preferHigherCellZ: true,
                    excludeCellYLayer4: excludeCellYLayer4ForAllocation,
                    preferDescendingCellY: preferDescendingCellYForAllocation);
                if (endCell == null)
                {
                    throw new UserFriendlyException(message: "分配库位失败");
                }
                endCellId = endCell.Id;
                endCellCode = endCell.CellCode;
            }
            Log.Information($"Box:{storageBox.StorageBoxBarcode} CreateStockIn AllocationEndCell endCell {endCellId} {endCellCode}");
            //}
            StockTask entity = null;
            try
            {
                entity = new StockTask(manageTypeCode, storageBox.StorageBoxBarcode, startCell.Id, endCellId, startCell.CellCode, endCellCode);


                foreach (var item in storageBoxDetails)
                {
                    entity.AddDetail(item.Id, item.PlanListId, item.GoodsId, item.GoodsBatchNo, item.Quantity, item.GoodsProperty1, item.GoodsProperty2, null);
                }
                entity = await _stockTaskRepository.InsertAsync(entity, true);


                Log.Debug($"Task:{entity.Id} Box:{storageBox.StorageBoxBarcode} CreateStockIn Inserted StockTaskData: {JsonConvert.SerializeObject(entity)}");
                //entity.SetAsWaitingExecuted();
                await SetAsExecutingAsync(entity.Id);
                Log.Information($"Task:{entity.Id} Box:{storageBox.StorageBoxBarcode} CreateStockIn SetAsWaitingExecuted");




                //查找物料编码
                var storageboxdetailss = storageBoxDetails[0];

                // 在主线程中获取配置值
                var configValues = await GetConfigValuesAsync();

                // 【U8推送】- PDA入库推送
                {
                    // 判断是否启用U8推送（1=启用，0=不启用）
                    bool enableU8Push = configValues.GetValueOrDefault("U8_PUSH_ENABLE", "0") == "1";
                    
                    if (enableU8Push)
                    {
                        _ = Task.Run(async () =>
                        {
                            try
                            {
                                await Task.Delay(500);
                                using var scope = _sp.CreateScope();
                                
                                // 从新的 scope 中获取所有需要的服务
                                var yongYouApiManager = scope.ServiceProvider.GetRequiredService<YongYouApiManager>();
                                
                                await yongYouApiManager.PdaIn_PushToTransferOrderAsyncWithConfig(storageboxdetailss, outWarehouse, inWarehouse, configValues);
                            }
                            catch (Exception ex)
                            {
                                Log.Error($"PDA入库推送失败: {ex.Message}", ex);
                            }
                        });
                    }
                    else
                    {
                        Log.Information("U8推送功能已关闭，跳过PDA入库推送");
                    }
                }

                return entity;
            }
            catch (Exception ex)
            {
                Log.Error($"Box:{storageBox.StorageBoxBarcode} CreateStockIn is fail ErrorMsg: {ex.Message}");
                throw new UserFriendlyException(message: "创建入库任务失败");
            }

        }

        [UnitOfWork]
        public async Task<StockTask> CreateCheckOutAsync(int checkId,StorageBox storageBox, int startCellId, int endCellId,string startCellCode,string endCellCode)
        {
            StockTask entity = new StockTask(ManageType.HpAnnualCheckDown.ToString(), storageBox.StorageBoxBarcode, startCellId, endCellId, startCellCode, endCellCode);
            //盘点任务不创建明细
            //foreach (var item in storageBox.Details)
            //{
            //    entity.AddDetail(item.Id, item.GoodsId, item.Quantity, null);
            //}
            entity.PlanId= checkId;
            return await _stockTaskRepository.InsertAsync(entity);
        }
      
        /// <summary>
        /// 创建出库任务
        /// </summary>
        /// <param name="manageTypeCode"></param>
        /// <param name="storageBox"></param>
        /// <param name="storageBoxDetails"></param>
        /// <param name="startCellId"></param>
        /// <param name="endCellId"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        public async Task<StockTask> CreateStockOutAsync(string manageTypeCode, StorageBox storageBox, List<StorageBoxDetail> storageBoxDetails, int startCellId, int endCellId)
        {

            //判断托盘是否存在库位任务
            if (await ValidateStockManageExist(storageBox.StorageBoxBarcode))
            {
                throw new UserFriendlyException(message: "托盘已存在出入库任务");
            }
            Cell startCell = null;
            //判断托盘库位信息状态
            if (storageBox.CellId == 0)
            {
                throw new UserFriendlyException(message: "托盘不在库位，无法出库");
            }
            else
            {
                startCell = await _cellRepository.FindAsync(storageBox.CellId);
                if (startCell == null)
                {
                    throw new UserFriendlyException(message: "托盘库位信息错误");
                }
                if (startCell.RunStatus != CellRunStatus.Enable)
                    throw new UserFriendlyException(message: "开始库位状态错误");
                if (startCell.CellType == CellType.WallCell)
                    throw new UserFriendlyException(message: "托盘已在出库位");
            }
            Log.Information($"Box:{storageBox.StorageBoxBarcode} CreateStockOut GetStartCell startCell {startCell.Id} {startCell.CellCode}");
            Cell endCell = null;
            if (endCellId != 0)
            {
                endCell = await _cellRepository.FindAsync(endCellId);
                if (endCell == null)
                {
                    throw new UserFriendlyException(message: "库位ID错误");
                }
                if (endCell.CellStatus != CellStatus.Nohave || endCell.RunStatus != CellRunStatus.Enable)
                    throw new UserFriendlyException(message: "目标库位状态错误");
            }
            else
            {
                //分配分拨墙出库位置
                //endCell = await _cellManager.AllocationCellForEmptyCTUOutAsync((int)(startCell.WarehouseId));
                //Log.Information($"Box:{storageBox.StorageBoxBarcode} CreateStockOut AllocationEndCell endCell {endCell.Id} {endCell.CellCode}");
                if (endCell == null)
                {
                    throw new UserFriendlyException(message: "分配库位失败");
                }
            }
            try
            {
                var entity = new StockTask(manageTypeCode, storageBox.StorageBoxBarcode, storageBox.CellId, endCell.Id, startCell.CellCode, endCell.CellCode);
                foreach (var item in storageBoxDetails)
                {
                    entity.AddDetail(item.Id, item.PlanListId, item.GoodsId, item.GoodsBatchNo, item.Quantity, item.GoodsProperty1, item.GoodsProperty2, null);
                }
                StockTask stockTaskRtn = await _stockTaskRepository.InsertAsync(entity, true);
                await AssignDelayCTUStockOutAsync();
                Log.Debug($"Task:{entity.Id} Box:{storageBox.StorageBoxBarcode} CreateStockOut Inserted StockTaskData: {JsonConvert.SerializeObject(entity)}");
                //Log.Warning($"{_currentUser?.UserName}完成出库任务{stockTaskRtn?.Id.ToString()}的创建。");
                return stockTaskRtn;
            }
            catch (Exception ex)
            {

                Log.Error($"Box:{storageBox.StorageBoxBarcode} CreateStockOut is fail ErrorMsg: {ex.Message}");
                throw new UserFriendlyException(message: "创建出库任务失败");
            }

        }

        public async Task<StockTask> CreatePickOutAsync(string manageTypeCode, StorageBox storageBox, List<PickAssignDto> storageBoxDetails, int startCellId, int endCellId,int planId=0, string planTypeCode=null)
        {
            Cell startCell = null;
            
            //判断托盘库位信息状态
            if (storageBox.CellId == 0)
            {
                throw new UserFriendlyException(message: "托盘不在库位，无法出库");
            }
            else
            {
                startCell = await _cellRepository.FindAsync(storageBox.CellId);
                if (startCell == null)
                {
                    throw new UserFriendlyException(message: "料箱库位信息错误");
                }
                if (startCell.RunStatus != CellRunStatus.Enable)
                {
                    throw new UserFriendlyException(message: "开始库位状态错误");
                }
                
            }
            Cell endCell = null;
            if (endCellId != 0)
            {
                endCell = await _cellRepository.FindAsync(endCellId);
                if (endCell == null)
                {
                    throw new UserFriendlyException(message: "库位ID错误");
                }
                if (endCell.CellStatus != CellStatus.Nohave || endCell.RunStatus != CellRunStatus.Enable)
                    throw new UserFriendlyException(message: "目标库位状态错误");
            }
            else
            {
                //分配分拨墙出库位置
                endCell = await _cellManager.AllocationCellForCTUOutAsync((int)(startCell.WarehouseId));
                if (endCell == null)
                {
                    throw new UserFriendlyException(message: "分配库位失败");
                }
                endCellId = endCell.Id;
            }
            var entity = new StockTask(Enum.Parse<ManageType>(manageTypeCode), planId,planTypeCode, storageBox.StorageBoxBarcode, storageBox.CellId, endCellId, startCell.CellCode, endCell.CellCode);
            foreach (var item in storageBoxDetails)
            {
                //entity.AddDetail(item.StorageDetailId, item.PlanListId, item.GoodsId, item.GoodsBatchNo, item.Quantity, item.GoodsProperty1, null);
            }
            StockTask stockTaskRtn = await _stockTaskRepository.InsertAsync(entity,true);
            await AssignDelayCTUStockOutAsync();
            Log.Warning($"{_currentUser?.UserName}完成出库任务{stockTaskRtn?.Id.ToString()}的创建。");

            // 在主线程中获取所有需要的配置值
            var configValues = await GetConfigValuesAsync();

            // 异步任务，只传递配置值，不传递 repository
            _ = Task.Run(async () =>
            {
                try
                {
                    await Task.Delay(500);
                    using var scope = _sp.CreateScope();
                    
                    var yongYouApiManager = scope.ServiceProvider.GetRequiredService<YongYouApiManager>();
                    // 这里需要根据实际情况调整参数
                    // await yongYouApiManager.PdaOut_PushToTransferOrderAsyncWithConfig(storageboxdetailss, storageBoxDetails, configValues);
                }
                catch (Exception ex)
                {
                    Log.Error($"PDA出库推送失败: {ex.Message}", ex);
                }
            });

            return stockTaskRtn;
        }

        //
        public async Task<StockTask> CreatGoodsOutAsync(string manageTypeCode, StorageBox storageBox, GoodsOutDto storageBoxDetails, int startCellId, int endCellId, int planId = 0, string planTypeCode = null)
        {
            Cell startCell = null;
            //判断托盘库位信息状态
            if (storageBox.CellId == 0)
            {
                throw new UserFriendlyException(message: "托盘不在库位，无法出库");
            }
            else
            {
                startCell = await _cellRepository.FindAsync(storageBox.CellId);
                if (startCell == null)
                {
                    throw new UserFriendlyException(message: "料箱库位信息错误");
                }
                if (startCell.RunStatus != CellRunStatus.Enable)
                    throw new UserFriendlyException(message: "开始库位状态错误");
            }
            Cell endCell = null;
            if (endCellId != 0)
            {
                endCell = await _cellRepository.FindAsync(endCellId);
                if (endCell == null)
                {
                    throw new UserFriendlyException(message: "库位ID错误");
                }
                if (endCell.CellStatus != CellStatus.Nohave || endCell.RunStatus != CellRunStatus.Enable)
                    throw new UserFriendlyException(message: "目标库位状态错误");
            }
            else
            {
                throw new UserFriendlyException(message: "没有目标库位");
            }
            var entity = new StockTask(Enum.Parse<ManageType>(manageTypeCode), planId, planTypeCode, storageBox.StorageBoxBarcode, storageBox.CellId, endCellId, startCell.CellCode, endCell.CellCode);

            // 如果是CTUNpFullStockOutRKM任务类型，设置ManageLaneWay字段为92-4-2
            if (manageTypeCode == ManageType.CTUNpFullStockOutRKM.ToString())
            {
                entity.ManageLaneWay = "92-4-2";
                Log.Information($"CreatGoodsOutAsync: CTUNpFullStockOutRKM任务，ManageLaneWay已设置为: 92-4-2");
            }

            // 如果有空箱编号，保存到ManageRemark字段
            if (!string.IsNullOrWhiteSpace(storageBoxDetails.EmptyBoxCode))
            {
                entity.ManageRemark = storageBoxDetails.EmptyBoxCode;
                Log.Information($"CreatGoodsOutAsync: 空箱编号已保存到ManageRemark字段: {storageBoxDetails.EmptyBoxCode}");
            }

            entity.AddDetail(storageBoxDetails.StorageDetailId, storageBoxDetails.PlanListId, storageBoxDetails.GoodsId, storageBoxDetails.GoodsBatchNo, storageBoxDetails.Quantity, storageBoxDetails.GoodsProperty1, storageBoxDetails.GoodsProperty2, null);
            
            StockTask stockTaskRtn = await _stockTaskRepository.InsertAsync(entity, true);
            await AssignDelayCTUStockOutAsync();
            Log.Warning($"{_currentUser?.UserName}完成出库任务{stockTaskRtn?.Id.ToString()}的创建。");

            //查找物料编码 
            var storageboxdetailss = await _storageBoxDetailRepository.FindAsync(storageBoxDetails.StorageDetailId);

            // 在主线程中获取所有需要的配置值
            var configValues = await GetConfigValuesAsync();

            // 【U8推送】- PDA出库推送
            {
                // 判断是否启用U8推送（1=启用，0=不启用）
                bool enableU8Push = configValues.GetValueOrDefault("U8_PUSH_ENABLE", "0") == "1";
                
                if (enableU8Push)
                {
                    // 异步任务，只传递配置值，不传递 repository
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            await Task.Delay(500);
                            using var scope = _sp.CreateScope();
                            
                            var yongYouApiManager = scope.ServiceProvider.GetRequiredService<YongYouApiManager>();
                            await yongYouApiManager.PdaOut_PushToTransferOrderAsyncWithConfig(storageboxdetailss, storageBoxDetails, configValues);
                        }
                        catch (Exception ex)
                        {
                            Log.Error($"PDA出库推送失败: {ex.Message}", ex);
                        }
                    });
                }
                else
                {
                    Log.Information("U8推送功能已关闭，跳过PDA出库推送");
                }
            }

            return stockTaskRtn;
        }

        //pc端出库
        public async Task<StockTask> CreatGoodsOutAsync2(string manageTypeCode, StorageBox storageBox, GoodsOutDto storageBoxDetails, int startCellId, int endCellId, string ProcessStatusCode, string  MaterialStatusCode , int planId = 0, string planTypeCode = null)
        {
            Cell startCell = null;
            //判断托盘库位信息状态
            if (storageBox.CellId == 0)
            {
                throw new UserFriendlyException(message: "托盘不在库位，无法出库");
            }
            else
            {
                startCell = await _cellRepository.FindAsync(storageBox.CellId);
                if (startCell == null)
                {
                    throw new UserFriendlyException(message: "料箱库位信息错误");
                }
                if (startCell.RunStatus != CellRunStatus.Enable)
                    throw new UserFriendlyException(message: "开始库位状态错误");
            }
            Cell endCell = null;
            if (endCellId != 0)
            {
                endCell = await _cellRepository.FindAsync(endCellId);
                if (endCell == null)
                {
                    throw new UserFriendlyException(message: "库位ID错误");
                }
                if (endCell.CellStatus != CellStatus.Nohave || endCell.RunStatus != CellRunStatus.Enable)
                    throw new UserFriendlyException(message: "目标库位状态错误");
            }
            else
            {
                throw new UserFriendlyException(message: "没有目标库位");
            }
            var entity = new StockTask(Enum.Parse<ManageType>(manageTypeCode), planId, planTypeCode, storageBox.StorageBoxBarcode, storageBox.CellId, endCellId, startCell.CellCode, endCell.CellCode);

            entity.AddDetail(storageBoxDetails.StorageDetailId, storageBoxDetails.PlanListId, storageBoxDetails.GoodsId, storageBoxDetails.GoodsBatchNo, storageBoxDetails.Quantity, storageBoxDetails.GoodsProperty1, storageBoxDetails.GoodsProperty2, null);

            StockTask stockTaskRtn = await _stockTaskRepository.InsertAsync(entity, true);
            await AssignDelayCTUStockOutAsync();
            Log.Warning($"{_currentUser?.UserName}完成出库任务{stockTaskRtn?.Id.ToString()}的创建。");

            // 在主线程中获取所有需要的配置值
            var configValues = await GetConfigValuesAsync();

            // 【U8推送】- PC端出库推送
            {
                // 判断是否启用U8推送（1=启用，0=不启用）
                bool enableU8Push = configValues.GetValueOrDefault("U8_PUSH_ENABLE", "0") == "1";
                
                if (enableU8Push)
                {
                    // 异步任务，只传递配置值，不传递 repository
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            await Task.Delay(500);
                            using var scope = _sp.CreateScope();
                            
                            var yongYouApiManager = scope.ServiceProvider.GetRequiredService<YongYouApiManager>();
                            await yongYouApiManager.PcOut_PushToTransferOrderAsyncWithConfig(storageBoxDetails, ProcessStatusCode, MaterialStatusCode, configValues);
                        }
                        catch (Exception ex)
                        {
                            Log.Error($"PC出库推送失败: {ex.Message}", ex);
                        }
                    });
                }
                else
                {
                    Log.Information("U8推送功能已关闭，跳过PC端出库推送");
                }
            }

            return stockTaskRtn;
        }

    /*    private async Task PushToTransferOrderAsync(GoodsOutDto storageBoxDetails, string ProcessStatusCode, string MaterialStatusCode)
        {
            // 将推送到调拨单的代码放在这里，并将其改为异步操作
            // 包括调用U8推送接口和处理返回值的逻辑
            // 最后将结果插入推送表中

            //添加调拨单1
            YongYouReqDto youReqDto = new();


            //热处理agv入库   转出部门21 热处理   转入部门21 热处理      ；   热处理线边110——>待基准面-线边仓120

            //基准面调用料    转出部门21 热处理   转入部门22 基准面车间  ；   待基准面-线边仓120——基准面-线边仓111

            //出入库类别编码 ： 306入库   206出库


            //目前就俩种情况  使用热处理的 入库 ；使用 基准面的  出库 

            //①使用热处理的 入库  == 当调出仓库等于 ”热处理线边库 “     调入仓库等于 ”热处理完工库“  

            //②使用 基准面的  出库  ==  当调出仓库等于 ”热处理完工库 “     调入仓库等于 ”基准面线边库“  


            if (storageBoxDetails.OutWarehouse == "热处理完工库" && storageBoxDetails.InWarehouse == "基准面线边库")
            {
                youReqDto.transvouch.odepcode = "21";   //转出部门
                youReqDto.transvouch.owhcode = "120";    //转出仓库编号
                youReqDto.transvouch.ordcode = "206";    //出库类别编码

                youReqDto.transvouch.idepcode = "22";    //转入部门
                youReqDto.transvouch.iwhcode = "111";    //转入仓库编码
                youReqDto.transvouch.irdcode = "306";    //入库类别编码

                youReqDto.transvouch.date = DateTime.Now.ToString();
                youReqDto.transvouch.memory = $"AGV(调用料)-{ProcessStatusCode}-{MaterialStatusCode}";
                youReqDto.transvouch.csource = "1";


                var ffs = await _yongYouApiManager.Gefree4free6serialAsync("120", storageBoxDetails.GoodsCode, storageBoxDetails.GoodsProperty1, storageBoxDetails.GoodsProperty1);


                EntryDto entryDto = new();
                entryDto.inventorycode = storageBoxDetails.GoodsCode; //物料编码
                entryDto.free4 = ffs.cFree4;
                entryDto.free6 = ffs.cFree6;
                entryDto.serial = ffs.serial;
                //entryDto.serial = storageBoxDetails.GoodsProperty1 + "W" + storageBoxDetails.GoodsProperty2;   //批号w供应商
                entryDto.quantity = storageBoxDetails.Quantity.ToString();
                entryDto.cmassunitname = "只";
                entryDto.irowno = "1";

                youReqDto.transvouch.entry.Add(entryDto);



                var res = await _yongYouApiManager.AddAsync(youReqDto);
                Log.Information("调用U8推送接口参数：" + JsonConvert.SerializeObject(youReqDto));
                //查看有没有调用成功
                Log.Information($"U8推送返回值：Errcode:{res.Errcode},Errmsg:{res.Errmsg},url:{res.Url}");




                string suc;
                if (res.Errcode == null)
                {
                    var result = await _httpClientFactory.GetAsync<ResultYongYouDto>("TTWMS",
                    $"{res.Url}");
                    if (result.Errcode != "0" && result.Errcode != null)
                    {
                        suc = "false,②PC基准面叫料出库，添加调拨单失败原因:" + result.Errmsg;
                        Log.Information("添加调拨单失败原因:" + result.Errmsg);
                        // throw new Exception("添加调拨单失败");
                    }
                    else
                    {
                        suc = "true,PC基准面叫料出库，添加调拨单成功,Errmsg:" + result.Errmsg + ",查询调拨单Id:" + result.Id;
                        Log.Information("添加调拨单成功,Errmsg:" + result.Errmsg + ",查询调拨单Id:" + result.Id);
                    }
                }
                else
                {
                    suc = "false,①PC基准面叫料出库，添加调拨单失败原因:" + res.Errmsg;
                    Log.Information("添加调拨单失败原因:" + res.Errmsg);
                    //throw new Exception("添加调拨单失败");
                }


                //添加到推送表
                var newPush = new YyPush
                {
                    Parameters = JsonConvert.SerializeObject(youReqDto),
                    ReturnValue = $"U8推送返回值：Errcode:{res.Errcode},Errmsg:{res.Errmsg},url:{res.Url}",
                    Succeed = suc,
                    PushTime = DateTime.Now.ToString(),
                };

                try
                {


                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var _yyPushRepository = scope.ServiceProvider.GetRequiredService<IYyPushRepository>();

                        // 调用异步插入方法
                        await _yyPushRepository.InsertAsync(newPush, true);
                    }

                }
                catch (Exception ex)
                {
                    // 处理异常，可以记录日志或者进行其他操作
                    Log.Error($"An error occurred while inserting data: {ex.Message}");
                    // 可以选择抛出异常或者进行其他处理
                }


            }


            //pc端热处理叫料出库




        }*/





        //通过料号供应商批号找到最早时间创建出库
        public async Task<StockTask> CreatGoodslpgOutAsync(string manageTypeCode, StorageBox storageBox, GoodsOutDto storageBoxDetails, int endCellId,string startCellCode,string endCellCode, int planId = 0, string planTypeCode = null)
        {
            var entity = new StockTask(Enum.Parse<ManageType>(manageTypeCode), planId, planTypeCode, storageBox.StorageBoxBarcode, storageBox.CellId, endCellId, startCellCode, endCellCode);

            entity.AddDetail(storageBoxDetails.StorageDetailId, storageBoxDetails.PlanListId, storageBoxDetails.GoodsId, storageBoxDetails.GoodsBatchNo, storageBoxDetails.Quantity, storageBoxDetails.GoodsProperty1, storageBoxDetails.GoodsProperty2, null);

            StockTask stockTaskRtn = await _stockTaskRepository.InsertAsync(entity, true);
            await AssignDelayCTUStockOutAsync();
            Log.Warning($"{_currentUser?.UserName}完成出库任务{stockTaskRtn?.Id.ToString()}的创建。");
            return stockTaskRtn;
        }

        /// <summary>
        /// 分配和下达缓存的出库任务
        /// </summary>
        /// <returns></returns>
        [UnitOfWork]
        public async Task AssignDelayCTUStockOutAsync()
        {
            //获取等待执行的出库任务
            var CTUOutTasks = await _stockTaskRepository.GetListAsync(f => f.ManageStatus == ManageStatus.WaitingExecute);
            foreach (var task in CTUOutTasks)
            {
                var startCell = await _cellManager.GetByIdAsync((int)task.StartCellId);
                var endCells = await _cellManager.GetOutStationsAsync((int)(startCell.WarehouseId));
                //var endCells = await _cellManager.AllocationCellForCTUOutAsync((int)(startCell.WarehouseId));
                if (endCells.Count == 0)
                {
                    Log.Warning($"没有可用的出库库位,ID{task.Id}容器{task.StockBarcode}分配出库库位失败");
                    return;
                    //throw new UserFriendlyException(message: "分配库位失败");
                }
                else
                {
                    if (task.EndCellId == 0)
                    {
                        task.SetEndCell(endCells[0].Id, endCells[0].CellCode);
                        await _stockTaskRepository.UpdateAsync(task, true);
                        Log.Debug($"随机分配分拨墙库位"+ task.Id);
                        await SetAsExecutingAsync(task.Id);

                    }
                    else
                    {
                        if (endCells.Any(f => f.Id == task.EndCellId))
                        {
                            Log.Debug($"按初始任务分配"+ task.Id);
                            await SetAsExecutingAsync(task.Id);
                        }
                    }
                }
            }

        }
        public async Task DeleteAsync(int stockTaskId)
        {
            var entity = await _stockTaskRepository.FindByIdAsync(stockTaskId);
            if (entity == null)
                throw new UserFriendlyException(message: "物料盒不存在");
            await _stockTaskRepository.DeleteAsync(entity);
        }
        public async Task<StockTask> UpdateAsync(int id, string manageTypeCode, string stockBarcode, int startCellId, int endCellId)
        {
            var entity = await _stockTaskRepository.FindByIdAsync(id);
            if (entity == null)
                throw new UserFriendlyException(message: "物料盒不存在");
            string startCellCode = null;
            if (startCellId != 0)
            {
                var startCell = await _cellRepository.FindAsync(startCellId);
                if (startCell.CellStatus != CellStatus.Nohave || startCell.RunStatus != CellRunStatus.Enable)
                    throw new UserFriendlyException(message: "开始库位状态错误");
                startCellCode= startCell.CellCode;
            }
            //startCell.
            string endCellCode = null;
            if (endCellId != 0)
            {
                var endCell = await _cellRepository.FindAsync(endCellId);
                if (endCell.CellStatus != CellStatus.Nohave || endCell.RunStatus != CellRunStatus.Enable)
                    throw new UserFriendlyException(message: "目标库位状态错误");
                endCellCode= endCell.CellCode;
            }
            entity.Update(manageTypeCode,stockBarcode,startCellId,endCellId, startCellCode, endCellCode);
            return await _stockTaskRepository.UpdateAsync(entity);
        }
 
        public async Task<StockTask> CreateDetailAsync(int stockTaskId,
      int storageBoxDetailId, int planDetailId, int goodsId, string goodsBatchNo, decimal quantity, string taskDetailRemark, string goodsProperty1, string goodsProperty2)
        {
            var entity = await _stockTaskRepository.FindByIdAsync(stockTaskId);
            if (entity == null)
                //throw new DataDictionaryDomainException(message: "数据字典不存在");
                throw new UserFriendlyException(message: "物料盒不存在");
            //if (entity.Details.Any(e => e.Id == stockTaskDetailId))
            //{
            //    //throw new DataDictionaryDomainException(message: $"字典项{code}已存在");
            //    throw new UserFriendlyException(message: "物料盒明细项不存在");
            //}
            entity.AddDetail(storageBoxDetailId, planDetailId, goodsId, goodsBatchNo, quantity, goodsProperty1, goodsProperty2, taskDetailRemark);
            return await _stockTaskRepository.UpdateAsync(entity);
        }

        public async Task<StockTask> CreateDetailByBarcodeAsync(string stockTaskBarcode, int storageBoxDetailId, int planDetailId,
int goodsId, string goodsBatchNo, decimal quantity,string goodsProperty1, string remark=null)
        {
            var entity = await _stockTaskRepository.FindByBarcodeAsync(stockTaskBarcode);
            if (entity == null)
                //throw new DataDictionaryDomainException(message: "数据字典不存在");
                throw new UserFriendlyException(message: "物料盒不存在");
            //if (entity.Details.Any(e => e.Id == stockTaskDetailId))
            //{
            //    //throw new DataDictionaryDomainException(message: $"字典项{code}已存在");
            //    throw new UserFriendlyException(message: "物料盒明细项不存在");
            //}
            //entity.AddDetail(storageBoxDetailId, planDetailId, goodsId, goodsBatchNo, quantity, goodsProperty1, remark);
            return await _stockTaskRepository.UpdateAsync(entity);
        }

        public async Task DeleteDetailAsync(int stockTaskId, int stockTaskDetailId)
        {
            var entity = await _stockTaskRepository.FindByIdAsync(stockTaskId,true);
            if (entity == null)
                throw new UserFriendlyException(message: "物料盒不存在");
            var detail = entity.Details.FirstOrDefault(e => e.Id == stockTaskDetailId);
            if (null == detail)
            {
                throw new UserFriendlyException(message: "物料盒明细不存在");
            }

            entity.Details.Remove(detail);
            await _stockTaskRepository.UpdateAsync(entity);
        }


        public async Task<StockTask> UpdateDetailAsync(int stockTaskDetailId, int stockTaskId, int storageBoxDetailId, int planDetailId,
           string goodsBatchNo,decimal manageListQuantity, string taskDetailRemark = null)
        {
            var entity = await _stockTaskRepository.FindByIdAsync(stockTaskId, true);
            if (entity == null)
                //throw new DataDictionaryDomainException(message: "数据字典不存在");
                throw new UserFriendlyException(message: "物料盒不存在");
            var detail = entity.Details.FirstOrDefault(e => e.Id == stockTaskDetailId);
            if (null == detail)
            {
                throw new UserFriendlyException(message: "物料盒明细不存在");
            }

            detail.Update(stockTaskId, storageBoxDetailId, planDetailId, 0, goodsBatchNo, manageListQuantity, taskDetailRemark);
            return await _stockTaskRepository.UpdateAsync(entity);
        }

        public async Task<StockTask> UpdateDetailQuantityAsync(int stockTaskDetailId, int stockTaskId, decimal manageListQuantity)
        {
            var entity = await _stockTaskRepository.FindByIdAsync(stockTaskId, true);
            if (entity == null)
                //throw new DataDictionaryDomainException(message: "数据字典不存在");
                throw new UserFriendlyException(message: "任务不存在");
            var detail = entity.Details.FirstOrDefault(e => e.Id == stockTaskDetailId);
            if (null == detail)
            {
                throw new UserFriendlyException(message: "任务明细不存在");
            }

            detail.UpdatemanageListQuantity( stockTaskId, manageListQuantity);
            return await _stockTaskRepository.UpdateAsync(entity);
        }

        public async Task<StockTask> SetStartCellAsync(int stockTaskId, int startCellId, string startCellCode)
        {
            var entity = await _stockTaskRepository.FindByIdAsync(stockTaskId);
            if (entity == null)
                throw new UserFriendlyException(message: "物料盒不存在");
            //判断库位状态
            if (entity.ManageTypeCode ==ManageType.NPFullStockIn)
            {
                var startCell = await _cellRepository.FindAsync(startCellId);
                if (startCell.CellStatus != CellStatus.Nohave || startCell.RunStatus != CellRunStatus.Enable)
                {
                    throw new UserFriendlyException(message: "开始库位状态错误");
                }
            }
            if (entity.ManageTypeCode == ManageType.NpFullStockOut|| entity.ManageTypeCode == ManageType.NPSortStockOut
                || entity.ManageTypeCode == ManageType.EmptyStockOut)
            {
                var startCell = await _cellRepository.FindAsync(startCellId);
                if (startCell.CellStatus != CellStatus.Have || startCell.RunStatus != CellRunStatus.Enable)
                {
                    throw new UserFriendlyException(message: "开始库位状态错误");
                }
            }
            entity.SetStartCell(startCellId, startCellCode);
            return await _stockTaskRepository.UpdateAsync(entity);
        }

        public async Task<StockTask> SetEndCellAsync(int stockTaskId, int endCellId,  string endCellCode)
        {
            var entity = await _stockTaskRepository.FindByIdAsync(stockTaskId);
            if (entity == null)
                throw new UserFriendlyException(message: "物料盒不存在");
            //判断库位状态
            if (entity.ManageTypeCode == ManageType.NPFullStockIn)
            {
                var endCell =await _cellRepository.FindAsync(endCellId);
                if (endCell.CellStatus != CellStatus.Nohave || endCell.RunStatus != CellRunStatus.Enable)
                    throw new UserFriendlyException(message: "开始库位状态错误");
            }
            if (entity.ManageTypeCode == ManageType.NpFullStockOut || entity.ManageTypeCode == ManageType.NPSortStockOut
                || entity.ManageTypeCode == ManageType.EmptyStockOut)
            {
                var endCell = await _cellRepository.FindAsync(endCellId);
                if (endCell.CellStatus != CellStatus.Nohave || endCell.RunStatus != CellRunStatus.Enable)
                    throw new UserFriendlyException(message: "开始库位状态错误");
            }
            entity.SetEndCell(endCellId, endCellCode);
            return await _stockTaskRepository.UpdateAsync(entity);
        }
        [UnitOfWork]
        public async Task<StockTask> SetAsCompletedAsync(int stockTaskId)
        {
            try
            {
                Log.Debug($"Task:{stockTaskId.ToString()} SetAsCompleted is start。");
                var entity = await _stockTaskRepository.FindByIdAsync(stockTaskId,true);
                if (entity == null)
                    throw new UserFriendlyException(message: "出入库任务不存在或已完成");
                if (entity.ManageStatus != ManageStatus.WaitingConfirm)
                {
                    if (entity.ManageTypeCode == ManageType.NpFullStockOut || entity.ManageTypeCode == ManageType.NPSortStockOut
                    || entity.ManageTypeCode == ManageType.EmptyStockOut
                    || entity.ManageTypeCode == ManageType.HpAnnualCheckDown
                    || entity.ManageTypeCode == ManageType.CTUNpFullStockOut || entity.ManageTypeCode == ManageType.GrdCacheAreaStockOut || entity.ManageTypeCode == ManageType.SSXCTUNpFullStockOut
                    || entity.ManageTypeCode == ManageType.CTUStockOut || entity.ManageTypeCode == ManageType.CTUNpFullStockOutRKM)
                    {
                        //设置库位状态
                        var endCell = await _cellManager.SetAsStockInAsync((int)entity.EndCellId);
                        var startCell = await _cellManager.SetAsStockOutAsync((int)entity.StartCellId);
                        //更新料箱的库位状态
                        var box = await _storageBoxManager.UpdateStockCellAsync(entity.StockBarcode, endCell.Id);
                        //合并料箱，更新物料组盘状态
                        box = await _storageBoxManager.MergeDetail(box.Id);
                        //入库出库库位需要进行出库确认 设置状态
                        if (endCell.OutConfirm == 1)
                        {
                            entity.SetAsWaitingConfirm();
                            Log.Debug($"{_currentUser?.UserName} Task:{stockTaskId.ToString()} SetAsWaitingConfirm is end。");
                            return await _stockTaskRepository.UpdateAsync(entity, true);
                        }
                    }
                }
                var managestatus = entity.ManageStatus;
                entity.SetAsCompleted();
                //设置库位状态
                if (entity.ManageTypeCode == ManageType.NPFullStockIn|| entity.ManageTypeCode == ManageType.CTUNPFullStockIn || entity.ManageTypeCode == ManageType.CTUStockIn || entity.ManageTypeCode == ManageType.SSXCTUNPFullStockIn || entity.ManageTypeCode == ManageType.CacheLineEmptyBoxIn || entity.ManageTypeCode == ManageType.HotOutEmptyToCache)
                {
                    //设置库位状态
                    var endCell = await _cellManager.SetAsStockInAsync((int)entity.EndCellId);
                    var startCell = await _cellManager.SetAsStockOutAsync((int)entity.StartCellId);
                    //更新料箱的库位状态
                    var box = await _storageBoxManager.UpdateStockCellAsync(entity.StockBarcode, endCell.Id);
                    //合并料箱，更新物料组盘状态
                    box= await _storageBoxManager.MergeDetail(box.Id);
                }
                if (entity.ManageTypeCode == ManageType.NpFullStockOut || entity.ManageTypeCode == ManageType.NPSortStockOut
                || entity.ManageTypeCode == ManageType.EmptyStockOut
                || entity.ManageTypeCode == ManageType.HpAnnualCheckDown
                || entity.ManageTypeCode == ManageType.CTUNpFullStockOut
                || entity.ManageTypeCode == ManageType.GrdCacheAreaStockOut
                || entity.ManageTypeCode == ManageType.CTUStockOut
                || entity.ManageTypeCode == ManageType.CTUNpFullStockOutRKM)
                {
                    var endCell =await _cellManager.GetByIdAsync((int)entity.EndCellId);
                    //入库出库库位需要进行出库确认 设置状态
                    if (endCell.OutConfirm == 1 & managestatus == ManageStatus.WaitingConfirm)
                    {
                        //确认完成清除出库库位的状态
                        endCell = await _cellManager.SetAsStockOutAsync((int)entity.EndCellId);
                        //更新料箱的库位状态
                        await _storageBoxManager.UpdateStockCellAsync(entity.StockBarcode, 0);
                        //获取料箱及明细
                        var box = await _storageBoxManager.GetByBoxCodeAsync(entity.StockBarcode);
                        //更新物料的库存
                        foreach (var item in entity.Details)
                        {
                            var boxDetail = box.Details.Find(f => f.Id == item.StorageBoxDetailId);
                            if (boxDetail != null)
                            {
                                if (item.ManageListQuantity < boxDetail.Quantity)
                                {
                                    boxDetail.Quantity = boxDetail.Quantity - item.ManageListQuantity;
                                    //删除料箱仪器
                                    await _storageBoxManager.UpdateDetailAsync(boxDetail);
                                }
                                else if (item.ManageListQuantity == boxDetail.Quantity)
                                {
                                    //删除料箱仪器
                                    await _storageBoxManager.DeleteDetailAsync(boxDetail.StorageBoxId, boxDetail.Id, null);
                                }
                                else
                                {
                                    //异常
                                    Log.Error($"TASK{item.Id}ID{item.GoodsId}出入库数量超出库存数量");
                                    throw new UserFriendlyException(message: $"ID{item.GoodsId}出入库数量超出库存数量");
                                }

                            }
                            else
                            {
                                //异常
                                Log.Error($"TASK{item.Id}物料{item.GoodsId}未找到对应库存");
                                throw new UserFriendlyException(message: $"物料{item.GoodsId}未找到对应库存");
                            }
                        }
                    }
                    else
                    {
                        //设置库位状态
                        endCell = await _cellManager.SetAsStockInAsync((int)entity.EndCellId);
                        var startCell = await _cellManager.SetAsStockOutAsync((int)entity.StartCellId);
                        //更新料箱的库位状态
                       await _storageBoxManager.UpdateStockCellAsync(entity.StockBarcode, endCell.Id);
                        //获取料箱及明细
                        var box = await _storageBoxManager.GetByBoxCodeAsync(entity.StockBarcode);
                        //更新物料的库存
                        foreach (var item in entity.Details)
                        {
                            var boxDetail = box.Details.Find(f => f.Id == item.StorageBoxDetailId);
                            if (boxDetail != null)
                            {
                                if (item.ManageListQuantity < boxDetail.Quantity)
                                {
                                    boxDetail.Quantity = boxDetail.Quantity- item.ManageListQuantity;
                                    //删除料箱仪器
                                    await _storageBoxManager.UpdateDetailAsync(boxDetail);
                                }
                                else if (item.ManageListQuantity == boxDetail.Quantity)
                                {
                                    //删除料箱仪器
                                    await _storageBoxManager.DeleteDetailAsync(boxDetail.StorageBoxId,boxDetail.Id,null);
                                }
                                else
                                {
                                    //异常
                                    Log.Error($"TASK{item.Id}ID{item.GoodsId}出入库数量超出库存数量");
                                    throw new UserFriendlyException(message: $"ID{item.GoodsId}出入库数量超出库存数量");
                                }

                            }
                            else
                            {
                                //异常
                                Log.Error($"TASK{item.Id}物料{item.GoodsId}未找到对应库存");
                                throw new UserFriendlyException(message: $"物料{item.GoodsId}未找到对应库存");
                            }
                        }
                    }
                }

                if (entity.ManageTypeCode == ManageType.CTUNpFullStockOutDZ   || entity.ManageTypeCode == ManageType.HCKMTransfer)
                {
                    //只变换当前库存的cellid信息


                    var endCell = await _cellManager.GetByIdAsync((int)entity.EndCellId);
                    //入库出库库位需要进行出库确认 设置状态

                    //设置库位状态
                    endCell = await _cellManager.SetAsStockInAsync((int)entity.EndCellId);

                    //起点设为无货 + 可用
                    var startCell = await _cellManager.SetAsStockOutAsync((int)entity.StartCellId);


                    //更新料箱的库位状态
                    await _storageBoxManager.UpdateStockCellAsync(entity.StockBarcode, endCell.Id);
                   


                }

                StockTask stockTaskRtn=  await _stockTaskRepository.UpdateAsync(entity,true);
                Log.Debug($"{_currentUser?.UserName} Task:{stockTaskId.ToString()} SetAsCompleted is end。");
                //Log.Warning($"{_currentUser?.UserName}将任务:{stockTaskRtn?.Id.ToString()}的状态设置为完成");
                return stockTaskRtn;
            }
            catch (Exception e)
            {

                throw new UserFriendlyException(message: e.Message);
            }
        }
        [UnitOfWork]
        public async Task<StockTask> SetAsExecutingAsync(int stockTaskId)
        {
            var entity = await _stockTaskRepository.FindByIdAsync(stockTaskId);
            if (entity == null)
                throw new UserFriendlyException(message: "物料盒不存在");
            entity.SetAsExecuting();
            #region 立库和档案库
            IOControl iOControlRtn = null;
            //锁定库位
            if (entity.ManageTypeCode == ManageType.NPFullStockIn)
            {
                var startCell = await _cellRepository.FindAsync((int)entity.StartCellId);
                startCell.SetRunStatus(CellRunStatus.Selected.ToString());
                startCell.SetCellStatus(CellStatus.Have.ToString());
                await _cellRepository.UpdateAsync(startCell);
                var endCell = await _cellRepository.FindAsync((int)entity.EndCellId);
                endCell.SetRunStatus(CellRunStatus.Selected.ToString());
                //Log.Warning($"库位:{cellCode}的状态设置为Selected。方法名：{System.Reflection.MethodBase.GetCurrentMethod().Name}");
                await _cellRepository.UpdateAsync(endCell);
                var iOControl = new IOControl(entity, startCell.CellCode, endCell.CellCode);
                iOControlRtn =await _iOControlRepository.InsertAsync(iOControl,true);
            }
            if (entity.ManageTypeCode == ManageType.NpFullStockOut|| entity.ManageTypeCode == ManageType.NPSortStockOut
                || entity.ManageTypeCode == ManageType.EmptyStockOut
                || entity.ManageTypeCode == ManageType.HpAnnualCheckDown)
            {
                var startCell = await _cellRepository.FindAsync((int)entity.StartCellId);
                startCell.SetRunStatus(CellRunStatus.Selected.ToString());
                //startCell.SetCellStatus(CellStatus.Have.ToString());
                await _cellRepository.UpdateAsync(startCell);
                var endCell = await _cellRepository.FindAsync((int)entity.EndCellId);
                endCell.SetRunStatus(CellRunStatus.Selected.ToString());
                //Log.Warning($"库位:{cellCode}的状态设置为Selected。方法名：{System.Reflection.MethodBase.GetCurrentMethod().Name}");
                await _cellRepository.UpdateAsync(endCell);
                var iOControl = new IOControl(entity, startCell.CellCode, endCell.CellCode);
                iOControlRtn =await _iOControlRepository.InsertAsync(iOControl,true);
            }

            #endregion
            #region CTU库
            //锁定库位
            var box = await _storageBoxManager.GetByBoxCodeAsync(entity.StockBarcode);
            if (entity.ManageTypeCode == ManageType.CTUNPFullStockIn || entity.ManageTypeCode == ManageType.CTUStockIn || entity.ManageTypeCode == ManageType.SSXCTUNPFullStockIn || entity.ManageTypeCode == ManageType.CacheLineEmptyBoxIn || entity.ManageTypeCode == ManageType.HotOutEmptyToCache)
            {
                var startCell = await _cellRepository.FindAsync((int)entity.StartCellId);
                // 输送线缓存位 92-1-1 为公共接驳点，不锁定、不标记有货
                if (startCell.CellCode != "92-1-1")
                {
                    startCell.SetRunStatus(CellRunStatus.Selected.ToString());
                    startCell.SetCellStatus(CellStatus.Have.ToString());
                    await _cellRepository.UpdateAsync(startCell);
                }
                var endCell = await _cellRepository.FindAsync((int)entity.EndCellId);
                endCell.SetRunStatus(CellRunStatus.Selected.ToString());
                //Log.Warning($"库位:{cellCode}的状态设置为Selected。方法名：{System.Reflection.MethodBase.GetCurrentMethod().Name}");
                await _cellRepository.UpdateAsync(endCell);
                //同时创建AGV任务。
                if (entity.ManageTypeCode == ManageType.SSXCTUNPFullStockIn)
                {
                    var agvTask = await _agvTaskManager.CreateSSXCTUStockInByStockTaskAsync(entity.Id, entity.StockBarcode, box.CtnrTyp, startCell.CellName, endCell.CellName);

                }
                else if (entity.ManageTypeCode == ManageType.CacheLineEmptyBoxIn)
                {
                    var agvTask = await _agvTaskManager.CreateF017StockInByStockTaskAsync(entity.Id, entity.StockBarcode, box.CtnrTyp, startCell.CellName, endCell.CellName);
                }
                else if (entity.ManageTypeCode == ManageType.HotOutEmptyToCache)
                {
                    var agvTask = await _agvTaskManager.CreateHotFlipEmptyBoxToUpperBigConveyorStockInByStockTaskAsync(entity.Id, entity.StockBarcode, box.CtnrTyp, startCell.CellName, endCell.CellName);
                }
                else
                {
                    var agvTask = await _agvTaskManager.CreateCTUStockInByStockTaskAsync(entity.Id, entity.StockBarcode, box.CtnrTyp, startCell.CellName, endCell.CellName);
                }

            }
            if (entity.ManageTypeCode == ManageType.CTUNpFullStockOut || entity.ManageTypeCode == ManageType.GrdCacheAreaStockOut || entity.ManageTypeCode == ManageType.CTUNpFullStockOutDZ || entity.ManageTypeCode == ManageType.CTUStockOut|| entity.ManageTypeCode == ManageType.SSXCTUNpFullStockOut || entity.ManageTypeCode == ManageType.CTUNpFullStockOutRKM)
            {
                var startCell = await _cellRepository.FindAsync((int)entity.StartCellId);
                startCell.SetRunStatus(CellRunStatus.Selected.ToString());
                //startCell.SetCellStatus(CellStatus.Have.ToString());
                await _cellRepository.UpdateAsync(startCell);
                var endCell = await _cellRepository.FindAsync((int)entity.EndCellId);
                endCell.SetRunStatus(CellRunStatus.Selected.ToString());
                //Log.Warning($"库位:{cellCode}的状态设置为Selected。方法名：{System.Reflection.MethodBase.GetCurrentMethod().Name}");
                await _cellRepository.UpdateAsync(endCell);

                if (entity.ManageTypeCode == ManageType.SSXCTUNpFullStockOut)
                {
                    var agvTask = await _agvTaskManager.CreateSSXCTUStockOutByStockTaskAsync(entity.Id, entity.StockBarcode, box.CtnrTyp, startCell.CellName, endCell.CellName);

                }
                else if (entity.ManageTypeCode == ManageType.CTUNpFullStockOutDZ)
                {
                    var agvTask = await _agvTaskManager.CreateDZCTUStockOutByStockTaskAsync(entity.Id, entity.StockBarcode, box.CtnrTyp, startCell.CellName, endCell.CellName);

                }
                else if (entity.ManageTypeCode == ManageType.CTUNpFullStockOut)
                {
                    // 使用F016模板创建AGV任务
                    var agvTask = await _agvTaskManager.CreateF016StockOutByStockTaskAsync(entity.Id, entity.StockBarcode, box.CtnrTyp, startCell.CellName, endCell.CellName);

                }
                else if (entity.ManageTypeCode == ManageType.GrdCacheAreaStockOut)
                {
                    var agvTask = await _agvTaskManager.CreateF021StockOutByStockTaskAsync(entity.Id, entity.StockBarcode, box.CtnrTyp, startCell.CellName, endCell.CellName);

                }
                else if (entity.ManageTypeCode == ManageType.CTUNpFullStockOutRKM)
                {
                    // 使用RKM001模板创建AGV任务
                    var agvTask = await _agvTaskManager.CreateRKMStockOutByStockTaskAsync(entity.Id, entity.StockBarcode, box.CtnrTyp, startCell.CellName, endCell.CellName);

                }
                else
                {
                    var agvTask = await _agvTaskManager.CreateCTUStockOutByStockTaskAsync(entity.Id, entity.StockBarcode, box.CtnrTyp, startCell.CellName, endCell.CellName);

                }


                //同时创建AGV任务。
            }

            #endregion
            StockTask stockTaskRtn =  await _stockTaskRepository.UpdateAsync(entity);
            Log.Information($"{_currentUser?.UserName} Task:{stockTaskRtn?.Id.ToString()} SetAsExecuting is finish。WCSID:{iOControlRtn?.Id}");
            return stockTaskRtn;

        }
        public async Task<StockTask> SetAsCancelAsync(int stockTaskId)
        {
            var entity = await _stockTaskRepository.FindByIdAsync(stockTaskId);
            if (entity == null)
                throw new UserFriendlyException(message: "任务不存在");
            entity.SetAsCancel();
            StockTask stockTaskRtn = await _stockTaskRepository.UpdateAsync(entity);
            Log.Warning($"{_currentUser?.UserName}将任务:{stockTaskRtn?.Id.ToString()}的状态设置为已取消。");
            return stockTaskRtn;
        }
        public async Task<StockTask> SetAsWaitingConfirm(int stockTaskId)
        {
            var entity = await _stockTaskRepository.FindByIdAsync(stockTaskId);
            if (entity == null)
                throw new UserFriendlyException(message: "任务不存在");
            entity.SetAsWaitingConfirm();
            StockTask stockTaskRtn = await _stockTaskRepository.UpdateAsync(entity);
            Log.Warning($"{_currentUser?.UserName}将任务:{stockTaskRtn?.Id.ToString()}的状态设置为等待确认。");
            return stockTaskRtn;
        }
        public async Task<StockTask> SetAsStatusAsync(int stockTaskId, ManageStatus manageStatus)
        {
            var entity = await _stockTaskRepository.FindByIdAsync(stockTaskId);
            if (entity == null)
                throw new UserFriendlyException(message: "任务不存在");
            entity.ManageStatus = manageStatus;
            return await _stockTaskRepository.UpdateAsync(entity);
        }

        public async Task<StockTask> FindByIdAsync(int stockTaskId)
        {
            return await _stockTaskRepository.FindByIdAsync(stockTaskId);
        }
        /// <summary>
        /// 通过计划ID获取任务清单
        /// </summary>
        /// <param name="planId"></param>
        /// <returns></returns>
        public async Task<List<StockTask>> GetListByPlanIdAsync(int planId)
        {
            return await _stockTaskRepository.GetListAsync(f => f.PlanId == planId & f.ManageStatus != ManageStatus.Complete & f.ManageStatus != ManageStatus.Cancel);
        }
        /// <summary>
        /// 根据任务ID获取明细清单
        /// </summary>
        /// <param name="stockTaskId"></param>
        /// <returns></returns>
        public async Task<List<StockTaskDetail>> GetTaskDetailByIdAsync(int stockTaskId)
        {
            return await _stockTaskDetailRepository.GetListAsync(f=>f.StockTaskId== stockTaskId);
        }
        /// <summary>
        /// 是否存在出入库任务
        /// </summary>
        /// <returns></returns>
        public async Task<bool> ExistInOutManage()
        {
            if (await _stockTaskRepository.GetPagingCountAsync() > 0)
                return true;
            else
                return false;
        }
        /// <summary>
        /// 下达盘点任务
        /// </summary>
        /// <param name="cellId"></param>
        /// <param name="checkId"></param>
        /// <param name="isLastTask"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        [UnitOfWork]
        public async Task<bool>  ManageCreateCheckByCell(int cellId, int checkId, int isLastTask)
        {
            //查询档案盒ID
            var mainObj = new StockTask(ManageType.HpAnnualCheckDown, checkId,"check","", cellId, cellId,"","");
            StorageBox sm = null;
            try
            {
                sm = await _storageBoxManager.GetByCellIdAsync(cellId);
                if (sm != null)
                {
                    mainObj.StockBarcode = sm.StorageBoxBarcode;

                }
                else
                {
                    mainObj.StockBarcode = "";
                }
                //增加任务操作者ID
                mainObj.ManageOperator = _currentUser.Name;
            }
            catch
            {
                throw new UserFriendlyException("操作失败", "ManageCreateCheckByCell异常");
            }
            if (await ValidateStockManageExist(mainObj.StockBarcode))
            {
                throw new UserFriendlyException("操作失败", "托盘已存在任务");
            }


            //step2 判断任务路径是否存在
            // ManageMainDto mainDto = await CreateAsync(input);


            int mainObjId =(await _stockTaskRepository.InsertAsync(mainObj)).Id;
            //会出现部分ID丢失的情况

            ////创建checklist
            //CreateCheckList(checkId, mainObjId);

            ////step2锁定库位
            //if (mainObj.StartCellId != 0)
            //{
            //    _storageManager.LockCell(mainObj.StartCellId);
            //}
            ////自动下达WCS任务
            //ManageDownloadCheck(mainObjId, isLastTask);

            return true;
        }
        /// <summary>
        /// 下达入库任务
        /// </summary>
        /// <param name="manageTypeCode"></param>
        /// <param name="storageBox"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        [UnitOfWork]
        public async Task<StockTask> CreateCTUInAsync(string manageTypeCode, StorageBox storageBox,Cell startCell,Cell endCell)
        {
            var existTasks = await _stockTaskRepository.GetListAsync(f => f.StockBarcode == storageBox.StorageBoxBarcode & f.ManageStatus != ManageStatus.Complete);
            if (existTasks.Count > 0)
            {
                throw new UserFriendlyException(message: $"料箱{storageBox.StorageBoxBarcode}已存在出入库任务");
            }
            var entity = new StockTask(manageTypeCode, storageBox.StorageBoxBarcode,startCell.Id,endCell.Id,startCell.CellCode,endCell.CellCode);
            //foreach (var item in storageBoxDetails)
            //{
            //    entity.AddDetail(item.Id, item.GoodsId, item.Quantity, null);
            //    ////更新物料状态信息
            //    //await _goodsManager.UpdateGoodsStatusAsync(item.GoodsId, GoodsStatus.StockOutCompleted, "SetEmpty", "SetEmpty", "SetEmpty");
            //}
            ////解除料盒绑定
            //await _storageBoxManager.DeleteAllDetailAsync(storageBox.Id, null);
            var saveEntity = await _stockTaskRepository.InsertAsync(entity, true);
            //将任务自动完成
            return await SetAsCompletedAsync(saveEntity.Id);
            //return saveEntity;

        }

        /// <summary>
        /// 人工拣选出库
        /// </summary>
        /// <param name="manageTypeCode"></param>
        /// <param name="storageBox"></param>
        /// <param name="storageBoxDetails"></param>
        /// <param name="endCellCode"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        [UnitOfWork]
        public async Task<StockTask> CreateCTUOutAsync(string manageTypeCode, StorageBox storageBox, Cell startCell, Cell endCell)
        {
            var existTasks = await _stockTaskRepository.GetListAsync(f => f.StockBarcode == storageBox.StorageBoxBarcode & f.ManageStatus != ManageStatus.Complete);
            if (existTasks.Count > 0)
            {
                throw new UserFriendlyException(message: $"料箱{storageBox.StorageBoxBarcode}已存在出入库任务");
            }
            var entity = new StockTask(manageTypeCode, storageBox.StorageBoxBarcode,startCell.Id, endCell.Id, startCell.CellCode, endCell.CellCode);
            //foreach (var item in storageBoxDetails)
            //{
            //    entity.AddDetail(item.Id, item.GoodsId, item.Quantity, null);
            //    ////更新物料状态信息
            //    //await _goodsManager.UpdateGoodsStatusAsync(item.GoodsId, GoodsStatus.StockOutCompleted, "SetEmpty", "SetEmpty", "SetEmpty");
            //}
            ////解除料盒绑定
            //await _storageBoxManager.DeleteAllDetailAsync(storageBox.Id, null);
            var saveEntity = await _stockTaskRepository.InsertAsync(entity, true);
            //将任务自动完成
            return await SetAsCompletedAsync(saveEntity.Id);
            //return saveEntity;

        }

        /// <summary>
        /// 创建CTU移库任务
        /// </summary>
        /// <param name="manageTypeCode">任务类型</param>
        /// <param name="storageBox">容器</param>
        /// <param name="startCell">起始库位</param>
        /// <param name="endCell">目标库位</param>
        /// <returns></returns>
        [UnitOfWork]
        public async Task<StockTask> CreateCTUTransferAsync(string manageTypeCode, StorageBox storageBox, Cell startCell, Cell endCell)
        {
            Log.Information($"Box:{storageBox.StorageBoxBarcode} CreateCTUTransfer start ");
            
            // 1. 检查是否存在未完成的任务
            var existTasks = await _stockTaskRepository.GetListAsync(f => f.StockBarcode == storageBox.StorageBoxBarcode & f.ManageStatus != ManageStatus.Complete);
            if (existTasks.Count > 0)
            {
                throw new UserFriendlyException(message: $"料箱{storageBox.StorageBoxBarcode}已存在出入库任务");
            }
            
            // 2. 锁定起始库位和目标库位
            await _cellManager.SetSelectedAsync(startCell.CellCode);
            await _cellManager.SetSelectedAsync(endCell.CellCode);
            
            // 3. 创建StockTask任务
            var entity = new StockTask(manageTypeCode, storageBox.StorageBoxBarcode, startCell.Id, endCell.Id, startCell.CellCode, endCell.CellCode);
            var saveEntity = await _stockTaskRepository.InsertAsync(entity, true);
            Log.Information($"Box:{storageBox.StorageBoxBarcode} CreateCTUTransfer StockTask created, TaskId:{saveEntity.Id}");
            
            // 4. 创建AgvTask并下发RCS
            var agvTask = await _agvTaskManager.CreateCTUTransferByStockTaskAsync(
                saveEntity.Id, 
                storageBox.StorageBoxBarcode, 
                storageBox.CtnrTyp, 
                startCell.CellName, 
                endCell.CellName);
            
            Log.Information($"Box:{storageBox.StorageBoxBarcode} CreateCTUTransfer AgvTask created, AgvTaskId:{agvTask.Id}");
            
            return saveEntity;
        }

        /// <summary>
        /// 地面-热翻斗备料：CTU搬运至93排备料位（RCS模板 F0004）
        /// </summary>
        [UnitOfWork]
        public async Task<StockTask> CreateGroundHotFlipperPrepareTransferAsync(string manageTypeCode, StorageBox storageBox, Cell startCell, Cell endCell)
        {
            Log.Information($"Box:{storageBox.StorageBoxBarcode} CreateGroundHotFlipperPrepare start ");

            var existTasks = await _stockTaskRepository.GetListAsync(f => f.StockBarcode == storageBox.StorageBoxBarcode & f.ManageStatus != ManageStatus.Complete);
            if (existTasks.Count > 0)
            {
                throw new UserFriendlyException(message: $"料箱{storageBox.StorageBoxBarcode}已存在出入库任务");
            }

            await _cellManager.SetSelectedAsync(startCell.CellCode);
            await _cellManager.SetSelectedAsync(endCell.CellCode);

            var entity = new StockTask(manageTypeCode, storageBox.StorageBoxBarcode, startCell.Id, endCell.Id, startCell.CellCode, endCell.CellCode);
            var saveEntity = await _stockTaskRepository.InsertAsync(entity, true);
            Log.Information($"Box:{storageBox.StorageBoxBarcode} CreateGroundHotFlipperPrepare StockTask created, TaskId:{saveEntity.Id}");

            var agvTask = await _agvTaskManager.CreateGroundHotFlipperPrepareByStockTaskAsync(
                saveEntity.Id,
                storageBox.StorageBoxBarcode,
                storageBox.CtnrTyp,
                startCell.CellName,
                endCell.CellName);

            Log.Information($"Box:{storageBox.StorageBoxBarcode} CreateGroundHotFlipperPrepare AgvTask created, AgvTaskId:{agvTask.Id}");

            return saveEntity;
        }

        public async Task<StockTask> CreateHCKMTransferAsync(string manageTypeCode, StorageBox storageBox, Cell startCell, Cell endCell, Cell emptyStartCell, Cell emptyEndCell, string emptyBoxCode = null)
        {
            Log.Information($"Box:{storageBox.StorageBoxBarcode} CreateHCKMTransfer start ");
            
            // 1. 检查是否存在未完成的任务
            var existTasks = await _stockTaskRepository.GetListAsync(f => f.StockBarcode == storageBox.StorageBoxBarcode & f.ManageStatus != ManageStatus.Complete);
            if (existTasks.Count > 0)
            {
                throw new UserFriendlyException(message: $"料箱{storageBox.StorageBoxBarcode}已存在出入库任务");
            }
            
            // 2. 锁定起始库位和目标库位
            await _cellManager.SetSelectedAsync(startCell.CellCode);
            await _cellManager.SetSelectedAsync(endCell.CellCode);
            
            // 3. 创建StockTask任务，将空终点保存到ManageLaneWay字段
            var entity = new StockTask(manageTypeCode, storageBox.StorageBoxBarcode, startCell.Id, endCell.Id, startCell.CellCode, endCell.CellCode);
            entity.ManageLaneWay = emptyEndCell.CellCode; // 保存空终点到ManageLaneWay字段
            
            // 如果有空箱编号，保存到ManageRemark字段
            if (!string.IsNullOrWhiteSpace(emptyBoxCode))
            {
                entity.ManageRemark = emptyBoxCode;
                Log.Information($"CreateHCKMTransferAsync: 空箱编号已保存到ManageRemark字段: {emptyBoxCode}");
            }
            
            var saveEntity = await _stockTaskRepository.InsertAsync(entity, true);
            Log.Information($"Box:{storageBox.StorageBoxBarcode} CreateHCKMTransfer StockTask created, TaskId:{saveEntity.Id}, EmptyEndCell:{emptyEndCell.CellCode}");
            
            // 4. 创建AgvTask并下发RCS（使用4个点：起点、终点、空起点、空终点）
            var agvTask = await _agvTaskManager.CreateHCKMTransferByStockTaskAsync(
                saveEntity.Id, 
                storageBox.StorageBoxBarcode, 
                storageBox.CtnrTyp, 
                startCell.CellName, 
                endCell.CellName,
                emptyStartCell.CellName,
                emptyEndCell.CellName);
            
            Log.Information($"Box:{storageBox.StorageBoxBarcode} CreateHCKMTransfer AgvTask created, AgvTaskId:{agvTask.Id}");
            
            return saveEntity;
        }

        public virtual async Task<bool>  ValidateStockManageExist(string boxRfid)
        {
            try
            {
                if (boxRfid == "")
                {
                    return false;
                }
                var mMain = await _stockTaskRepository.GetListAsync(a => a.StockBarcode == boxRfid&(a.ManageStatus!=ManageStatus.Complete&a.ManageStatus!=ManageStatus.Cancel));
                if (mMain.Count > 0)
                {
                    return true;
                }
                var sMain =await _storageBoxManager.GetByBoxCodeAsync(boxRfid);
                if (sMain == null)
                {
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }


        }

        /// <summary>
        /// 查询料箱尚未完成或取消的任务，用于区分输送线重复请求和其他作业。
        /// </summary>
        public Task<List<StockTask>> GetActiveTasksForBoxAsync(string boxCode)
        {
            return _stockTaskRepository.GetListAsync(task => task.StockBarcode == boxCode &&
                task.ManageStatus != ManageStatus.Complete && task.ManageStatus != ManageStatus.Cancel);
        }

        public async Task<List<StockTaskDetail>> GetTaskDetailsByGoodsCodeAndBatchNoAsync(string goodsCode, string goodsBatchNo)
        {
            //获取物料基础信息
            var goods = await _goodsManager.GetByCodeAsync(goodsCode);
            if (goods == null)
                throw new UserFriendlyException(message: "物料不存在");
            //在任务表中查找物料
            return await _stockTaskDetailRepository.GetListAsync(f => f.GoodsId == goods.Id
            & f.GoodsBatchNo == goodsBatchNo&(f.StorageListStatus!=ManageStatus.Complete& f.StorageListStatus != ManageStatus.Cancel));
        }

        /// <summary>
        /// 依据物料分配
        /// </summary>
        /// <param name="PlanId"></param>
        /// <returns></returns>
        public async Task<List<PickAssignDto>> AllocationBoxAsync(string goodsCode, string goodsBatchNo
            , decimal qty, StockOutStrategy stockOutStrategy)
        {
            List<PickAssignDto> pickAssignDtos = new List<PickAssignDto>();
            //在库存表中查找物料
            var storageBoxList = await _storageBoxManager.GetBoxDetailsByGoodsCodeAndBatchNoAsync(goodsCode, goodsBatchNo);
            //在任务表中查找物料
            var stockTaskDetails = await GetTaskDetailsByGoodsCodeAndBatchNoAsync(goodsCode, goodsBatchNo);

            //分配库位
            //strategy  分配策略
            switch (stockOutStrategy)
            {
                case StockOutStrategy.FIFO:
                    //先进先出
                    storageBoxList = storageBoxList.OrderBy(o => o.ArrivalDate).ToList();
                    foreach (var item in storageBoxList)
                    {
                        decimal taskCount = 0;
                        var stockTaskDetailItems = stockTaskDetails.FindAll(f => f.StorageBoxDetailId == item.Id);
                        foreach (var stockTaskDetailItem in stockTaskDetailItems)
                        {
                            taskCount = taskCount + stockTaskDetailItem.ManageListQuantity;
                        }
                        //获取到料箱库位
                        var box = await _storageBoxManager.GetByIdAsync(item.StorageBoxId);
                        var cell = await _cellManager.GetByIdAsync(box.CellId);
                        var allocationQty = qty - (item.Quantity - taskCount);
                        if (allocationQty > 0)
                        {
                            PickAssignDto pickAssignDto = new PickAssignDto()
                            {
                                StorageBoxId = item.StorageBoxId,
                                StorageDetailId = item.Id,
                                GoodsId = item.GoodsId,
                                GoodsBatchNo = item.GoodsBatchNo,
                                Quantity = item.Quantity - taskCount,
                                BoxCode = box.StorageBoxBarcode,
                                CellType = cell.CellType.ToString(),
                                CellCode = cell.CellCode
                            };
                            pickAssignDtos.Add(pickAssignDto);
                            qty = qty - (item.Quantity - taskCount);
                        }
                        else
                        {
                            PickAssignDto pickAssignDto = new PickAssignDto()
                            {
                                StorageBoxId = item.StorageBoxId,
                                StorageDetailId = item.Id,
                                GoodsId = item.GoodsId,
                                GoodsBatchNo = item.GoodsBatchNo,
                                Quantity = qty,
                                BoxCode = box.StorageBoxBarcode,
                                CellType = cell.CellType.ToString(),
                                CellCode = cell.CellCode
                            };
                            pickAssignDtos.Add(pickAssignDto);
                            return pickAssignDtos;
                        }
                    }
                    break;
                default:
                    break;
            }
            return pickAssignDtos;

        }

        ///通知U8

    }
}
