using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Uow;
using WarehouseManagement.Cells;
using WarehouseManagement.IOControls;
using WarehouseManagement.AgvTasks.Aggregates;
using WarehouseManagement.StorageBoxs.Aggregates;
using System.Net.Http;
using WarehouseManagement.StorageBoxs;
using WarehouseManagement.Shelfs;
using Lion.AbpPro.ConfigurationOptions;
using Microsoft.Extensions.Options;
using Serilog;
using WarehouseManagement.StockTasks;
using WarehouseManagement.StockTasks.Aggregates;
using WarehouseManagement.AllocWall;
using Newtonsoft.Json;
using WarehouseManagement.Goodss;
using Volo.Abp.Domain.Entities;

namespace WarehouseManagement.AgvTasks
{
    public class AgvTaskManager : AgvTaskDomainService
    {
        private readonly IAgvTaskRepository _agvTaskRepository;
        private readonly StorageBoxManager  _storageBoxManager;
        private readonly CellManager  _cellManager;
        private readonly ShelfManager _shelfManager;
        private readonly RcsApiManager _rcsApiManager;
        //private readonly TestRcsApiManager _rcsApiManager;

        private readonly AGVOptions _aGVOptions;
        //private readonly StockTaskManager _stockTaskManager;
        //private readonly AllocWallManager _allocWallManager;
        private readonly TestAllocWallManager _allocWallManager;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IStockTaskRepository _stockTaskRepository;
        //private readonly IHttpClientFactory _httpClientFactory;
        //private readonly IDistributedCache<AgvTask> _cache;//设置缓存

        //    public AgvTaskManager(
        //IAgvTaskRepository AgvTaskRepository,
        //IDistributedCache<AgvTaskDto> cache)
        //    {
        //        _AgvTaskRepository = AgvTaskRepository;
        //        _cache = cache;
        //    }
        public string CTUInTaskType { get; set; } 
        public string CTUOutTaskType { get; set; }
        public string CTUTransferTaskType { get; set; }

        public string SSXCTUInTaskType { get; set; }
        public string SSXCTUOutTaskType { get; set; }

        public string CTUOutDZTaskType { get; set; }

        public string F017TaskType { get; set; }

        public string F015TaskType { get; set; }

        public string F016TaskType { get; set; }

        public string F021TaskType { get; set; }

        public string RKMTaskType { get; set; }

        public string HCKMTaskType { get; set; }

        public string GroundHotFlipperPrepareTaskType { get; set; }

        /// <summary>热翻空箱入大输送线上层（与旧版 F015 流程一致，走 CTU 入库类 RCS 下达）</summary>
        public const string HotFlipEmptyToUpperBigConveyorTaskType = "F006";

        public AgvTaskManager(IAgvTaskRepository agvTaskRepository,
            StorageBoxManager storageBoxManager,
            CellManager cellManager,
            ShelfManager shelfManager,
            //TestRcsApiManager rcsApiManager
            RcsApiManager rcsApiManager
            , IOptionsSnapshot<AGVOptions> aGVOptions
            //,StockTaskManager stockTaskManager
             , TestAllocWallManager allocWallManager
            , IStockTaskRepository stockTaskRepository
            ,IUnitOfWorkManager unitofWorkManager
            )
        {
            _agvTaskRepository = agvTaskRepository;
            _storageBoxManager = storageBoxManager;
            _cellManager = cellManager;
            _shelfManager = shelfManager;
            _rcsApiManager = rcsApiManager;
            _aGVOptions = aGVOptions.Value;
            _unitOfWorkManager = unitofWorkManager;
            CTUInTaskType = aGVOptions.Value.CTUInTaskType;
            CTUOutTaskType = aGVOptions.Value.CTUOutTaskType;
            CTUOutDZTaskType = aGVOptions.Value.CTUOutDZTaskType;
            SSXCTUInTaskType = aGVOptions.Value.SSXCTUInTaskType;
            SSXCTUOutTaskType = aGVOptions.Value.SSXCTUOutTaskType;
            CTUTransferTaskType = aGVOptions.Value.CTUTransferTaskType; // 移库任务类型
            F017TaskType = aGVOptions.Value.F017TaskType; // 缓存线空箱入仓库任务类型
            F015TaskType = aGVOptions.Value.F015TaskType; // 热出库翻斗空箱入缓存线任务类型
            F016TaskType = aGVOptions.Value.F016TaskType; // F016任务类型（物料直接出库）
            F021TaskType = aGVOptions.Value.F021TaskType; // F021地面缓存区出库
            RKMTaskType = aGVOptions.Value.RKMTaskType; // RKM001任务类型（物料出库且空满交换）
            HCKMTaskType = aGVOptions.Value.HCKMTaskType; // HCKM001任务类型（缓存备料快空满交换）
            GroundHotFlipperPrepareTaskType = aGVOptions.Value.GroundHotFlipperPrepareTaskType;
            if (CTUInTaskType.IsNullOrEmpty())
            { CTUInTaskType = "CTUIn"; }
            if (CTUOutTaskType.IsNullOrEmpty())
            { CTUOutTaskType = "CTUOut"; }
            if (CTUTransferTaskType.IsNullOrEmpty())
            { CTUTransferTaskType = "F013"; }
            if (GroundHotFlipperPrepareTaskType.IsNullOrEmpty())
            { GroundHotFlipperPrepareTaskType = "F0004"; }
            if (F017TaskType.IsNullOrEmpty())
            { F017TaskType = "F017"; }
            if (F015TaskType.IsNullOrEmpty())
            { F015TaskType = "F015"; }
            if (F021TaskType.IsNullOrEmpty())
            { F021TaskType = "F021"; }
            //_stockTaskManager = stockTaskManager;
            //_httpClientFactory = httpClientFactory;
            _allocWallManager = allocWallManager;
            _stockTaskRepository = stockTaskRepository;
        }

        /// <summary>
        /// 创建字典类型
        /// </summary>
        /// <param name="code"></param>
        /// <param name="displayText"></param>
        /// <param name="description"></param>
        public async Task<AgvTask> CreateAsync(string reqCode, string clientCode, string taskTyp, 
            string wbCode, string podCode, string materialLot)
        {
            var entity = new AgvTask(reqCode,clientCode, taskTyp,wbCode, podCode, materialLot);
            var result = await _agvTaskRepository.InsertAsync(entity);
            //var response =
            //  await _httpClientFactory.PostAsync<AgvTask, PagedResultDto<CellDto>>("agv", 
            //  "http://localhost:44315/Cells/stationpage", result);

            return result;
        
        }
        /// <summary>
        /// 创建CTU入库任务
        /// </summary>
        /// <param name="boxCode"></param>
        /// <returns></returns>
        public async Task<AgvTask> CreateCTUStockInAsync(string boxCode)
        {
            //var goodsEntity= await _storageBoxManager.GetGoodsByBoxCodeAsync(boxCode);
            //var shelf=  await _cellManager.AllocationDestCellForCTUAsync(goodsEntity.GoodsCode, goodsEntity.InstrumentType.Value, goodsEntity.Testdate.Value);
            //if (shelf==null)
            //{
            //    throw new UserFriendlyException("没有可分配的库位！");
            //}
            //await _shelfManager.SetSelectedAsync(shelf.ShelfCode);//设置货架状态未锁定
            //await _cellManager.SetSelectedAsync(shelf.Position);//设置库位状态锁定


            //var reqCode = "213";
            //var taskTyp = "CTUStockIn";
            //var wbCode = shelf.Position;
            //var podCode = shelf.ShelfCode;
            
            //var entity = new AgvTask(reqCode, "TTWMS", taskTyp, wbCode, podCode, boxCode);
            //var result = await _agvTaskRepository.InsertAsync(entity);

            //return result;
            throw new UserFriendlyException("未实现！");

        }

