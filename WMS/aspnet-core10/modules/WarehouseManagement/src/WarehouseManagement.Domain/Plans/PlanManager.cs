using Newtonsoft.Json;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Uow;
using Volo.Abp.Users;
using WarehouseManagement.Cells;
using WarehouseManagement.Goodss;
using WarehouseManagement.IOControls;
using WarehouseManagement.Plans.Aggregates;
using WarehouseManagement.StockTasks;
using WarehouseManagement.StockTasks.Aggregates;
using WarehouseManagement.StorageBoxs;
using WarehouseManagement.StorageBoxs.Aggregates;

namespace WarehouseManagement.Plans
{
    public class PlanManager : PlanDomainService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IPlanListRepository _planListRepository;
        private readonly ICellRepository _cellRepository;
        private readonly IIOControlRepository _iOControlRepository;
        private readonly GoodsManager _goodsManager;
        private readonly StorageBoxManager _storageBoxManager;
        private readonly StockTaskManager _stockTaskManager;
        private readonly CellManager _cellManager;
        private readonly ICurrentUser _currentUser;

        //private readonly IDistributedCache<Plan> _cache;//设置缓存

        //    public PlanManager(
        //IPlanRepository PlanRepository,
        //IDistributedCache<PlanDto> cache)
        //    {
        //        _planRepository = PlanRepository;
        //        _cache = cache;
        //    }

        public PlanManager(
            IPlanRepository planRepository, IPlanListRepository planListRepository, ICellRepository cellRepository, IIOControlRepository iOControlRepository
            , GoodsManager goodsManager
            , StorageBoxManager storageBoxManager
            , StockTaskManager stockTaskManager
            , CellManager cellManager
            , ICurrentUser currentUser)
        {
            _planRepository = planRepository;
            _planListRepository = planListRepository;
            _cellRepository = cellRepository;
            _iOControlRepository = iOControlRepository;
            _goodsManager = goodsManager;
            _storageBoxManager = storageBoxManager;
            _stockTaskManager = stockTaskManager;
            _cellManager = cellManager;
            _currentUser = currentUser;
        }

        public async Task DeleteAsync(int PlanId)
        {
            var entity = await _planRepository.FindByIdAsync(PlanId);
            if (entity == null)
                throw new UserFriendlyException(message: "物料盒不存在");
            await _planRepository.DeleteAsync(entity);
        }
        public async Task<Plan> UpdateAsync(int id, string planCode, string planTypeCode)
        {
            var entity = await _planRepository.FindByIdAsync(id);
            if (entity == null)
                throw new UserFriendlyException(message: "物料盒不存在");
            //entity.Update(manageTypeCode,stockBarcode,startCellId,endCellId, startCellCode, endCellCode);
            return await _planRepository.UpdateAsync(entity);
        }
        public async Task<Plan> CreateDetailAsync(int PlanId)
        {
            var entity = await _planRepository.FindByIdAsync(PlanId);
            if (entity == null)
                //throw new DataDictionaryDomainException(message: "数据字典不存在");
                throw new UserFriendlyException(message: "物料盒不存在");
            //if (entity.Details.Any(e => e.Id == PlanDetailId))
            //{
            //    //throw new DataDictionaryDomainException(message: $"字典项{code}已存在");
            //    throw new UserFriendlyException(message: "物料盒明细项不存在");
            //}
            //entity.AddDetail(storageBoxDetailId, goodsId, quantity, taskDetailRemark);
            return await _planRepository.UpdateAsync(entity);
        }
        [UnitOfWork]
        public async Task<Plan> CreateAsync(string planTypeCode, string planBillNo, string planBillDate, string planCreater,
    int planPriority, int planExecuteType, string planRemark, List<PlanListDto> planListDtos)
        {
            var entity = new Plan(planTypeCode, planBillNo, planBillDate, planCreater, planPriority, planExecuteType, planRemark);
            foreach (var item in planListDtos)
            {
                var goodsEntity = await _goodsManager.GetByCodeAsync(item.GoodsCode);
                if (goodsEntity == null)
                {
                    throw new UserFriendlyException(message: $"物料{item.GoodsCode}不存在！");
                }
                entity.AddDetail(entity.Id, planBillNo, planPriority, goodsEntity.Id, item.GoodsCode,
                    item.GoodsBatchNo, item.PlanListQty, item.PlanListRemark);
            }
            entity = await _planRepository.InsertAsync(entity, true);
            //分配出库任务
            if (planExecuteType == 1)
            {
                List<PickAssignDto> pickAssignDtos = new List<PickAssignDto>();
                foreach (var item in planListDtos)
                {
                    var allocationPickAssignDtos = await _stockTaskManager.AllocationBoxAsync(item.GoodsCode, item.GoodsBatchNo, item.PlanListQty, StockOutStrategy.FIFO);
                    pickAssignDtos.AddRange(allocationPickAssignDtos);
                }
                //依据料箱进行分组
                var pickAssignDtosGroup = pickAssignDtos.GroupBy(g => g.StorageBoxId);
                foreach (var item in pickAssignDtosGroup)
                {
                    var box = await _storageBoxManager.GetByIdAsync(item.Key);
                    var cell = await _cellManager.GetByIdAsync(box.CellId);
                    if (cell.CellType == CellType.CTUCell)
                    {
                        //创建拣选入库任务
                        await _stockTaskManager.CreatePickOutAsync(ManageType.CTUStockOut.ToString(), box, item.ToList(), box.CellId, 0, entity.Id, planTypeCode);
                        foreach (var item2 in item.ToList())
                        {
                            //更新已转换出入库任务数量
                            entity.Details.Find(f => f.GoodsId == item2.GoodsId).PlanListCreateQty += item2.Quantity;
                        }
                    }
                }
                entity = await _planRepository.UpdateAsync(entity, true);
            }
            return entity;
        }