        /// <summary>
        /// 创建CTU入库任务
        /// </summary>
        /// <param name="boxCode"></param>
        /// <returns></returns>
        public async Task<AgvTask> CreateCTUStockInAsync(string boxCode, string startCellCode)
        {
            var box = await _storageBoxManager.GetByBoxCodeAsync(boxCode);
            if (box == null)
            {
                throw new UserFriendlyException("料箱不存在！");
            }
            var startCell = await _cellManager.GetByCodeAsync(startCellCode);
            if (startCell == null)
            {
                throw new UserFriendlyException("入库库位不存在！");
            }
            var endCell = await _cellManager.AllocationCellForCTUInAsync((int)startCell.WarehouseId);
            if (endCell == null)
            {
                throw new UserFriendlyException("没有可分配的库位！");
            }
            await _cellManager.SetSelectedAsync(startCell.CellCode);//设置库位状态锁定
            await _cellManager.SetSelectedAsync(endCell.CellCode);//设置库位状态锁定
            


            var reqCode = Guid.NewGuid().ToString("N");
            var taskTyp = CTUInTaskType;
            string[] userCallCodePath = new string[2];
            userCallCodePath[0] = startCell.CellName + "${05}";//按照仓位下达任务
            userCallCodePath[1] = endCell.CellName + "${05}";//按照仓位下达任务
            if (!await IsExistBoxTask(boxCode, taskTyp))
            {
                var entity = new AgvTask(reqCode, taskTyp, null, userCallCodePath, boxCode,
                startCell.CellName, endCell.CellName, box.CtnrTyp);
                var result = await _agvTaskRepository.InsertAsync(entity, true);
                await SetAsExecutingAsync(result.Id);

                ////检查是否可以执行任务
                //await AssignCTUStockInAsync(1);

                return result;
            }
            else
            {
                throw new UserFriendlyException("料箱已存在AGV任务！");
            }
        }

        public async Task<AgvTask> CreateCTUStockInByStockTaskAsync(int stockTaskId,string boxCode,string ctnrTyp, string startCellName, string endCellName)
        {
            var reqCode = Guid.NewGuid().ToString("N");
            var taskTyp = CTUInTaskType;
            string[] userCallCodePath = new string[2];
            userCallCodePath[0] = startCellName + "${05}";//按照仓位下达任务
            userCallCodePath[1] = endCellName + "${05}";//按照仓位下达任务
            if (!await IsExistBoxTask(boxCode, taskTyp))
            {
                var entity = new AgvTask(reqCode, taskTyp, null, userCallCodePath, boxCode,
                startCellName, endCellName, ctnrTyp, stockTaskId);
                var result = await _agvTaskRepository.InsertAsync(entity, true);
                Log.Debug($"Task:{stockTaskId.ToString()} CreateCTUStockInByStockTaskAsync is Insert Data:{JsonConvert.SerializeObject(entity)}。");
                await SetAsExecutingAsync(result.Id);

                ////检查是否可以执行任务
                //await AssignCTUStockInAsync(1);

                return result;
            }
            else
            {
                throw new UserFriendlyException("料箱已存在CTU任务！");
            }
        }
        /// <summary>
        /// 创建缓存线空箱入仓库任务（使用F017任务类型）
        /// </summary>
        /// <param name="stockTaskId"></param>
        /// <param name="boxCode"></param>
        /// <param name="ctnrTyp"></param>
        /// <param name="startCellName"></param>
        /// <param name="endCellName"></param>
        /// <returns></returns>
        public async Task<AgvTask> CreateF017StockInByStockTaskAsync(int stockTaskId, string boxCode, string ctnrTyp, string startCellName, string endCellName)
        {
            var reqCode = Guid.NewGuid().ToString("N");
            var taskTyp = F017TaskType; // 从配置文件读取任务类型F017
            string[] userCallCodePath = new string[2];
            userCallCodePath[0] = startCellName + "${05}";//按照仓位下达任务
            userCallCodePath[1] = endCellName + "${05}";//按照仓位下达任务
            if (!await IsExistBoxTask(boxCode, taskTyp))
            {
                var entity = new AgvTask(reqCode, taskTyp, null, userCallCodePath, boxCode,
                startCellName, endCellName, ctnrTyp, stockTaskId);
                var result = await _agvTaskRepository.InsertAsync(entity, true);
                Log.Debug($"Task:{stockTaskId.ToString()} CreateF017StockInByStockTaskAsync is Insert Data:{JsonConvert.SerializeObject(entity)}。");
                await SetAsExecutingAsync(result.Id);

                return result;
            }
            else
            {
                throw new UserFriendlyException("料箱已存在F017任务！");
            }
        }
        /// <summary>
        /// 热翻空箱入大输送线上层（固定 RCS 任务模板 F006）
        /// </summary>
        public async Task<AgvTask> CreateHotFlipEmptyBoxToUpperBigConveyorStockInByStockTaskAsync(int stockTaskId, string boxCode, string ctnrTyp, string startCellName, string endCellName)
        {
            var taskTyp = HotFlipEmptyToUpperBigConveyorTaskType;
            var reqCode = Guid.NewGuid().ToString("N");
            string[] userCallCodePath = new string[2];
            userCallCodePath[0] = startCellName + "${05}";
            userCallCodePath[1] = endCellName + "${05}";
            if (!await IsExistBoxTask(boxCode, taskTyp))
            {
                var entity = new AgvTask(reqCode, taskTyp, null, userCallCodePath, boxCode,
                startCellName, endCellName, ctnrTyp, stockTaskId);
                var result = await _agvTaskRepository.InsertAsync(entity, true);
                Log.Debug($"Task:{stockTaskId} CreateHotFlipEmptyBoxToUpperBigConveyorStockInByStockTaskAsync Insert:{JsonConvert.SerializeObject(entity)}");
                await SetAsExecutingAsync(result.Id);

                return result;
            }

            throw new UserFriendlyException($"料箱已存在{HotFlipEmptyToUpperBigConveyorTaskType}任务！");
        }
        //输送线入库
        public async Task<AgvTask> CreateSSXCTUStockInByStockTaskAsync(int stockTaskId, string boxCode, string ctnrTyp, string startCellName, string endCellName)
        {
            ctnrTyp = "3";  //输送线入库 容器类型写死为3
            var reqCode = Guid.NewGuid().ToString("N");
            var taskTyp = SSXCTUInTaskType;
            string[] userCallCodePath = new string[2];
            userCallCodePath[0] = startCellName + "${05}";//按照仓位下达任务
            userCallCodePath[1] = endCellName + "${05}";//按照仓位下达任务
            if (!await IsExistBoxTask(boxCode, taskTyp))
            {
                var entity = new AgvTask(reqCode, taskTyp, null, userCallCodePath, boxCode,
                startCellName, endCellName, ctnrTyp, stockTaskId);
                var result = await _agvTaskRepository.InsertAsync(entity, true);
                Log.Debug($"Task:{stockTaskId.ToString()} CreateCTUStockInByStockTaskAsync is Insert Data:{JsonConvert.SerializeObject(entity)}。");

                // RCS 是数据库事务之外的系统。必须先提交 StockTask、AGVTask 和库位锁定，
                // 再下发任务；否则 RCS 已接单但本地事务回滚时，回调将找不到 AGVTask，
                // 已分配的目标库位也会被错误地再次分配。
                result.SetAsExecuting();
                await _agvTaskRepository.UpdateAsync(result, true);

                var currentUnitOfWork = _unitOfWorkManager.Current;
                if (currentUnitOfWork == null)
                {
                    throw new UserFriendlyException("输送线入库任务必须在工作单元中创建");
                }

                currentUnitOfWork.OnCompleted(async () =>
                {
                    try
                    {
                        Log.Information(
                            $"输送线入库任务本地事务已提交，开始下发RCS。" +
                            $"Task:{stockTaskId} AGVTask:{result.Id} ReqCode:{result.ReqCode} " +
                            $"Box:{result.BoxCode} Start:{result.StartPositionCode} End:{result.EndPositionCode}");

                        var response = await _rcsApiManager.CreateCTUTaskAsync(
                            result.ReqCode,
                            result.TaskTyp,
                            result.CtnrTyp,
                            userCallCodePath,
                            result.Id.ToString(),
                            result.BoxCode);

                        if (response.Code != "0")
                        {
                            // 现场已确认 RCS 可能返回非零但仍实际执行任务，因此这里不能删除
                            // 本地任务或释放库位。保留任务和库位锁定，等待 RCS 回调或人工对账。
                            Log.Error(
                                $"输送线入库任务下发RCS结果不确定，已保留本地任务及库位锁定。" +
                                $"Task:{stockTaskId} AGVTask:{result.Id} ReqCode:{result.ReqCode} " +
                                $"Box:{result.BoxCode} Code:{response.Code} Message:{response.Message} Data:{response.Data}");
                            return;
                        }

                        Log.Information(
                            $"输送线入库任务下发RCS成功。Task:{stockTaskId} AGVTask:{result.Id} " +
                            $"ReqCode:{result.ReqCode} Box:{result.BoxCode}");
                    }
                    catch (Exception ex)
                    {
                        // 超时、断网等情况下同样无法断定 RCS 没有接单。保留本地记录和
                        // 库位锁定，使后续回调仍可关联，并避免其他容器重复分配该库位。
                        Log.Error(
                            ex,
                            $"输送线入库任务下发RCS异常，已保留本地任务及库位锁定。" +
                            $"Task:{stockTaskId} AGVTask:{result.Id} ReqCode:{result.ReqCode} " +
                            $"Box:{result.BoxCode} Start:{result.StartPositionCode} End:{result.EndPositionCode}");
                    }
                });

                return result;
            }
            else
            {
                throw new UserFriendlyException("料箱已存在CTU任务！");
            }
        }

        public async Task<AgvTask> CreateCTUStockInAsync(string boxCode, Cell startCell, Cell endCell
            ,string reqCode, string taskTyp, string[] userCallCodePath)
        {
            //检查料箱编码不存在则创建
            var box = await _storageBoxManager.GetByBoxCodeAsync(boxCode);
            await _cellManager.SetSelectedAsync(startCell.CellCode);//设置库位状态锁定
            await _cellManager.SetSelectedAsync(endCell.CellCode);//设置库位状态锁定
            if (!await IsExistBoxTask(boxCode, taskTyp))
            {
                var entity = new AgvTask(reqCode, taskTyp, null, userCallCodePath, boxCode,
                startCell.CellName, endCell.CellName, box.CtnrTyp);
                var result = await _agvTaskRepository.InsertAsync(entity, true);
                //await SetAsExecutingAsync(result.Id);
                return result;
            }
            else
            {
                throw new UserFriendlyException("料箱已存在AGV任务！");
            }
        }
        /// <summary>
        /// 自动下达入库任务
        /// </summary>
        /// <param name="waveSum"></param>
        /// <returns></returns>
        public async Task AssignCTUStockInAsync(int waveSum)
        {
            var agvTaskList = await _agvTaskRepository.GetListAsync(f => f.AgvTaskStatus == AgvTaskStatus.WaitingExecuting & f.TaskTyp == CTUInTaskType);
            if (agvTaskList.Count < waveSum)
            {
                return;
            }
            var sortList = agvTaskList.OrderBy(f => f.CreationTime).ToList();
            for (int i = sortList.Count - 1; i >= 0; i--)
            {
                //当前设置为自动完成
                await SetAsCompletedAsync(sortList[i].Id);
                //后续调整为调用CTU执行任务
            }

        }

  
        public async Task<AgvTask> CreateCTUStockOutAsync(string boxCode, string endCellCode = null)
        {
            //var goodsEntity = await _storageBoxManager.GetGoodsByBoxCodeAsync(boxCode);
            var box = await _storageBoxManager.GetByBoxCodeAsync(boxCode);
            if (box == null)
            {
                throw new UserFriendlyException("料箱不存在！");
            }
            var startCell = await _cellManager.GetByIdAsync(box.CellId);
            if (startCell == null)
            {
                throw new UserFriendlyException("料箱对应库位不存在！");
            }
            if (startCell.CellStorageType != "CTUCell")
            {
                throw new UserFriendlyException("出库库位不是CTU类型！");
            }
            Cell endCell = null;
            if (endCellCode == null)
            {
                //分配分拨墙库位
                endCell = await _cellManager.AllocationCellForCTUOutAsync((int)startCell.WarehouseId);

            }
            else
            {
                endCell = await _cellManager.GetByCodeAsync(endCellCode);
            }
            if (endCell == null)
            {
                throw new UserFriendlyException("没有可分配的库位！");
            }
            await _cellManager.SetSelectedAsync(startCell.CellCode);//设置库位状态锁定
            await _cellManager.SetSelectedAsync(endCell.CellCode);//设置库位状态锁定
            var reqCode = Guid.NewGuid().ToString("N");
            var taskTyp = CTUOutTaskType;
            string[] userCallCodePath = new string[2];
            userCallCodePath[0] = startCell.CellName + "${05}";
            userCallCodePath[1] = endCell.CellName + "${05}";
            var entity = new AgvTask(reqCode, taskTyp, null, userCallCodePath, boxCode,
                startCell.CellName, endCell.CellName, box.CtnrTyp);
            //var entity = new AgvTask(reqCode, taskTyp, null,null);
            var result = await _agvTaskRepository.InsertAsync(entity, true);
            await SetAsExecutingAsync(result.Id);
            ////检查是否可以执行任务
            //await AssignCTUStockOutAsync(1);

            return result;

        }
        [UnitOfWork]
        public async Task<AgvTask> CreateCTUStockOutByStockTaskAsync(int stockTaskId, string boxCode, string ctnrTyp, string startCellName, string endCellName)
        {
            Log.Debug($"开始创建CTU任务:{stockTaskId}");
            var reqCode = Guid.NewGuid().ToString("N");
            var taskTyp = CTUOutTaskType;
            string[] userCallCodePath = new string[2];
            userCallCodePath[0] = startCellName + "${05}";//按照仓位下达任务
            userCallCodePath[1] = endCellName + "${05}";//按照仓位下达任务
            if (!await IsExistBoxTask(boxCode, taskTyp))
            {
                var entity = new AgvTask(reqCode, taskTyp, null, userCallCodePath, boxCode,
                startCellName, endCellName, ctnrTyp, stockTaskId);
                
                 var result = await _agvTaskRepository.InsertAsync(entity, true);

                //20230802 增加工作单元完成回调  测试OK

                _unitOfWorkManager.Current.OnCompleted(async () => {
                    Log.Information($"Lims调用CreateCTUStockOutAsync 工作单元调用完成 开始回调");
                    await SetAsExecutingAsync(result.Id);
                    Log.Information($"Lims调用CreateCTUStockOutAsync 工作单元调用完成 回调完成");
                    //Console.WriteLine("工作单元调用完成");
                    //return Task.CompletedTask;
                });
                ////检查是否可以执行任务
                //await AssignCTUStockInAsync(1);

                return result;
            }
            else
            {
                Log.Warning($"创建CTU任务失败:{stockTaskId}");
                throw new UserFriendlyException("料箱已存在CTU任务！");
            }
        }
        [UnitOfWork]
        public async Task<AgvTask> CreateF016StockOutByStockTaskAsync(int stockTaskId, string boxCode, string ctnrTyp, string startCellName, string endCellName)
        {
            Log.Debug($"开始创建F016任务:{stockTaskId}");
            var reqCode = Guid.NewGuid().ToString("N");
            var taskTyp = F016TaskType;
            string[] userCallCodePath = new string[2];
            userCallCodePath[0] = startCellName + "${05}";//按照仓位下达任务
            userCallCodePath[1] = endCellName + "${05}";//按照仓位下达任务
            if (!await IsExistBoxTask(boxCode, taskTyp))
            {
                var entity = new AgvTask(reqCode, taskTyp, null, userCallCodePath, boxCode,
                startCellName, endCellName, ctnrTyp, stockTaskId);
                
                 var result = await _agvTaskRepository.InsertAsync(entity, true);

                //20230802 增加工作单元完成回调  测试OK

                _unitOfWorkManager.Current.OnCompleted(async () => {
                    Log.Information($"Lims调用CreateF016StockOutAsync 工作单元调用完成 开始回调");
                    await SetAsExecutingAsync(result.Id);
                    Log.Information($"Lims调用CreateF016StockOutAsync 工作单元调用完成 回调完成");
                    //Console.WriteLine("工作单元调用完成");
                    //return Task.CompletedTask;
                });
                ////检查是否可以执行任务
                //await AssignCTUStockInAsync(1);

                return result;
            }
            else
            {
                Log.Warning($"创建F016任务失败:{stockTaskId}");
                throw new UserFriendlyException("料箱已存在F016任务！");
            }
        }

        [UnitOfWork]
        public async Task<AgvTask> CreateF021StockOutByStockTaskAsync(int stockTaskId, string boxCode, string ctnrTyp, string startCellName, string endCellName)
        {
            Log.Debug($"开始创建F021任务:{stockTaskId}");
            var reqCode = Guid.NewGuid().ToString("N");
            var taskTyp = F021TaskType;
            string[] userCallCodePath = new string[2];
            userCallCodePath[0] = startCellName + "${05}";
            userCallCodePath[1] = endCellName + "${05}";
            if (!await IsExistBoxTask(boxCode, taskTyp))
            {
                var entity = new AgvTask(reqCode, taskTyp, null, userCallCodePath, boxCode,
                startCellName, endCellName, ctnrTyp, stockTaskId);

                var result = await _agvTaskRepository.InsertAsync(entity, true);

                _unitOfWorkManager.Current.OnCompleted(async () => {
                    Log.Information($"CreateF021StockOut 工作单元调用完成 开始回调");
                    await SetAsExecutingAsync(result.Id);
                    Log.Information($"CreateF021StockOut 工作单元调用完成 回调完成");
                });

                return result;
            }
            else
            {
                Log.Warning($"创建F021任务失败:{stockTaskId}");
                throw new UserFriendlyException("料箱已存在F021任务！");
            }
        }