        /// <summary>
        /// 创建入库单据/计划
        /// </summary>
        /// <param name="planTypeCode"></param>
        /// <param name="planBillNo"></param>
        /// <param name="planBillDate"></param>
        /// <param name="planCreater"></param>
        /// <param name="planPriority"></param>
        /// <param name="planExecuteType"></param>
        /// <param name="planRemark"></param>
        /// <param name="planListDtos"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        [UnitOfWork]
        public async Task<Plan> CreateInOrderAsync(string planTypeCode, string planBillNo, string planBillDate, string planCreater,
int planPriority, int planExecuteType, string planRemark, List<PlanListDto> planListDtos)
        {
            //计划类型验证
            var entity = new Plan(planTypeCode, planBillNo, planBillDate, planCreater, planPriority, planExecuteType, planRemark);
            foreach (var item in planListDtos)
            {
                var goodsEntity = await _goodsManager.GetByCodeAsync(item.GoodsCode);
                if (goodsEntity == null)
                {
                    throw new UserFriendlyException(message: $"物料{item.GoodsCode}不存在！");
                }
                entity.AddDetail(entity.Id, planBillNo, planPriority, goodsEntity.Id, item.GoodsCode,
                    item.GoodsBatchNo, item.PlanListQty, item.PlanListRemark, item.WarehouseCode, item.OrderItem, item.OrderKeyThird
                    , item.OwnerCode, item.MatUnit, item.TraceCode, item.OrderSubType, item.Priority, item.DateExpectIntoText, item.DateGenText
                    , item.DateExpireText, item.PackFormat, item.QualityStatus, item.BatchNum, item.BatchAttr07, item.BatchAttr08
                    , item.BatchAttr09, item.BatchAttr10, item.BatchAttr11, item.BatchAttr12, item.BatchAttr13, item.BatchAttr14
                    , item.BatchAttr15, item.OrderStr1, item.OrderStr2, item.OrderStr3, item.OrderStr4, item.OrderStr5);
            }
            entity = await _planRepository.InsertAsync(entity, true);
            return entity;
        }
        /// <summary>
        /// 创建出库单据/计划
        /// </summary>
        /// <param name="planTypeCode"></param>
        /// <param name="planBillNo"></param>
        /// <param name="planBillDate"></param>
        /// <param name="planCreater"></param>
        /// <param name="planPriority"></param>
        /// <param name="planExecuteType"></param>
        /// <param name="planRemark"></param>
        /// <param name="planListDtos"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        [UnitOfWork]
        public async Task<Plan> CreateOutOrderAsync(string planTypeCode, string planBillNo, string planBillDate, string planCreater,
int planPriority, int planExecuteType, string planRemark, List<PlanListDto> planListDtos)
        {
            //计划类型验证
            var entity = new Plan(planTypeCode, planBillNo, planBillDate, planCreater, planPriority, planExecuteType, planRemark);
            foreach (var item in planListDtos)
            {
                var goodsEntity = await _goodsManager.GetByCodeAsync(item.GoodsCode);
                if (goodsEntity == null)
                {
                    throw new UserFriendlyException(message: $"物料{item.GoodsCode}不存在！");
                }
                entity.AddDetail(entity.Id, planBillNo, planPriority, goodsEntity.Id, item.GoodsCode,
                    item.GoodsBatchNo, item.PlanListQty, item.PlanListRemark, item.WarehouseCode, item.OrderItem, item.OrderKeyThird
                    , item.OwnerCode, item.MatUnit, item.TraceCode, item.OrderSubType, item.Priority, item.DateExpectIntoText, item.DateGenText
                    , item.DateExpireText, item.PackFormat, item.QualityStatus, item.BatchNum, item.BatchAttr07, item.BatchAttr08
                    , item.BatchAttr09, item.BatchAttr10, item.BatchAttr11, item.BatchAttr12, item.BatchAttr13, item.BatchAttr14
                    , item.BatchAttr15, item.OrderStr1, item.OrderStr2, item.OrderStr3, item.OrderStr4, item.OrderStr5, item.OrderStr6, item.OrderStr7
                    , item.OrderStr8, item.OrderStr9, item.OrderStr10, item.BoxCode, item.WaveCode, item.ConsigneeCode, item.CarrierCode);
            }
            entity = await _planRepository.InsertAsync(entity, true);
            return entity;
        }
        public async Task DeleteDetailAsync(int PlanId, int PlanDetailId)
        {
            var entity = await _planRepository.FindByIdAsync(PlanId, true);
            if (entity == null)
                throw new UserFriendlyException(message: "物料盒不存在");
            var detail = entity.Details.FirstOrDefault(e => e.Id == PlanDetailId);
            if (null == detail)
            {
                throw new UserFriendlyException(message: "物料盒明细不存在");
            }

            entity.Details.Remove(detail);
            await _planRepository.UpdateAsync(entity);
        }
        /// <summary>
        /// 扫描入库订单获取入库物料清单
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public async Task<List<GoodsInBox>> GetMatListByScanOrderNoAsync(string orderNo)
        {
            var plan = await _planRepository.FindByBillNoAsync(orderNo);
            //var plan = await _planRepository.FindByIdAsync(1);
            if (plan == null)
            {
                throw new UserFriendlyException(message: "单据编码错误，未查询到数据");
            }
            else
            {
                List<GoodsInBox> goodsInBoxs = new List<GoodsInBox>();
                foreach (var item in plan.Details)
                {
                    var goods = await _goodsManager.GetByIdAsync(item.GoodsId);
                    GoodsInBox goodsInBox = new GoodsInBox()
                    {
                        GoodsId = item.GoodsId,
                        GoodsCode = item.GoodsCode,
                        GoodsBatchNo = item.GoodsBatchNo,
                        GoodsName = goods.GoodsName,
                        GoodsSpec = goods.GoodsSpec,
                        Quantity = item.PlanListQty,
                        GoodsUnits = item.MatUnit,
                        PlanListId = item.Id
                    };
                    goodsInBoxs.Add(goodsInBox);
                }
                return goodsInBoxs;
            }

        }
        public async Task<Plan> UpdateDetailAsync(int PlanDetailId, int PlanId, int storageBoxDetailId,
            decimal manageListQuantity, string taskDetailRemark = null)
        {
            var entity = await _planRepository.FindByIdAsync(PlanId, true);
            if (entity == null)
                //throw new DataDictionaryDomainException(message: "数据字典不存在");
                throw new UserFriendlyException(message: "物料盒不存在");
            //var detail = entity.Details.FirstOrDefault(e => e.Id == PlanDetailId);
            //if (null == detail)
            //{
            //    throw new UserFriendlyException(message: "物料盒明细不存在");
            //}

            //detail.Update(PlanId, storageBoxDetailId, 0, manageListQuantity, taskDetailRemark);
            return await _planRepository.UpdateAsync(entity);
        }

        [UnitOfWork]
        public async Task<Plan> SetAsCompletedAsync(int PlanId)
        {
            try
            {
                var entity = await _planRepository.FindByIdAsync(PlanId);
                if (entity == null)
                    throw new UserFriendlyException(message: "计划不存在");
                //entity.SetAsCompleted();
                return await _planRepository.UpdateAsync(entity);
            }
            catch (Exception e)
            {

                throw new UserFriendlyException(message: e.Message);
            }
        }
        [UnitOfWork]
        public async Task<Plan> SetAsExecutingAsync(int PlanId)
        {
            var entity = await _planRepository.FindByIdAsync(PlanId);
            if (entity == null)
                throw new UserFriendlyException(message: "计划不存在");
            //entity.SetAsExecuting();
            ////锁定库位
            //if (entity.ManageTypeCode == ManageType.NPFullStockIn)
            //{
            //    var startCell = await _cellRepository.FindAsync((int)entity.StartCellId);
            //    startCell.SetRunStatus(CellRunStatus.Disable.ToString());
            //    startCell.SetCellStatus(CellStatus.Have.ToString());
            //    await _cellRepository.UpdateAsync(startCell);
            //    var endCell = await _cellRepository.FindAsync((int)entity.EndCellId);
            //    endCell.SetRunStatus(CellRunStatus.Disable.ToString());
            //    await _cellRepository.UpdateAsync(endCell);
            //    var iOControl = new IOControl(entity, startCell.CellCode, endCell.CellCode);
            //    await _iOControlRepository.InsertAsync(iOControl);
            //}
            //if (entity.ManageTypeCode == ManageType.NpFullStockOut)
            //{
            //    var startCell = await _cellRepository.FindAsync((int)entity.StartCellId);
            //    startCell.SetRunStatus(CellRunStatus.Disable.ToString());
            //    //startCell.SetCellStatus(CellStatus.Have.ToString());
            //    await _cellRepository.UpdateAsync(startCell);
            //    var endCell = await _cellRepository.FindAsync((int)entity.EndCellId);
            //    endCell.SetRunStatus(CellRunStatus.Disable.ToString());
            //    await _cellRepository.UpdateAsync(endCell);
            //    var iOControl = new IOControl(entity, startCell.CellCode, endCell.CellCode);
            //    await _iOControlRepository.InsertAsync(iOControl);
            //}
            return await _planRepository.UpdateAsync(entity);

        }
        public async Task<Plan> SetAsCancelAsync(int PlanId)
        {
            var entity = await _planRepository.FindByIdAsync(PlanId);
            if (entity == null)
                throw new UserFriendlyException(message: "计划不存在");
            //entity.SetAsCancel();
            return await _planRepository.UpdateAsync(entity);
        }
        public async Task<Plan> FindByIdAsync(int planId)
        {
            return await _planRepository.FindByIdAsync(planId);
        }