        [UnitOfWork]
        public async Task<AgvTask> CreateRKMStockOutByStockTaskAsync(int stockTaskId, string boxCode, string ctnrTyp, string startCellName, string endCellName)
        {
            Log.Debug($"开始创建RKM001任务:{stockTaskId}");
            var reqCode = Guid.NewGuid().ToString("N");
            var taskTyp = RKMTaskType;
            string[] userCallCodePath = new string[2];
            userCallCodePath[0] = startCellName + "${05}";//按照仓位下达任务
            userCallCodePath[1] = endCellName + "${05}";//按照仓位下达任务
            if (!await IsExistBoxTask(boxCode, taskTyp))
            {
                var entity = new AgvTask(reqCode, taskTyp, null, userCallCodePath, boxCode,
                startCellName, endCellName, ctnrTyp, stockTaskId);
                
                 var result = await _agvTaskRepository.InsertAsync(entity, true);

                //20230802 增加工作单元完成回调  测试OK

                _unitOfWorkManager.Current.OnCompleted(async () => {
                    Log.Information($"Lims调用CreateRKMStockOutAsync 工作单元调用完成 开始回调");
                    await SetRKMAsExecutingAsync(result.Id);
                    Log.Information($"Lims调用CreateRKMStockOutAsync 工作单元调用完成 回调完成");
                    //Console.WriteLine("工作单元调用完成");
                    //return Task.CompletedTask;
                });
                ////检查是否可以执行任务
                //await AssignCTUStockInAsync(1);

                return result;
            }
            else
            {
                Log.Warning($"创建RKM001任务失败:{stockTaskId}");
                throw new UserFriendlyException("料箱已存在RKM001任务！");
            }
        }

        /// <summary>
        /// 创建CTU移库任务
        /// </summary>
        /// <param name="stockTaskId">StockTask任务ID</param>
        /// <param name="boxCode">容器编码</param>
        /// <param name="ctnrTyp">容器类型</param>
        /// <param name="startCellName">起始库位名称</param>
        /// <param name="endCellName">目标库位名称</param>
        /// <returns></returns>
        [UnitOfWork]
        public async Task<AgvTask> CreateCTUTransferByStockTaskAsync(int stockTaskId, string boxCode, string ctnrTyp, string startCellName, string endCellName)
        {
            Log.Debug($"开始创建CTU移库任务:{stockTaskId}");
            var reqCode = Guid.NewGuid().ToString("N");
            var taskTyp = CTUTransferTaskType;
            string[] userCallCodePath = new string[2];
            userCallCodePath[0] = startCellName + "${05}"; //按照仓位下达任务
            userCallCodePath[1] = endCellName + "${05}";   //按照仓位下达任务
            
            if (!await IsExistBoxTask(boxCode, taskTyp))
            {
                var entity = new AgvTask(reqCode, taskTyp, null, userCallCodePath, boxCode,
                    startCellName, endCellName, ctnrTyp, stockTaskId);
                
                var result = await _agvTaskRepository.InsertAsync(entity, true);
                
                // 工作单元完成后下发任务到RCS
                _unitOfWorkManager.Current.OnCompleted(async () => {
                    Log.Information($"CreateCTUTransferAsync 工作单元调用完成 开始回调");
                    await SetAsExecutingAsync(result.Id);
                    Log.Information($"CreateCTUTransferAsync 工作单元调用完成 回调完成");
                });
                
                return result;
            }
            else
            {
                Log.Warning($"创建CTU移库任务失败:{stockTaskId}，料箱已存在任务");
                throw new UserFriendlyException("料箱已存在CTU任务！");
            }
        }

        /// <summary>
        /// 地面-热翻斗备料：CTU搬运至93排备料位（RCS模板 F0004）
        /// </summary>
        [UnitOfWork]
        public async Task<AgvTask> CreateGroundHotFlipperPrepareByStockTaskAsync(int stockTaskId, string boxCode, string ctnrTyp, string startCellName, string endCellName)
        {
            Log.Debug($"开始创建地面-热翻斗备料任务:{stockTaskId}");
            var reqCode = Guid.NewGuid().ToString("N");
            var taskTyp = GroundHotFlipperPrepareTaskType;
            string[] userCallCodePath = new string[2];
            userCallCodePath[0] = startCellName + "${05}";
            userCallCodePath[1] = endCellName + "${05}";

            if (!await IsExistBoxTask(boxCode, taskTyp))
            {
                var entity = new AgvTask(reqCode, taskTyp, null, userCallCodePath, boxCode,
                    startCellName, endCellName, ctnrTyp, stockTaskId);

                var result = await _agvTaskRepository.InsertAsync(entity, true);

                _unitOfWorkManager.Current.OnCompleted(async () => {
                    Log.Information($"CreateGroundHotFlipperPrepare 工作单元调用完成 开始回调");
                    await SetAsExecutingAsync(result.Id);
                    Log.Information($"CreateGroundHotFlipperPrepare 工作单元调用完成 回调完成");
                });

                return result;
            }
            else
            {
                Log.Warning($"创建地面-热翻斗备料任务失败:{stockTaskId}，料箱已存在任务");
                throw new UserFriendlyException("料箱已存在地面-热翻斗备料任务！");
            }
        }

        /// <summary>
        /// 创建缓存备料快空满交换任务
        /// </summary>
        /// <param name="stockTaskId">StockTask任务ID</param>
        /// <param name="boxCode">容器编码</param>
        /// <param name="ctnrTyp">容器类型</param>
        /// <param name="startCellName">起始库位名称</param>
        /// <param name="endCellName">目标库位名称</param>
        /// <param name="emptyStartCellName">空起点库位名称（固定92-3-2）</param>
        /// <param name="emptyEndCellName">空终点库位名称</param>
        /// <returns></returns>
        [UnitOfWork]
        public async Task<AgvTask> CreateHCKMTransferByStockTaskAsync(int stockTaskId, string boxCode, string ctnrTyp, string startCellName, string endCellName, string emptyStartCellName, string emptyEndCellName)
        {
            Log.Debug($"开始创建缓存备料快空满交换任务:{stockTaskId}");
            var reqCode = Guid.NewGuid().ToString("N");
            var taskTyp = HCKMTaskType;
            // 使用4个点的数组：起点、终点、空起点、空终点
            string[] userCallCodePath = new string[4];
            userCallCodePath[0] = startCellName + "${05}";      // 起点
            userCallCodePath[1] = endCellName + "${05}";        // 终点
            userCallCodePath[2] = emptyStartCellName + "${05}"; // 空起点（92-3-2）
            userCallCodePath[3] = emptyEndCellName + "${05}";   // 空终点
            
            if (!await IsExistBoxTask(boxCode, taskTyp))
            {
                var entity = new AgvTask(reqCode, taskTyp, null, userCallCodePath, boxCode,
                    startCellName, endCellName, ctnrTyp, stockTaskId);
                
                var result = await _agvTaskRepository.InsertAsync(entity, true);
                
                // 工作单元完成后下发任务到RCS
                _unitOfWorkManager.Current.OnCompleted(async () => {
                    Log.Information($"CreateHCKMTransferAsync 工作单元调用完成 开始回调");
                    await SetAsExecutingAsync(result.Id);
                    Log.Information($"CreateHCKMTransferAsync 工作单元调用完成 回调完成");
                });
                
                return result;
            }
            else
            {
                Log.Warning($"创建缓存备料快空满交换任务失败:{stockTaskId}，料箱已存在任务");
                throw new UserFriendlyException("料箱已存在缓存备料快空满交换任务！");
            }
        }

        [UnitOfWork]
        public async Task<AgvTask> CreateSSXCTUStockOutByStockTaskAsync(int stockTaskId, string boxCode, string ctnrTyp, string startCellName, string endCellName)
        {
            Log.Debug($"开始创建CTU任务:{stockTaskId}");
            var reqCode = Guid.NewGuid().ToString("N");
            var taskTyp = SSXCTUOutTaskType;
            string[] userCallCodePath = new string[2];
            userCallCodePath[0] = startCellName + "${05}";//按照仓位下达任务
            userCallCodePath[1] = endCellName + "${05}";//按照仓位下达任务
            if (!await IsExistBoxTask(boxCode, taskTyp))
            {
                var entity = new AgvTask(reqCode, taskTyp, null, userCallCodePath, boxCode,
                startCellName, endCellName, ctnrTyp, stockTaskId);

                var result = await _agvTaskRepository.InsertAsync(entity, true);

                //20230802 增加工作单元完成回调  测试OK

                _unitOfWorkManager.Current.OnCompleted(async () => {
                    Log.Information($"Lims调用CreateCTUStockOutAsync 工作单元调用完成 开始回调");
                    await SetAsExecutingAsync(result.Id);
                    Log.Information($"Lims调用CreateCTUStockOutAsync 工作单元调用完成 回调完成");
                    //Console.WriteLine("工作单元调用完成");
                    //return Task.CompletedTask;
                });
                ////检查是否可以执行任务
                //await AssignCTUStockInAsync(1);

                return result;
            }
            else
            {
                Log.Warning($"创建CTU任务失败:{stockTaskId}");
                throw new UserFriendlyException("料箱已存在CTU任务！");
            }
        }