        public async Task<PlanList> FindByListIdAsync(int planListId)
        {
            return await _planListRepository.FindByIdAsync(planListId);
        }

        public async Task UpdateManyAsync(List<PlanList> planLists)
        {
            await _planListRepository.UpdateManyAsync(planLists);
        }

        /// <summary>
        /// 适用托盘条码组盘
        /// </summary>
        /// <param name="storageBoxCode"></param>
        /// <param name="goodsInBoxes"></param>
        /// <returns></returns>
        [UnitOfWork]
        public async Task<StorageBox> BindGoodssAsync(string storageBoxCode, List<GoodsInBox> goodsInBoxes
            //,string materialStatus ,string processStatus
            )
        {
            var storageBox = await _storageBoxManager.GetByBoxCodeAsync(storageBoxCode);
            if (storageBox == null)
                throw new UserFriendlyException(message: "料箱信息不存在");
            if (goodsInBoxes.IsNullOrEmpty())
                throw new UserFriendlyException(message: "组盘明细数据为空");
            List<PlanList> planLists = new List<PlanList>();
            //删除取消组盘的物料
            for (int i = storageBox.Details.Count - 1; i >= 0; i--)
            {
                if (!goodsInBoxes.Any(f => f.GoodsId == storageBox.Details[i].GoodsId & f.GoodsBatchNo == storageBox.Details[i].GoodsBatchNo & f.PlanListId == storageBox.Details[i].PlanListId))
                {
                    storageBox.RemoveDetail(storageBox.Details[i].Id);
                }
            }


            //更新或新增 组盘物料
            foreach (var goods in goodsInBoxes)
            {
                var findGoods = storageBox.Details.Find(f => f.GoodsId == goods.GoodsId & f.GoodsBatchNo == goods.GoodsBatchNo & f.PlanListId == goods.PlanListId);
                if (findGoods != null)
                {
                    if (findGoods.Quantity != goods.Quantity)
                    {
                        findGoods.Quantity = goods.Quantity;
                        findGoods.MaterialStatusCode = goods.Materialstatus;
                        findGoods.ProcessStatusCode = goods.ProcessStatus;
                        await _storageBoxManager.UpdateDetailAsync(findGoods);
                    }
                }
                else
                {
                    var goodsEntity = await _goodsManager.GetByIdAsync(goods.GoodsId);
                    if (goodsEntity == null)
                        throw new UserFriendlyException(message: "物料不存在");
                    storageBox.AddDetail(goods.GoodsId, goods.GoodsName, goods.GoodsCode, goods.GoodsNumber, goods.Quantity, goods.GoodsProperty1, goods.GoodsProperty2
                        , goods.Materialstatus, goods.ProcessStatus
                        );

                }

            }
            storageBox = await _storageBoxManager.UpdateAsync(storageBox);
            Log.Debug($"Box:{storageBoxCode} BindGoodss update boxdata:" + JsonConvert.SerializeObject(storageBox));
            return storageBox;
        }

        /// <summary>
        /// createBindBoxIn / createSSXBoxIn：根据料箱明细首条 GoodsName 解析库位分配偏好（编码 z-x-y 末段为 Cell_y；第四层即 Cell_y=4）。
        /// </summary>
        private static void ResolveBindBoxInCellAllocationHints(IReadOnlyList<StorageBoxDetail> storageBoxDetails, out bool excludeCellYLayer4, out bool preferDescendingCellY)
        {
            excludeCellYLayer4 = false;
            preferDescendingCellY = false;
            if (storageBoxDetails == null || storageBoxDetails.Count == 0)
            {
                return;
            }

            var name = storageBoxDetails[0].GoodsName;
            if (string.IsNullOrWhiteSpace(name))
            {
                return;
            }

            if (name.Contains("内圈"))
            {
                excludeCellYLayer4 = true;
            }

            if (name.Contains("外圈"))
            {
                preferDescendingCellY = true;
            }
        }

        /// <summary>
        /// 达尔创建计划绑定入库
        /// </summary>
        /// <param name="manageTypeCode"></param>
        /// <param name="storageBoxCode"></param>
        /// <param name="goodsInBoxes"></param>
        /// <param name="startCellCode"></param>
        /// <param name="endCellId"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        [UnitOfWork]
        public async Task<StockTask> CreateBindBoxStockInAsync(string manageTypeCode, string storageBoxCode, List<GoodsInBox> goodsInBoxes, string startCellCode, int endCellId)
        {
            var storageBox = await _storageBoxManager.GetByBoxCodeAsync(storageBoxCode);
            if (storageBox == null)
                throw new UserFriendlyException(message: "料箱不存在");
            //判断托盘是否存在库位任务
            if (await _stockTaskManager.ValidateStockManageExist(storageBoxCode))
            {
                throw new UserFriendlyException(message: "托盘已存在出入库任务");
            }
            var storageBoxEntity = await BindGoodssAsync(storageBoxCode, goodsInBoxes);
            var startCell = await _cellRepository.FindByCodeAsync(startCellCode);
            //自动分配一个入库库位
            var endCell = await _cellManager.GetIdelCellAsync();
            StockTask stockTask = await _stockTaskManager.CreateStockInAsync(manageTypeCode, storageBoxEntity, storageBoxEntity.Details, startCellCode, endCell != null ? endCell.Id : 0);
            Log.Warning($"{_currentUser?.UserName}完成入库任务");

            

            return null;

        }