        [UnitOfWork]
        public async Task<AgvTask> CreateDZCTUStockOutByStockTaskAsync(int stockTaskId, string boxCode, string ctnrTyp, string startCellName, string endCellName)
        {
            Log.Debug($"开始创建CTU任务:{stockTaskId}");
            var reqCode = Guid.NewGuid().ToString("N");
            var taskTyp = CTUOutDZTaskType;
            string[] userCallCodePath = new string[2];
            userCallCodePath[0] = startCellName + "${05}";//按照仓位下达任务
            userCallCodePath[1] = endCellName + "${05}";//按照仓位下达任务
            if (!await IsExistBoxTask(boxCode, taskTyp))
            {
                var entity = new AgvTask(reqCode, taskTyp, null, userCallCodePath, boxCode,
                startCellName, endCellName, ctnrTyp, stockTaskId);

                var result = await _agvTaskRepository.InsertAsync(entity, true);

                //20230802 增加工作单元完成回调  测试OK

                _unitOfWorkManager.Current.OnCompleted(async () => {
                    Log.Information($"Lims调用CreateCTUStockOutAsync 工作单元调用完成 开始回调");
                    await SetAsExecutingAsync(result.Id);
                    Log.Information($"Lims调用CreateCTUStockOutAsync 工作单元调用完成 回调完成");
                    //Console.WriteLine("工作单元调用完成");
                    //return Task.CompletedTask;
                });
                ////检查是否可以执行任务
                //await AssignCTUStockInAsync(1);

                return result;
            }
            else
            {
                Log.Warning($"创建CTU任务失败:{stockTaskId}");
                throw new UserFriendlyException("料箱已存在CTU任务！");
            }
        }
        /// <summary>
        /// 自动下达出库任务
        /// </summary>
        /// <param name="waveSum"></param>
        /// <returns></returns>
        public async Task AssignCTUStockOutAsync(int waveSum)
        {
            var agvTaskList = await _agvTaskRepository.GetListAsync(f => f.AgvTaskStatus == AgvTaskStatus.WaitingExecuting & f.TaskTyp == CTUOutTaskType);
            if (agvTaskList.Count < waveSum)
            {
                return;
            }
            var sortList = agvTaskList.OrderBy(f => f.CreationTime).ToList();
            for (int i = sortList.Count - 1; i >= 0; i--)
            {
                //当前设置为自动完成
                await SetAsCompletedAsync(sortList[i].Id);
                //后续调整为调用CTU执行任务
            }

        }
        /// <summary>
        /// 下达CTU任务 调用接口
        /// </summary>
        /// <param name="reqCode"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        public async Task AssignCTUStockInAsync(string reqCode)
        {
            var agvTask = await _agvTaskRepository.FindByReqCodeAsync(reqCode);
            if (agvTask == null)
            {
                throw new UserFriendlyException("没有可分配的库位！");
            }
            agvTask.AgvTaskStatus = AgvTaskStatus.Created;
            //调用API接口
            await _rcsApiManager.CreateTaskAsync(reqCode);
            agvTask.AgvTaskStatus = AgvTaskStatus.WaitingContinue;
            await _agvTaskRepository.UpdateAsync(agvTask);
        }
        public async Task ExcuteCTUStockInAsync(string reqCode)
        {
            var agvTask = await _agvTaskRepository.FindByReqCodeAsync(reqCode);
            if (agvTask == null)
            {
                throw new UserFriendlyException("没有可分配的库位！");
            }
            agvTask.AgvTaskStatus = AgvTaskStatus.Executing;
            //调用API接口
            await _rcsApiManager.ContinueTaskAsync(reqCode);
            agvTask.AgvTaskStatus = AgvTaskStatus.Executing;
            await _agvTaskRepository.UpdateAsync(agvTask);
        }
        /// <summary>
        /// 完成CTU任务
        /// </summary>
        /// <param name="boxCode"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        public async Task FinishCTUStockInAsync(int id)
        {
            var agvtask=   await _agvTaskRepository.FindByIdAsync(id);
            agvtask.AgvTaskStatus = AgvTaskStatus.Complete;
            await _agvTaskRepository.UpdateAsync(agvtask);
            //更新库位状态
            var cell = await _cellManager.UpdateShelfAsync(agvtask.WbCode);
            //绑定料箱到料架
            await _shelfManager.CreateDetailByBarcodeAsync(agvtask.PodCode, 0, agvtask.MaterialLot, 1);
            //更新料架状态位可用
            await _shelfManager.SetAsEnableAsync(agvtask.PodCode);
            ////更新料架绑定信息
            //await _shelfManager.BindToCellAsync(cell, 0, agvtask.PodCode);

        }
        public async Task DeleteAsync(int agvTaskId)
        {
            var entity = await _agvTaskRepository.FindByIdAsync(agvTaskId);
            if (entity == null)
                throw new UserFriendlyException(message: "物料盒不存在");
            await _agvTaskRepository.DeleteAsync(entity);
        }
        public async Task<AgvTask> UpdateAsync(int id, string reqCode, string clientCode, string taskTyp,
            string wbCode, string podCode, string materialLot)
        {
            var entity = await _agvTaskRepository.FindByIdAsync(id);
            if (entity == null)
                throw new UserFriendlyException(message: "物料盒不存在");
            entity.Update(reqCode, clientCode, taskTyp, wbCode, podCode, materialLot);
            return await _agvTaskRepository.UpdateAsync(entity);
        }
 
        public async Task<AgvTask> CreateDetailAsync(int agvTaskId,
      string positionCode, string type)
        {
            var entity = await _agvTaskRepository.FindByIdAsync(agvTaskId);
            if (entity == null)
                //throw new DataDictionaryDomainException(message: "数据字典不存在");
                throw new UserFriendlyException(message: "物料盒不存在");
            //if (entity.Details.Any(e => e.Id == agvTaskDetailId))
            //{
            //    //throw new DataDictionaryDomainException(message: $"字典项{code}已存在");
            //    throw new UserFriendlyException(message: "物料盒明细项不存在");
            //}
            entity.AddPosition(positionCode, type);
            return await _agvTaskRepository.UpdateAsync(entity);
        }


        public async Task DeleteDetailAsync(int agvTaskId, int agvPositionId)
        {
            var entity = await _agvTaskRepository.FindByIdAsync(agvTaskId,true);
            if (entity == null)
                throw new UserFriendlyException(message: "AGV任务不存在");
            var detail = entity.PositionCodePath.FirstOrDefault(e => e.Id == agvPositionId);
            if (null == detail)
            {
                throw new UserFriendlyException(message: "AGV任务路径不存在");
            }

            entity.PositionCodePath.Remove(detail);
            await _agvTaskRepository.UpdateAsync(entity);
        }


        //[UnitOfWork]
        //public async Task<AgvTask> SetAsCompletedAsync(int agvTaskId)
        //{
        //    try
        //    {
        //        var entity = await _agvTaskRepository.FindByIdAsync(agvTaskId);
        //        if (entity == null)
        //            throw new UserFriendlyException(message: "物料盒不存在");
        //        entity.SetAsCompleted();
        //        //设置库位状态
        //        if (entity.ManageTypeCode == ManageType.NPFullStockIn)
        //        {
        //            var startCell = await _cellRepository.FindAsync((int)entity.StartCellId);
        //            startCell.SetRunStatus(CellRunStatus.Enable.ToString());
        //            startCell.SetCellStatus(CellStatus.Nohave.ToString());
        //            await _cellRepository.UpdateAsync(startCell);
        //            var endCell = await _cellRepository.FindAsync((int)entity.EndCellId);
        //            endCell.SetRunStatus(CellRunStatus.Enable.ToString());
        //            startCell.SetCellStatus(CellStatus.Have.ToString());
        //            await _cellRepository.UpdateAsync(endCell);
        //        }
        //        if (entity.ManageTypeCode == ManageType.NpFullStockOut)
        //        {
        //            var startCell = await _cellRepository.FindAsync((int)entity.StartCellId);
        //            startCell.SetRunStatus(CellRunStatus.Enable.ToString());
        //            startCell.SetCellStatus(CellStatus.Nohave.ToString());
        //            await _cellRepository.UpdateAsync(startCell);
        //            var endCell = await _cellRepository.FindAsync((int)entity.EndCellId);
        //            endCell.SetRunStatus(CellRunStatus.Enable.ToString());
        //            startCell.SetCellStatus(CellStatus.Nohave.ToString());
        //            await _cellRepository.UpdateAsync(endCell);
        //        }
        //        return await _agvTaskRepository.UpdateAsync(entity);
        //    }
        //    catch (Exception e)
        //    {

        //        throw new UserFriendlyException(message: e.Message);
        //    }
        //}
        [UnitOfWork]
        public async Task<AgvTask> SetAsCompletedAsync(int agvTaskId)
        {
            try
            {
                Log.Debug($"AGVTask:{agvTaskId.ToString()} SetAsCompleted is start。");
                var entity = await _agvTaskRepository.FindByIdAsync(agvTaskId, true);
                if (entity == null)
                    throw new UserFriendlyException(message: "AGV任务不存在");
                if (entity.AgvTaskStatus == AgvTaskStatus.Complete)
                {
                    Log.Information(agvTaskId.ToString() + "AgvTask任务重复完成");
                    return entity;
                }
                entity.SetAsCompleted();
                if (entity.TaskTyp == CTUInTaskType || entity.TaskTyp == F017TaskType || entity.TaskTyp == F015TaskType || entity.TaskTyp == HotFlipEmptyToUpperBigConveyorTaskType)
                {
                    ////设置库位状态
                    //var endCell = await _cellManager.SetAsStockInAsync(entity.EndPositionCode);
                    //var startCell = await _cellManager.SetAsStockOutAsync(entity.StartPositionCode);
                    ////更新料箱的库位状态
                    //var box = await _storageBoxManager.UpdateStockCellAsync(entity.BoxCode, endCell.Id);
                    //await CreateStockTaskCTUInAsync(ManageType.CTUStockIn.ToString(), box, startCell, endCell);


                }
                if (entity.TaskTyp == CTUOutTaskType || entity.TaskTyp == F016TaskType || entity.TaskTyp == F021TaskType)
                {
                    ////设置库位状态
                    //var endCell = await _cellManager.SetAsStockInAsync(entity.EndPositionCode);
                    //var startCell = await _cellManager.SetAsStockOutAsync(entity.StartPositionCode);
                    ////更新料箱的库位状态
                    //var box = await _storageBoxManager.UpdateStockCellAsync(entity.BoxCode, endCell.Id);
                    //if (box.Details.Count == 0)
                    //{
                    //    return await _agvTaskRepository.UpdateAsync(entity);
                    //}

                    //同步创建出库任务
                    //await CreateStockTaskCTUOutAsync(ManageType.CTUStockOut.ToString(), box, startCell, endCell);
                    //需要亮灯时调用分拨墙亮灯
                    if (entity.IsTurnOn)
                    {
                        //string billNumber = entity.EntrustOrderNOs;//多委托单的处理
                        //var goods = await _goodsManager.GetListByEntrustOrderNOAsync(billNumber, GoodsStatus.Stocked);
                        int numH3 = 0;
                        int numL3 = 1;
                        try
                        {
                            //int len = billNumber.Length;
                            //numH3 = Convert.ToInt32(billNumber.Substring(len - 3));
                            Log.Warning("调用分拨墙亮灯开始");
                            var endCell = await _cellManager.GetByCodeAsync(entity.EndPositionCode);
                            //通知亮灯料架进行亮灯
                            await _allocWallManager.TurnOnLight(endCell.ControllerIP, Convert.ToInt32(endCell.ChannelPort), (byte)endCell.Id, LightColor.Green, numL3, numH3);
                        }
                        catch (Exception e)
                        {
                            Log.Warning("调用分拨墙失败：" + e.Message);
                            throw new UserFriendlyException(message: e.Message);
                        }
                    }


                }
               
                Log.Debug($"AGVTask:{agvTaskId.ToString()} SetAsCompleted is end");
                return await _agvTaskRepository.UpdateAsync(entity, true);
            }
            catch (Exception e)
            {

                throw new UserFriendlyException(message: e.Message);
            }
        }

        [UnitOfWork]
        public async Task<StockTask> SetAsTaskCompletedAsync(string taskCode, string endPosition)
        {
            try
            {
                Cell endCellB = await _cellManager.GetByNameAsync(endPosition);
                if (endCellB == null)
                {
                    Log.Error($"任务{taskCode}的开始库位{endPosition}不存在");
                    throw new UserFriendlyException(message: $"库位{endPosition}不存在");
                }
                var entitys = await _stockTaskRepository.GetListAsync(f=>f.ManageLaneWay== taskCode);
                if (entitys.Count==0)
                    throw new UserFriendlyException(message: "AGV任务不存在");
                var entity = entitys.FirstOrDefault();
                entity.SetEndCell(endCellB.Id, endCellB.CellCode);
                entity.SetAsCompleted();
                await _stockTaskRepository.UpdateAsync(entity, true);
                //设置库位状态
                var endCell = await _cellManager.SetAsStockInAsync(entity.EndCellCode);
                var startCell = await _cellManager.SetAsStockOutAsync(entity.StartCellCode);
                //////更新料箱的库位状态
                //var box = await _storageBoxManager.UpdateStockCellAsync(entity.StockBarcode, endCell.Id);
                return entity;
            }
            catch (Exception e)
            {

                throw new UserFriendlyException(message: e.Message);
            }
        }

        public async Task<AgvTask> SetAsCancelAsync(int agvTaskId , bool isSync)
        {
            try
            {
                var entity = await _agvTaskRepository.FindByIdAsync(agvTaskId);
                if (entity == null)
                    throw new UserFriendlyException(message: "AGV任务不存在");
                if (entity.AgvTaskStatus == AgvTaskStatus.Complete || entity.AgvTaskStatus == AgvTaskStatus.Cancel)
                    throw new UserFriendlyException(message: "AGV任务已完成或取消");
                entity.SetAsCancel();
                if (entity.TaskTyp == CTUInTaskType || entity.TaskTyp == SSXCTUInTaskType || entity.TaskTyp == F017TaskType || entity.TaskTyp == F015TaskType || entity.TaskTyp == HotFlipEmptyToUpperBigConveyorTaskType)
                {
                    //CTU入库或缓存线空箱入库
                    //设置库位状态
                    var endCell = await _cellManager.SetAsEnableByCellNameAsync(entity.EndPositionCode);
                    Log.Information($"设置目标库位{endCell.CellCode}为Enable");
                    var startCell = await _cellManager.SetAsEnableByCellNameAsync(entity.StartPositionCode);
                    Log.Information($"设置开始库位{startCell.CellCode}为Enable");
                    //var startCell = await _cellManager.SetAsEnableByCellNameAsync(entity.StartPositionCode);
                    //await _storageBoxManager.UpdateStockCellAsync();


                }
                else if (entity.TaskTyp == CTUOutTaskType || entity.TaskTyp == F016TaskType || entity.TaskTyp == F021TaskType)
                {
                    ////CTU出库撤销  出库库位设置未Have
                    //await _cellManager.SetHaveAsync(entity.StartPositionCode);
                    //库位状态恢复
                    //设置库位状态
                    var endCell = await _cellManager.SetAsStockOutAsync(entity.EndPositionCode);
                    var startCell = await _cellManager.SetAsStockInAsync(entity.StartPositionCode);
                    //仪器状态恢复
                }
                else
                {
                    //AGV任务撤销

                }
                if (isSync)
                {
                    string reqCode = Guid.NewGuid().ToString("N");
                    var response = await _rcsApiManager.CancelTaskAsync(reqCode, entity.Id.ToString());
                    if (response.Code != "0")
                    {
                        Log.Error("调用AGV取消任务失败:" + response.Message);
                        if (!response.Message.Contains("任务单不存在") & !response.Message.Contains("已结束或已取消"))
                        {
                            throw new UserFriendlyException(message: response.Message);
                        }
                    }
                    else
                    {
                        //response.
                    }
                    Log.Information("调用AGV取消任务成功，任务ID" + agvTaskId);
                }
                return await _agvTaskRepository.UpdateAsync(entity, true);
            }
            catch (Exception e)
            {

                throw new UserFriendlyException(message: e.Message);
            }
        }

        