        /// <summary>
        /// 达尔创建计划绑定入库2
        /// </summary>
        /// <param name="manageTypeCode"></param>
        /// <param name="storageBoxCode"></param>
        /// <param name="goodsInBoxes"></param>
        /// <param name="startCellCode"></param>
        /// <param name="endCellId"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        /// 
        [UnitOfWork]
        public async Task<StockTask> CreateBindBoxStockInAsync2(string manageTypeCode, string storageBoxCode, List<GoodsInBox> goodsInBoxes, string startCellCode, int endCellId,string outWarehouse,string inWarehouse)
        {
            var storageBox = await _storageBoxManager.GetByBoxCodeAsync(storageBoxCode);
            if (storageBox == null)
                throw new UserFriendlyException(message: "料箱不存在");
            //判断托盘是否存在库位任务
            if (await _stockTaskManager.ValidateStockManageExist(storageBoxCode))
            {
                throw new UserFriendlyException(message: "托盘已存在出入库任务");
            }
            var storageBoxEntity = await BindGoodssAsync(storageBoxCode, goodsInBoxes);
            var startCell = await _cellRepository.FindByCodeAsync(startCellCode);
            ResolveBindBoxInCellAllocationHints(storageBoxEntity.Details, out var excludeCellYLayer4, out var preferDescendingCellY);
            //自动分配一个入库库位（与 createBindBoxIn 料箱明细首条物料名称联动：内圈/外圈）
            var endCell = await _cellManager.GetIdelCellAsync(excludeCellYLayer4, preferDescendingCellY);
            StockTask stockTask = await _stockTaskManager.CreateStockInAsync2(manageTypeCode, storageBoxEntity, storageBoxEntity.Details, startCellCode, endCell != null ? endCell.Id : 0, outWarehouse, inWarehouse,
                excludeCellYLayer4ForAllocation: excludeCellYLayer4, preferDescendingCellYForAllocation: preferDescendingCellY);
            Log.Warning($"{_currentUser?.UserName}完成入库任务");

            return null;

        }

        ///
        [UnitOfWork]
        public async Task<StockTask> CreateSSXStockInAsync(string manageTypeCode, string storageBoxCode, List<GoodsInBox> goodsInBoxes, string startCellCode, int endCellId, string outWarehouse, string inWarehouse)
        {
            var storageBox = await _storageBoxManager.GetByBoxCodeAsync(storageBoxCode);
            if (storageBox == null)
                throw new UserFriendlyException(message: "料箱不存在");

            var startCell = await _cellRepository.FindByCodeAsync(startCellCode);
            if (startCell == null)
                throw new UserFriendlyException(message: "开始库位编码错误");

            // 料箱已登记在其他库位时，旧的输送线扫码请求不能再次创建入库任务。
            if (storageBox.CellId != 0 && storageBox.CellId != startCell.Id)
            {
                throw new ConveyorStockInLocationException(
                    $"料箱 {storageBoxCode} 已登记在其他库位，不能从 {startCellCode} 重复入库");
            }

            var activeTasks = await _stockTaskManager.GetActiveTasksForBoxAsync(storageBoxCode);
            if (activeTasks.Count > 0)
            {
                if (activeTasks.Count == 1 &&
                    Enum.TryParse<ManageType>(manageTypeCode, out var manageType) &&
                    manageType == ManageType.SSXCTUNPFullStockIn &&
                    activeTasks[0].ManageTypeCode == manageType &&
                    activeTasks[0].StartCellId == startCell.Id)
                {
                    Log.Information($"Box:{storageBoxCode} 输送线建单请求复用任务 {activeTasks[0].Id}");
                    return null;
                }

                throw new UserFriendlyException(message: "托盘已存在出入库任务");
            }

            await _storageBoxManager.SaveConveyorStockInVersionAsync(storageBox);
            // 物料已在输送线前段绑定，沿用当前料箱明细。
            ResolveBindBoxInCellAllocationHints(storageBox.Details, out var excludeCellYLayer4, out var preferDescendingCellY);
            //自动分配一个入库库位（与 createSSXBoxIn 料箱明细首条物料名称联动：内圈/外圈）
            var endCell = await _cellManager.GetIdelCellAsync2(excludeCellYLayer4, preferDescendingCellY);
            await _stockTaskManager.CreateStockInAsync2(manageTypeCode, storageBox, storageBox.Details, startCellCode, endCell != null ? endCell.Id : 0, outWarehouse, inWarehouse,
                excludeCellYLayer4ForAllocation: excludeCellYLayer4, preferDescendingCellYForAllocation: preferDescendingCellY);
            Log.Warning($"{_currentUser?.UserName}完成入库任务");

            return null;

        }


        /// <summary>
        /// 出入库任务更新计划数量和状态
        /// </summary>
        /// <param name="stockTaskDetails"></param>
        /// <returns></returns>
        [UnitOfWork]
        public async Task UpdateExcuteQtyAsync(List<StockTaskDetail> stockTaskDetails)
        {
            List<int> planListIds = stockTaskDetails.Select(x => (int)x.PlanDetailId).ToList();
            var planlists = await _planListRepository.GetListAsync(f => planListIds.Contains(f.Id));
            foreach (var item in planlists)
            {
                var stockTaskDetail = stockTaskDetails.Find(f => f.PlanDetailId == item.Id);
                if (item.PlanListExecuteQty + stockTaskDetail.ManageListQuantity > item.PlanListCreateQty)
                {
                    Log.Error($"计划ID{item.Id},任务明细ID{stockTaskDetail.Id}执行数量{item.PlanListExecuteQty}+{stockTaskDetail.ManageListQuantity}超过组箱数量{item.PlanListCreateQty}");
                }
                else
                {
                    item.PlanListExecuteQty = item.PlanListExecuteQty + stockTaskDetail.ManageListQuantity;
                }
            }
            await _planListRepository.UpdateManyAsync(planlists);

        }
        /// <summary>
        /// 出入库任务完成更新计划数量和状态
        /// </summary>
        /// <param name="stockTaskDetails"></param>
        /// <returns></returns>
        [UnitOfWork]
        public async Task UpdateCompleteQtyAsync(List<StockTaskDetail> stockTaskDetails)
        {
            List<int> planListIds = stockTaskDetails.Select(x => (int)x.PlanDetailId).ToList();
            var planlists = await _planListRepository.GetListAsync(f => planListIds.Contains(f.Id));
            foreach (var item in planlists)
            {
                var stockTaskDetail = stockTaskDetails.Find(f => f.PlanDetailId == item.Id);
                if (item.PlanListFinishedQty + stockTaskDetail.ManageListQuantity > item.PlanListExecuteQty)
                {
                    Log.Error($"计划ID{item.Id},任务明细ID{stockTaskDetail.Id}完成数量{item.PlanListFinishedQty}+{stockTaskDetail.ManageListQuantity}超过执行数量{item.PlanListExecuteQty}");
                }
                else
                {
                    item.PlanListFinishedQty = item.PlanListFinishedQty + stockTaskDetail.ManageListQuantity;
                }
            }
            //检查计划状态，更新状态
            await _planListRepository.UpdateManyAsync(planlists);

        }
        /// <summary>
        /// 出入库任务取消更新计划数量和状态
        /// </summary>
        /// <param name="stockTaskDetails"></param>
        /// <returns></returns>
        [UnitOfWork]
        public async Task UpdateCancelQtyAsync(List<StockTaskDetail> stockTaskDetails)
        {
            List<int> planListIds = stockTaskDetails.Select(x => (int)x.PlanDetailId).ToList();
            var planlists = await _planListRepository.GetListAsync(f => planListIds.Contains(f.Id));
            foreach (var item in planlists)
            {
                var stockTaskDetail = stockTaskDetails.Find(f => f.PlanDetailId == item.Id);
                if (item.PlanListExecuteQty - stockTaskDetail.ManageListQuantity < 0)
                {
                    Log.Error($"计划ID{item.Id},任务明细ID{stockTaskDetail.Id}取消执行数量{item.PlanListExecuteQty}-{stockTaskDetail.ManageListQuantity}小于0");
                    item.PlanListExecuteQty = 0;
                }
                else
                {
                    item.PlanListExecuteQty = item.PlanListExecuteQty - stockTaskDetail.ManageListQuantity;
                }
            }
            await _planListRepository.UpdateManyAsync(planlists);

        }
    }
}