        /// <summary>
        /// 下达CTU入库任务
        /// </summary>
        /// <param name="manageTypeCode"></param>
        /// <param name="storageBox"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        [UnitOfWork]
        public async Task<StockTask> CreateStockTaskCTUInAsync(string manageTypeCode, StorageBox storageBox, Cell startCell, Cell endCell)
        {
            var existTasks = await _stockTaskRepository.GetListAsync(f => f.StockBarcode == storageBox.StorageBoxBarcode & f.ManageStatus != ManageStatus.Complete);
            if (existTasks.Count > 0)
            {
                throw new UserFriendlyException(message: $"料箱{storageBox.StorageBoxBarcode}已存在出入库任务");
            }
            var entity = new StockTask(manageTypeCode, storageBox.StorageBoxBarcode, startCell.Id, endCell.Id, startCell.CellCode, endCell.CellCode);

            //await _storageBoxManager.DeleteAllDetailAsync(storageBox.Id, null);
            var saveEntity = await _stockTaskRepository.InsertAsync(entity, true);
            ////解除料盒绑定
            saveEntity.SetAsCompleted();
            return await _stockTaskRepository.UpdateAsync(saveEntity, true);
            //saveEntity.SetAsCompleted();

            //return saveEntity;

        }
        /// <summary>
        /// 中大立德回调创建CTU入库
        /// </summary>
        /// <param name="taskCode"></param>
        /// <param name="boxCode"></param>
        /// <param name="cellName"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        [UnitOfWork]
        public async Task<StockTask> CallCreateStockTaskCTUInAsync(string taskCode, string boxCode, string cellName)
        {
            Cell startCell=await _cellManager.GetByNameAsync(cellName);
            if (startCell == null)
            {
                Log.Error($"任务{taskCode}的开始库位{cellName}不存在");
                throw new UserFriendlyException(message: $"库位{cellName}不存在");
            }
            StorageBox storageBox = await _storageBoxManager.GetByBoxCodeAndCreateAsync(boxCode);
            var existTasks = await _stockTaskRepository.GetListAsync(f => f.ManageLaneWay == taskCode);
            if (existTasks.Count > 0)
            {
                Log.Information($"任务{taskCode}已存在");
                return existTasks.FirstOrDefault();
            }
            var entity = new StockTask(taskCode,ManageType.CTUStockIn.ToString(), storageBox.StorageBoxBarcode, startCell.Id, 0, startCell.CellCode, "");
            return await _stockTaskRepository.InsertAsync(entity, true);
        }
        /// <summary>
        /// 中大立德回调创建CTU出库
        /// </summary>
        /// <param name="taskCode"></param>
        /// <param name="boxCode"></param>
        /// <param name="cellName"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        [UnitOfWork]
        public async Task<StockTask> CallCreateStockTaskCTUOutAsync(string taskCode, string boxCode, string cellName)
        {
            Cell startCell = await _cellManager.GetByNameAsync(cellName);
            if (startCell == null)
            {
                Log.Error($"任务{taskCode}的开始库位{cellName}不存在");
                throw new UserFriendlyException(message: $"库位{cellName}不存在");
            }
            StorageBox storageBox = await _storageBoxManager.GetByBoxCodeAndCreateAsync(boxCode);
            var existTasks = await _stockTaskRepository.GetListAsync(f => f.ManageLaneWay == taskCode);
            if (existTasks.Count > 0)
            {
                Log.Information($"任务{taskCode}已存在");
                return existTasks.FirstOrDefault();
            }
            var entity = new StockTask(taskCode, ManageType.CTUStockOut.ToString(), storageBox.StorageBoxBarcode, startCell.Id, 0, startCell.CellCode, "");
            return await _stockTaskRepository.InsertAsync(entity, true);
        }

        /// <summary>
        /// 下达CTU出库
        /// </summary>
        /// <param name="manageTypeCode"></param>
        /// <param name="storageBox"></param>
        /// <param name="storageBoxDetails"></param>
        /// <param name="endCellCode"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        [UnitOfWork]
        public async Task<StockTask> CreateStockTaskCTUOutAsync(string manageTypeCode, StorageBox storageBox, Cell startCell, Cell endCell)
        {
            var existTasks = await _stockTaskRepository.GetListAsync(f => f.StockBarcode == storageBox.StorageBoxBarcode
            & f.ManageTypeCode == Enum.Parse<ManageType>(manageTypeCode)
            & f.ManageStatus != ManageStatus.Complete);
            if (existTasks.Count > 0)
            {
                throw new UserFriendlyException(message: $"料箱{storageBox.StorageBoxBarcode}已存在出入库任务");
            }
            var entity = new StockTask(manageTypeCode, storageBox.StorageBoxBarcode, startCell.Id, endCell.Id, startCell.CellCode, endCell.CellCode);
            var saveEntity = await _stockTaskRepository.InsertAsync(entity, true);
            //将任务自动完成
            ////解除料盒绑定
            saveEntity.SetAsCompleted();
            return await _stockTaskRepository.UpdateAsync(saveEntity, true);
            //return saveEntity;

        }
        [UnitOfWork]
        public async Task<AgvTask> SetAsExecutingAsync(int agvTaskId)
        {
            try
            {
                var entity = await _agvTaskRepository.FindByIdAsync(agvTaskId);
                if (entity == null)
                    throw new UserFriendlyException(message: "AGV任务不存在");
                entity.SetAsExecuting();

                if (entity.TaskTyp == CTUInTaskType || entity.TaskTyp == SSXCTUInTaskType || entity.TaskTyp == F017TaskType || entity.TaskTyp == F015TaskType || entity.TaskTyp == HotFlipEmptyToUpperBigConveyorTaskType)
                {
                    //string ctnrTyp = "1";//中大立德默认容易类型
                    //设置AGV执行任务
                    string[] userCallCodePath = new string[2];
                    userCallCodePath[0] = entity.StartPositionCode + "${05}";
                    userCallCodePath[1] = entity.EndPositionCode + "${05}";
                    var response = await _rcsApiManager.CreateCTUTaskAsync(entity.ReqCode, entity.TaskTyp, entity.CtnrTyp, userCallCodePath
                        , entity.Id.ToString(), entity.BoxCode);
                    if (response.Code != "0")
                    {
                        Log.Error($"Task:{entity.StockTaskId.ToString()} AGVTask:{agvTaskId.ToString()} SetAsExecuting is fail ErrorMsg:{response.Message}。");
                        //Log.Error("调用AGV创建任务失败:" + response.Message);
                        throw new UserFriendlyException(message: response.Message);
                    }
                    else
                    {
                        Log.Debug($"Task:{entity.StockTaskId.ToString()} AGVTask:{agvTaskId.ToString()} SetAsExecuting is success Data:{JsonConvert.SerializeObject(entity)}。");
                        //response.
                    }
                }
                else if (entity.TaskTyp == CTUOutTaskType || entity.TaskTyp == SSXCTUOutTaskType || entity.TaskTyp == CTUOutDZTaskType || entity.TaskTyp == F016TaskType || entity.TaskTyp == F021TaskType || entity.TaskTyp == RKMTaskType)
                {
                    //string ctnrTyp = "1";//中大立德默认容易类型
                    //设置AGV执行任务
                    string[] userCallCodePath = new string[2];
                    userCallCodePath[0] = entity.StartPositionCode + "${05}";
                    userCallCodePath[1] = entity.EndPositionCode + "${05}";
                    var response = await _rcsApiManager.CreateCTUTaskAsync(entity.ReqCode, entity.TaskTyp, entity.CtnrTyp, userCallCodePath
                        , entity.Id.ToString(), entity.BoxCode);
                    if (response.Code != "0")
                    {
                        Log.Error($"Task:{entity.StockTaskId.ToString()} AGVTask:{agvTaskId.ToString()} SetAsExecuting is fail ErrorMsg:{response.Message}。");
                        //Log.Error("调用AGV创建任务失败:" + response.Message);
                        throw new UserFriendlyException(message: response.Message);
                    }
                    else
                    {
                        Log.Debug($"Task:{entity.StockTaskId.ToString()} AGVTask:{agvTaskId.ToString()} SetAsExecuting is success Data:{JsonConvert.SerializeObject(entity)}。");
                        //response.
                    }
                }
                else if (entity.TaskTyp == CTUTransferTaskType || entity.TaskTyp == GroundHotFlipperPrepareTaskType)
                {
                    //移库任务处理 / 地面-热翻斗备料（双点路径，下发RCS）
                    //设置AGV执行任务
                    string[] userCallCodePath = new string[2];
                    userCallCodePath[0] = entity.StartPositionCode + "${05}";
                    userCallCodePath[1] = entity.EndPositionCode + "${05}";
                    var response = await _rcsApiManager.CreateCTUTaskAsync(entity.ReqCode, entity.TaskTyp, entity.CtnrTyp, userCallCodePath
                        , entity.Id.ToString(), entity.BoxCode);
                    if (response.Code != "0")
                    {
                        Log.Error($"Task:{entity.StockTaskId.ToString()} AGVTask:{agvTaskId.ToString()} CTU任务下发RCS失败 ErrorMsg:{response.Message}。");
                        throw new UserFriendlyException(message: response.Message);
                    }
                    else
                    {
                        Log.Information($"Task:{entity.StockTaskId.ToString()} AGVTask:{agvTaskId.ToString()} CTU任务下发RCS成功 Data:{JsonConvert.SerializeObject(entity)}。");
                    }
                }
                else if (entity.TaskTyp == HCKMTaskType)
                {
                    //缓存备料快空满交换任务处理
                    //设置AGV执行任务，使用4个点的路径：起点、终点、空起点、空终点
                    string[] userCallCodePath = JsonConvert.DeserializeObject<string[]>(entity.UserCallCodePath);
                    if (userCallCodePath == null || userCallCodePath.Length != 4)
                    {
                        Log.Error($"Task:{entity.StockTaskId.ToString()} AGVTask:{agvTaskId.ToString()} HCKM任务路径信息错误，UserCallCodePath:{entity.UserCallCodePath}。");
                        throw new UserFriendlyException(message: "HCKM任务路径信息错误");
                    }
                    var response = await _rcsApiManager.CreateCTUTaskAsync(entity.ReqCode, entity.TaskTyp, entity.CtnrTyp, userCallCodePath
                        , entity.Id.ToString(), entity.BoxCode);
                    if (response.Code != "0")
                    {
                        Log.Error($"Task:{entity.StockTaskId.ToString()} AGVTask:{agvTaskId.ToString()} HCKM缓存备料快空满交换任务下发RCS失败 ErrorMsg:{response.Message}。");
                        throw new UserFriendlyException(message: response.Message);
                    }
                    else
                    {
                        Log.Information($"Task:{entity.StockTaskId.ToString()} AGVTask:{agvTaskId.ToString()} HCKM缓存备料快空满交换任务下发RCS成功 Data:{JsonConvert.SerializeObject(entity)}。");
                    }
                }
                return await _agvTaskRepository.UpdateAsync(entity, true);
            }
            catch (Exception e)
            {
                Log.Error($"AGVTask:{agvTaskId.ToString()} SetAsExecuting is fail ErrorMsg:{e.Message}。");
                throw new UserFriendlyException(message: e.Message);
            }
        }

        /// <summary>
        /// 热处理空满交换
        /// </summary>
        /// <param name="agvTaskId"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        [UnitOfWork]

        public async Task<AgvTask> SetRKMAsExecutingAsync(int agvTaskId)
        {
            try
            {
                var entity = await _agvTaskRepository.FindByIdAsync(agvTaskId);
                if (entity == null)
                    throw new UserFriendlyException(message: "AGV任务不存在");
                entity.SetAsExecuting();

                if ( entity.TaskTyp == RKMTaskType)
                {
                    
                    //设置AGV执行任务
                    string[] userCallCodePath = new string[4];
                    userCallCodePath[0] = entity.StartPositionCode + "${05}";
                    userCallCodePath[1] = entity.EndPositionCode + "${05}";
                    userCallCodePath[2] = "7000040350101${05}";   //热处理翻斗 空箱位置
                    userCallCodePath[3] = "SSX0040650201${05}";   //缓存线上尾
                    var response = await _rcsApiManager.CreateCTUTaskAsync(entity.ReqCode, entity.TaskTyp, entity.CtnrTyp, userCallCodePath
                        , entity.Id.ToString(), entity.BoxCode);
                    if (response.Code != "0")
                    {
                        Log.Error($"Task:{entity.StockTaskId.ToString()} AGVTask:{agvTaskId.ToString()} SetAsExecuting is fail ErrorMsg:{response.Message}。");
                        //Log.Error("调用AGV创建任务失败:" + response.Message);
                        throw new UserFriendlyException(message: response.Message);
                    }
                    else
                    {
                        Log.Debug($"Task:{entity.StockTaskId.ToString()} AGVTask:{agvTaskId.ToString()} SetAsExecuting is success Data:{JsonConvert.SerializeObject(entity)}。");
                        //response.
                    }
                }
                else if (entity.TaskTyp == CTUTransferTaskType || entity.TaskTyp == GroundHotFlipperPrepareTaskType)
                {
                    //移库任务处理 / 地面-热翻斗备料
                    //设置AGV执行任务
                    string[] userCallCodePath = new string[2];
                    userCallCodePath[0] = entity.StartPositionCode + "${05}";
                    userCallCodePath[1] = entity.EndPositionCode + "${05}";
                    var response = await _rcsApiManager.CreateCTUTaskAsync(entity.ReqCode, entity.TaskTyp, entity.CtnrTyp, userCallCodePath
                        , entity.Id.ToString(), entity.BoxCode);
                    if (response.Code != "0")
                    {
                        Log.Error($"Task:{entity.StockTaskId.ToString()} AGVTask:{agvTaskId.ToString()} CTU任务下发RCS失败 ErrorMsg:{response.Message}。");
                        throw new UserFriendlyException(message: response.Message);
                    }
                    else
                    {
                        Log.Information($"Task:{entity.StockTaskId.ToString()} AGVTask:{agvTaskId.ToString()} CTU任务下发RCS成功 Data:{JsonConvert.SerializeObject(entity)}。");
                    }
                }
                return await _agvTaskRepository.UpdateAsync(entity, true);
            }
            catch (Exception e)
            {
                Log.Error($"AGVTask:{agvTaskId.ToString()} SetAsExecuting is fail ErrorMsg:{e.Message}。");
                throw new UserFriendlyException(message: e.Message);
            }
        }
        /// <summary>
        /// 任务设置为执行，
        /// </summary>
        /// <param name="agvTaskId"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        [UnitOfWork]
        public async Task<AgvTask> SetAsTaskStart(int agvTaskId)
        {
            try
            {
                var entity = await _agvTaskRepository.FindByIdAsync(agvTaskId);
                if (entity == null)
                    throw new UserFriendlyException(message: "AGV任务不存在");
                entity.SetAsTaskStart();
                return await _agvTaskRepository.UpdateAsync(entity);
            }
            catch (Exception e)
            {

                throw new UserFriendlyException(message: e.Message);
            }
        }
        [UnitOfWork]
        public async Task<AgvTask> SetAsCellOut(int agvTaskId)
        {
            try
            {
                var entity = await _agvTaskRepository.FindByIdAsync(agvTaskId);
                if (entity == null)
                    throw new UserFriendlyException(message: "AGV任务不存在");
                entity.SetAsCellOut();
                return await _agvTaskRepository.UpdateAsync(entity);
            }
            catch (Exception e)
            {

                throw new UserFriendlyException(message: e.Message);
            }
        }


        public async Task<AgvTask> FindByIdAsync(int agvTaskId)
        {
            return await _agvTaskRepository.FindByIdAsync(agvTaskId);
        }

        public async Task<AgvTask> FindByStockTaskIdAsync(int stockTaskId)
        {
            var agvTasks = await _agvTaskRepository.GetListAsync(f => f.StockTaskId == stockTaskId);
            return agvTasks.FirstOrDefault();
        }
        /// <summary>
        /// 是否存在重复任务
        /// </summary>
        /// <param name="boxCode"></param>
        /// <param name="taskTyp"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        public async Task<bool> IsExistBoxTask(string boxCode, string taskTyp)
        {
            if (boxCode != null)
            {
                var agvTask = await _agvTaskRepository.GetListAsync(f => f.BoxCode == boxCode
                 & f.TaskTyp == taskTyp
                & (f.AgvTaskStatus != AgvTaskStatus.Complete & f.AgvTaskStatus != AgvTaskStatus.Cancel));
                if (agvTask.Count > 0)
                { return true; }
                else
                { return false; }
            }
            else
            {
                throw new UserFriendlyException(message: "料箱编码为空");
            }
        }
        public async Task<bool> BindCtnrAndBinAsync(string stgBinCode, string ctnrTyp, string ctnrCode,
    string ctnrNum, string indBind)
        {
            try
            {
                var response = await _rcsApiManager.BindCtnrAndBinAsync(null, stgBinCode, ctnrTyp, ctnrCode, ctnrNum, indBind);
                if (response.Code == "1")
                {
                    Log.Error("调用AGV绑定解绑仓位失败:" + response.Message);
                    throw new UserFriendlyException(message: response.Message);
                }
                else
                {
                    return true;
                    //response.
                }

            }
            catch (Exception e)
            {

                throw new UserFriendlyException(message: e.Message);
            }
        }
    }
}
