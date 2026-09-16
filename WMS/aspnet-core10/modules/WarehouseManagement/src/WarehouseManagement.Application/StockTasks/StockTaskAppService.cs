using Lion.AbpPro.Extension.Customs.Dtos;
using Microsoft.AspNetCore.Authorization;
using Newtonsoft.Json;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using WarehouseManagement.AgvTasks;
using WarehouseManagement.AgvTasks.Dto;
using WarehouseManagement.Cells;
using WarehouseManagement.Goodss;
using WarehouseManagement.Plans;
using WarehouseManagement.StockTasks.Aggregates;
using WarehouseManagement.StockTasks.Dto;
using WarehouseManagement.StorageBoxs;
using WarehouseManagement.StorageBoxs.Aggregates;
using WarehouseManagement.StorageBoxs.Dto;
using WarehouseManagement.TaskHiss.Aggregates;

namespace WarehouseManagement.StockTasks
{
    //[Authorize(WarehouseManagementPermissions.StockTaskManagement.Default)]
    public class StockTaskAppService : WarehouseManagementAppService,
         IStockTaskAppService //implement the IStockTaskAppService
    {
        //private readonly IRepository<StockTask, Guid> _stockTaskRepository;
        /// <summary>
        ///  注意 为了快速直接注入仓库层 规范上是不允许的
        ///  这里注入仓储也只是为了查询分页
        ///  如果是其他的操作全部通过对应manger进行操作
        /// </summary>
        private readonly IStockTaskRepository _stockTaskRepository;
        private readonly StockTaskManager _stockTaskManagement;
        private readonly StorageBoxManager _storageBoxManagement;
        private readonly PlanManager _planManager;
        private readonly IStockTaskDetailRepository _stockTaskDetailRepository;
        private readonly IStorageBoxDetailRepository _storageBoxDetailRepository;
        private readonly IGoodsRepository _goodsRepository;
        private readonly AgvTaskAppService _agvTaskAppService;
        private readonly IStorageBoxRepository _storageBoxRepository;
        private readonly ICellRepository _cellRepository;
        private readonly CellManager _cellManager;
        private readonly YongYouApiManager _yongYouApiManager;
        private readonly IDefaultLocationRepository defaultLocationRepository;
        private readonly IAgvTaskRepository _agvTaskRepository;
        private readonly AgvTasks.AgvTaskManager _agvTaskManager;
        public StockTaskAppService(IStockTaskRepository stockTaskRepository, StockTaskManager stockTaskManagement, StorageBoxManager storageBoxManager, AgvTaskAppService agvTaskAppService,
            PlanManager planManager, CellManager cellManager,
        IStockTaskDetailRepository stockTaskDetailRepository, IStorageBoxDetailRepository storageBoxDetailRepository, IGoodsRepository goodsRepository,
            IStorageBoxRepository storageBoxRepository, ICellRepository cellRepository, YongYouApiManager yongYouApiManager, IDefaultLocationRepository defaultLocationRepository, IAgvTaskRepository agvTaskRepository, AgvTasks.AgvTaskManager agvTaskManager)
        {
            _stockTaskRepository = stockTaskRepository;
            _stockTaskManagement = stockTaskManagement;
            _storageBoxManagement = storageBoxManager;
            _planManager = planManager;
            _stockTaskDetailRepository = stockTaskDetailRepository;
            _storageBoxDetailRepository = storageBoxDetailRepository;
            _goodsRepository = goodsRepository;
            _storageBoxRepository = storageBoxRepository;
            _cellRepository = cellRepository;
            _agvTaskAppService = agvTaskAppService;
            _cellManager = cellManager;
            _yongYouApiManager = yongYouApiManager;
            this.defaultLocationRepository = defaultLocationRepository;
            _agvTaskRepository = agvTaskRepository;
            _agvTaskManager = agvTaskManager;
        }
        //[Authorize(WarehouseManagementPermissions.StockTaskManagement.Create)]
        public async Task<StockTaskDto> CreateStockInAsync(CreateStockTaskDto input)
        {
            Log.Information($"Box:{input.StockBarcode} CreateStockIn start ");
            Log.Debug($"Box:{input.StockBarcode} CreateStockIn input data:" + JsonConvert.SerializeObject(input));
            var storageBoxObj = await _storageBoxRepository.FindByIdAsync(input.StorageBoxId);
            //var stockTaskEntity = base.ObjectMapper.Map<CreateStockTaskDto, StockTask>(input);
            //var stockTask=  await _stockTaskRepository.InsertAsync(stockTaskEntity);
            Log.Debug($"Box:{input.StockBarcode} CreateStockIn boxdata:" + JsonConvert.SerializeObject(storageBoxObj));
            var stockTask = await _stockTaskManagement.CreateStockInAsync(input.ManageTypeCode, storageBoxObj, storageBoxObj.Details, input.StartCellCode, input.EndCellId);
            Log.Information($"Box:{input.StockBarcode} CreateStockIn end ");
            return base.ObjectMapper.Map<StockTask, StockTaskDto>(stockTask);
        }

        //[Authorize(WarehouseManagementPermissions.StockTaskManagement.Create)]
        public async Task<StockTaskDto> CreateCTUStockInAsync(CreateStockTaskDto input)
        {
            Log.Information($"Box:{input.StockBarcode} CreateCTUStockIn start ");
            Log.Debug($"Box:{input.StockBarcode} CreateCTUStockIn input data:" + JsonConvert.SerializeObject(input));
            StorageBox storageBoxObj;
            if (input.StorageBoxId != 0)
            {
                storageBoxObj = await _storageBoxRepository.FindByIdAsync(input.StorageBoxId);
            }
            else
            {
                storageBoxObj = await _storageBoxRepository.FindByBarcodeAsync(input.StockBarcode);
            }
            //var stockTaskEntity = base.ObjectMapper.Map<CreateStockTaskDto, StockTask>(input);
            //var stockTask=  await _stockTaskRepository.InsertAsync(stockTaskEntity);
            Log.Debug($"Box:{input.StockBarcode} CreateCTUStockIn boxdata:" + JsonConvert.SerializeObject(storageBoxObj));
            var stockTask = await _stockTaskManagement.CreateStockInAsync(input.ManageTypeCode, storageBoxObj, storageBoxObj.Details, input.StartCellCode, input.EndCellId);
            Log.Information($"Box:{input.StockBarcode} CreateCTUStockIn end ");
            return base.ObjectMapper.Map<StockTask, StockTaskDto>(stockTask);
        }
        //[Authorize(WarehouseManagementPermissions.StockTaskManagement.Create)]
        public async Task<StockTaskDto> CreateCacheLineEmptyBoxInAsync(CreateStockTaskDto input)
        {
            Log.Information($"Box:{input.StockBarcode} CreateCacheLineEmptyBoxIn start ");
            Log.Debug($"Box:{input.StockBarcode} CreateCacheLineEmptyBoxIn input data:" + JsonConvert.SerializeObject(input));
            StorageBox storageBoxObj;
            if (input.StorageBoxId != 0)
            {
                storageBoxObj = await _storageBoxRepository.FindByIdAsync(input.StorageBoxId);
            }
            else
            {
                storageBoxObj = await _storageBoxRepository.FindByBarcodeAsync(input.StockBarcode);
            }
            Log.Debug($"Box:{input.StockBarcode} CreateCacheLineEmptyBoxIn boxdata:" + JsonConvert.SerializeObject(storageBoxObj));
            // 使用新的 ManageTypeCode: CacheLineEmptyBoxIn
            input.ManageTypeCode = ManageType.CacheLineEmptyBoxIn.ToString();
            var stockTask = await _stockTaskManagement.CreateStockInAsync(input.ManageTypeCode, storageBoxObj, storageBoxObj.Details, input.StartCellCode, input.EndCellId);
            Log.Information($"Box:{input.StockBarcode} CreateCacheLineEmptyBoxIn end ");
            return base.ObjectMapper.Map<StockTask, StockTaskDto>(stockTask);
        }
        //[Authorize(WarehouseManagementPermissions.StockTaskManagement.Create)]
        public async Task<StockTaskDto> CreateHotFlipEmptyBoxToUpperBigConveyorAsync(CreateStockTaskDto input)
        {
            Log.Information($"Box:{input.StockBarcode} CreateHotFlipEmptyBoxToUpperBigConveyor start ");
            Log.Debug($"Box:{input.StockBarcode} CreateHotFlipEmptyBoxToUpperBigConveyor input data:" + JsonConvert.SerializeObject(input));
            StorageBox storageBoxObj;
            if (input.StorageBoxId != 0)
            {
                storageBoxObj = await _storageBoxRepository.FindByIdAsync(input.StorageBoxId);
            }
            else
            {
                storageBoxObj = await _storageBoxRepository.FindByBarcodeAsync(input.StockBarcode);
            }
            Log.Debug($"Box:{input.StockBarcode} CreateHotFlipEmptyBoxToUpperBigConveyor boxdata:" + JsonConvert.SerializeObject(storageBoxObj));
            if (storageBoxObj == null)
            {
                throw new UserFriendlyException(message: "容器不存在，请确认容器编号");
            }
            const string endCellCode = "92-1-2";
            var endCell = await _cellRepository.FindByCodeAsync(endCellCode);
            if (endCell == null)
            {
                throw new UserFriendlyException(message: $"目标库位{endCellCode}不存在");
            }
            input.ManageTypeCode = ManageType.HotOutEmptyToCache.ToString();
            input.EndCellId = endCell.Id;
            var stockTask = await _stockTaskManagement.CreateStockInAsync(input.ManageTypeCode, storageBoxObj, storageBoxObj.Details, input.StartCellCode, input.EndCellId);
            Log.Information($"Box:{input.StockBarcode} CreateHotFlipEmptyBoxToUpperBigConveyor end ");
            return base.ObjectMapper.Map<StockTask, StockTaskDto>(stockTask);
        }
        //[Authorize(WarehouseManagementPermissions.StockTaskManagement.Create)]
        public async Task<StockTaskDto> CreateBindBoxStockInAsync(CreateBindBoxStockTaskDto input)
        {
            var stockTask = await _planManager.CreateBindBoxStockInAsync2(input.ManageTypeCode, input.StockBarcode, input.GoodsList, input.StartCellCode, input.EndCellId, input.OutWarehouse, input.InWarehouse);
            return base.ObjectMapper.Map<StockTask, StockTaskDto>(stockTask);
        }

        public async Task<StockTaskDto> CreateSSXStockInAsync(CreateBindBoxStockTaskDto input)
        {
            var stockTask = await _planManager.CreateSSXStockInAsync(input.ManageTypeCode, input.StockBarcode, input.GoodsList, input.StartCellCode, input.EndCellId, input.OutWarehouse, input.InWarehouse);
            return base.ObjectMapper.Map<StockTask, StockTaskDto>(stockTask);
        }

        //[Authorize(WarehouseManagementPermissions.StockTaskManagement.Create)]
        public async Task<StockTaskDto> CreateStockOutAsync(CreateStockTaskDto input)
        {
            StorageBox storageBoxObj;
            if (input.StorageBoxId != 0)
            {
                storageBoxObj = await _storageBoxRepository.FindByIdAsync(input.StorageBoxId);
            }
            else
            {
                storageBoxObj = await _storageBoxRepository.FindByBarcodeAsync(input.StockBarcode);
            }
            if (storageBoxObj == null)
            {
                throw new UserFriendlyException("未查询到容器");
            }
            //var stockTaskEntity = base.ObjectMapper.Map<CreateStockTaskDto, StockTask>(input);
            //var stockTask=  await _stockTaskRepository.InsertAsync(stockTaskEntity);
            //设置默认的出库站台
            string endCellCode = input.EndCellCode;
            var endCell = await _cellRepository.FindByCodeAsync(endCellCode);
            var stockTask = await _stockTaskManagement.CreateStockOutAsync(input.ManageTypeCode, storageBoxObj, storageBoxObj.Details, input.StartCellId, endCell.Id);
            return base.ObjectMapper.Map<StockTask, StockTaskDto>(stockTask);
        }
        //[Authorize(WarehouseManagementPermissions.StockTaskManagement.Create)]
        public async Task<StockTaskDto> CreateCTUStockOutAsync(CreateStockTaskDto input)
        {
            //指定目标库位
            var endCell = await _cellRepository.FindByCodeAsync(input.EndCellCode);
            //if (endCell.CellInout != "inout")
            //    throw new UserFriendlyException("所选出库位");
            if (endCell == null)
            {
                throw new UserFriendlyException("库位不存在");
            }
            if (endCell != null && endCell.CellType == CellType.WallCell && endCell.RunStatus != CellRunStatus.Selected)
            {
                input.EndCellId = endCell.Id;
            }

            
            Log.Information($"Box:{input.StockBarcode} CreateCTUStockOut start ");
            Log.Debug($"Box:{input.StockBarcode} CreateCTUStockOut input data:" + JsonConvert.SerializeObject(input));


            StorageBox storageBoxObj;


            //如果任务终点是输送线二层
            if (endCell.CellCode.StartsWith("92"))
            {
                // 获取所有符合条件的料箱
                var storageBoxes = await _storageBoxRepository.GetListAsync(f => f.CellId > 0 && f.Details.Count == 0);

                // 过滤出符合条件的料箱
                var result = new List<StorageBox>();
                foreach (var storageBox in storageBoxes)
                {
                    var cell = await _cellManager.GetByIdAsync(storageBox.CellId);
                    if (cell != null && cell.CellType == CellType.CTUCell && cell.RunStatus == CellRunStatus.Enable)
                    {
                        result.Add(storageBox);
                    }
                }



                storageBoxObj = result.FirstOrDefault();
            }
            else
            {
                if (input.StorageBoxId != 0)
                {
                    storageBoxObj = await _storageBoxRepository.FindByIdAsync(input.StorageBoxId);
                }
                else
                {
                    storageBoxObj = await _storageBoxRepository.FindByBarcodeAsync(input.StockBarcode);
                }
            }

            
            if (storageBoxObj == null)
            {
                throw new UserFriendlyException("未查询到容器");
            }
            Log.Debug($"Box:{input.StockBarcode} CreateCTUStockOut boxdata:" + JsonConvert.SerializeObject(storageBoxObj));
            var stockTask = await _stockTaskManagement.CreateStockOutAsync(input.ManageTypeCode, storageBoxObj, storageBoxObj.Details, input.StartCellId, input.EndCellId);
            Log.Information($"Box:{input.StockBarcode} CreateCTUStockOut end ");
            return base.ObjectMapper.Map<StockTask, StockTaskDto>(stockTask);
        }
        /// <summary>
        /// 创建CTU移库任务
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<StockTaskDto> CreateCTUTransferAsync(CreateCTUTransferDto input)
        {
            Log.Information($"Box:{input.BoxCode} CreateCTUTransfer start ");
            Log.Debug($"Box:{input.BoxCode} CreateCTUTransfer input data:" + JsonConvert.SerializeObject(input));
            
            // 1. 查询容器信息
            var storageBoxObj = await _storageBoxRepository.FindByBarcodeAsync(input.BoxCode);
            if (storageBoxObj == null)
            {
                throw new UserFriendlyException($"未查询到容器: {input.BoxCode}");
            }
            
            // 2. 获取容器当前所在库位作为起始库位
            if (storageBoxObj.CellId == 0)
            {
                throw new UserFriendlyException($"容器 {input.BoxCode} 未绑定库位，无法移库");
            }
            var startCell = await _cellRepository.FindByIdAsync(storageBoxObj.CellId);
            if (startCell == null)
            {
                throw new UserFriendlyException($"容器 {input.BoxCode} 所在库位不存在");
            }
            
            // 3. 目标库位固定为92-3-1
            var endCell = await _cellRepository.FindByCodeAsync("92-3-1");
            if (endCell == null)
            {
                throw new UserFriendlyException("目标库位92-3-1不存在");
            }
            
            // 4. 检查目标库位状态
            if (endCell.RunStatus != CellRunStatus.Enable)
            {
                throw new UserFriendlyException("目标库位92-3-1不可用");
            }
            
            if (endCell.CellStatus == CellStatus.Have)
            {
                throw new UserFriendlyException("目标库位92-3-1已有货物");
            }
            
            Log.Debug($"Box:{input.BoxCode} CreateCTUTransfer boxdata:" + JsonConvert.SerializeObject(storageBoxObj));
            Log.Debug($"Box:{input.BoxCode} CreateCTUTransfer startCell:{startCell.CellCode} endCell:{endCell.CellCode}");
            
            // 5. 创建移库任务
            var stockTask = await _stockTaskManagement.CreateCTUTransferAsync(
                ManageType.CTUTransfer.ToString(), 
                storageBoxObj, 
                startCell, 
                endCell);
            
            Log.Information($"Box:{input.BoxCode} CreateCTUTransfer end, TaskId:{stockTask.Id}");
            return base.ObjectMapper.Map<StockTask, StockTaskDto>(stockTask);
        }
       
        private static readonly string[] GroundHotFlipperPrepareEndCellCodes =
        {
            "93-1-1", "93-2-1", "93-3-1", "93-4-1", "93-5-1", "93-6-1", "93-7-1"
        };

        /// <summary>
        /// 地面-热翻斗备料：从容器当前库位搬运至93排（93-1-1～93-7-1）首个可用空位，RCS模板 F0004
        /// </summary>
        public async Task<StockTaskDto> CreateGroundHotFlipperPrepareAsync(CreateCTUTransferDto input)
        {
            Log.Information($"Box:{input.BoxCode} CreateGroundHotFlipperPrepare start ");
            Log.Debug($"Box:{input.BoxCode} CreateGroundHotFlipperPrepare input data:" + JsonConvert.SerializeObject(input));

            var storageBoxObj = await _storageBoxRepository.FindByBarcodeAsync(input.BoxCode);
            if (storageBoxObj == null)
            {
                throw new UserFriendlyException($"未查询到容器: {input.BoxCode}");
            }

            if (storageBoxObj.CellId == 0)
            {
                throw new UserFriendlyException($"容器 {input.BoxCode} 未绑定库位，无法下达备料任务");
            }
            var startCell = await _cellRepository.FindByIdAsync(storageBoxObj.CellId);
            if (startCell == null)
            {
                throw new UserFriendlyException($"容器 {input.BoxCode} 所在库位不存在");
            }

            Cell endCell = null;
            foreach (var code in GroundHotFlipperPrepareEndCellCodes)
            {
                var cell = await _cellRepository.FindByCodeAsync(code);
                if (cell == null)
                {
                    continue;
                }
                if (cell.RunStatus != CellRunStatus.Enable)
                {
                    continue;
                }
                if (cell.CellStatus == CellStatus.Have)
                {
                    continue;
                }
                endCell = cell;
                break;
            }

            if (endCell == null)
            {
                throw new UserFriendlyException("备料目标库位 93-1-1～93-7-1 均无可用空位或库位不存在");
            }

            Log.Debug($"Box:{input.BoxCode} CreateGroundHotFlipperPrepare boxdata:" + JsonConvert.SerializeObject(storageBoxObj));
            Log.Debug($"Box:{input.BoxCode} CreateGroundHotFlipperPrepare startCell:{startCell.CellCode} endCell:{endCell.CellCode}");

            var stockTask = await _stockTaskManagement.CreateGroundHotFlipperPrepareTransferAsync(
                ManageType.GrdHotFlipPrepare.ToString(),
                storageBoxObj,
                startCell,
                endCell);

            Log.Information($"Box:{input.BoxCode} CreateGroundHotFlipperPrepare end, TaskId:{stockTask.Id}");
            return base.ObjectMapper.Map<StockTask, StockTaskDto>(stockTask);
        }

        /// <summary>
        /// 创建缓存备料快空满交换
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<StockTaskDto> CreateHCKMTransferAsync(CreateCTUTransferDto input)
        {
            Log.Information($"Box:{input.BoxCode} CreateHCKMTransfer start ");
            Log.Debug($"Box:{input.BoxCode} CreateHCKMTransfer input data:" + JsonConvert.SerializeObject(input));
            
            // 1. 查询容器信息
            var storageBoxObj = await _storageBoxRepository.FindByBarcodeAsync(input.BoxCode);
            if (storageBoxObj == null)
            {
                throw new UserFriendlyException($"未查询到容器: {input.BoxCode}");
            }
            

            //增加一个对缓存线头层上层[92-3-2]状态的判断
            var cell_9232 = await _cellRepository.FindByCodeAsync("92-3-2");
            if (cell_9232.CellStatus != CellStatus.Have || cell_9232.RunStatus != CellRunStatus.Enable) {
                throw new UserFriendlyException($"目标库位92-3-2未存在容器或者该库位暂不可用");
            }
            
            // 获取92-3-2位置的空箱编号，用于保存到ManageRemark字段
            string emptyBoxCodeFrom9232 = null;
            var emptyBoxOn9232 = await _storageBoxManagement.GetByCellIdAsync(cell_9232.Id);
            if (emptyBoxOn9232 != null)
            {
                emptyBoxCodeFrom9232 = emptyBoxOn9232.StorageBoxBarcode;
                Log.Information($"CreateHCKMTransfer: 找到92-3-2位置的空箱: {emptyBoxCodeFrom9232}");
            }
            else
            {
                Log.Warning($"CreateHCKMTransfer: 92-3-2库位状态显示有货但查询不到容器");
            }

            // 2. 获取容器当前所在库位作为起始库位
            if (storageBoxObj.CellId == 0)
            {
                throw new UserFriendlyException($"容器 {input.BoxCode} 未绑定库位，无法移库");
            }
            var startCell = await _cellRepository.FindByIdAsync(storageBoxObj.CellId);
            if (startCell == null)
            {
                throw new UserFriendlyException($"容器 {input.BoxCode} 所在库位不存在");
            }
            
            // 3. 目标库位固定为92-3-1
            var endCell = await _cellRepository.FindByCodeAsync("92-3-1");
            if (endCell == null)
            {
                throw new UserFriendlyException("目标库位92-3-1不存在");
            }
            
            // 4. 检查目标库位状态
            if (endCell.RunStatus != CellRunStatus.Enable)
            {
                throw new UserFriendlyException("目标库位92-3-1不可用");
            }
            
            if (endCell.CellStatus == CellStatus.Have)
            {
                throw new UserFriendlyException("目标库位92-3-1已有货物");
            }
            
            // 5. 查找空起点库位（固定为92-3-2）
            var emptyStartCell = await _cellRepository.FindByCodeAsync("92-3-2");
            if (emptyStartCell == null)
            {
                throw new UserFriendlyException("空起点库位92-3-2不存在");
            }
            
            // 6. 检查空起点库位状态
            if (emptyStartCell.RunStatus != CellRunStatus.Enable)
            {
                throw new UserFriendlyException("空起点库位92-3-2不可用");
            }
            
           
            
            // 7. 查找空终点库位（检索库位中空的位置，参考CTU入库的查找逻辑）
            // 获取起始库位的仓库ID
            int warehouseId = startCell.WarehouseId ?? 0;
            var emptyEndCell = await _cellManager.AllocationCellForCTUInAsync(warehouseId);
            if (emptyEndCell == null)
            {
                throw new UserFriendlyException("未找到可用的空终点库位");
            }
            
            Log.Debug($"Box:{input.BoxCode} CreateHCKMTransfer boxdata:" + JsonConvert.SerializeObject(storageBoxObj));
            Log.Debug($"Box:{input.BoxCode} CreateHCKMTransfer startCell:{startCell.CellCode} endCell:{endCell.CellCode} emptyStartCell:{emptyStartCell.CellCode} emptyEndCell:{emptyEndCell.CellCode}");
            
            // 8. 锁定空起点和空终点库位
            await _cellManager.SetSelectedAsync(emptyStartCell.CellCode);
            await _cellManager.SetSelectedAsync(emptyEndCell.CellCode);
            
            // 9. 创建移库任务
            // 优先使用92-3-2位置的空箱编号，如果没有则使用传入的空箱编号
            string emptyBoxCodeToSave = !string.IsNullOrWhiteSpace(emptyBoxCodeFrom9232) 
                ? emptyBoxCodeFrom9232 
                : input.EmptyBoxCode;
            
            var stockTask = await _stockTaskManagement.CreateHCKMTransferAsync(
                ManageType.HCKMTransfer.ToString(), 
                storageBoxObj, 
                startCell, 
                endCell,
                emptyStartCell,
                emptyEndCell,
                emptyBoxCodeToSave); // 传递空箱编号（优先使用92-3-2位置的空箱）
            
            if (!string.IsNullOrWhiteSpace(emptyBoxCodeToSave))
            {
                Log.Information($"CreateHCKMTransfer: 空箱编号已保存到ManageRemark字段: {emptyBoxCodeToSave}");
            }
            
            Log.Information($"Box:{input.BoxCode} CreateHCKMTransfer end, TaskId:{stockTask.Id}");
            return base.ObjectMapper.Map<StockTask, StockTaskDto>(stockTask);
        }
        //[Authorize(WarehouseManagementPermissions.StockTaskManagement.Create)]
        public async Task CreatePickStockOutAsync(List<PickAssignDto> inputs)
        {
            inputs = inputs.OrderBy(o => o.StorageBoxId).ToList();
            StorageBox storageBoxObj = null;
            List<PickAssignDto> storageBoxDetails = new List<PickAssignDto>();

            //设置默认的出库站台
            string endCellCode = "91-4-1";
            var endCell = await _cellRepository.FindByCodeAsync(endCellCode);
            var cellList = await _cellRepository
                .GetListAsync(f => f.CellStatus == CellStatus.Nohave & f.RunStatus == CellRunStatus.Enable
               & f.CellType == CellType.WallCell & f.CellInout == "Out");

            //var endCell = await _cellManager.AllocationCellCTUOutAsync();
            var inputsGroup = inputs.GroupBy(g => g.StorageBoxId);
            if (inputsGroup.Count() > cellList.Count)
                throw new UserFriendlyException(message: "剩余出库位置：" + cellList.Count + "少于所选托盘数量");
            foreach (var input in inputsGroup)
            {
                storageBoxObj = await _storageBoxManagement.GetByIdAsync(input.Key);
                storageBoxDetails.Clear();
                foreach (var item in input.ToList())
                {
                    storageBoxDetails.Add(item);
                }
                await _stockTaskManagement.CreatePickOutAsync(ManageType.CTUNpFullStockOut.ToString(), storageBoxObj, storageBoxDetails, 0, 0);
            }

            return;
            //return base.ObjectMapper.Map<StockTask, StockTaskDto>(stockTask);
        }



        public async Task CreateGoodsOutAsync(GoodsOutDto inputs)
        {

            List<PickAssignDto> storageBoxDetails = new List<PickAssignDto>();
            StorageBox storageBoxObj = await _storageBoxManagement.GetByIdAsync(inputs.StorageBoxId);
            var endCell = await _cellRepository.FindByCodeAsync(inputs.EndCode);
            if (endCell == null)
                throw new UserFriendlyException(message: "出库位置不存在");

            if (endCell.CellStatus == CellStatus.Nohave & endCell.RunStatus == CellRunStatus.Enable)
            {
                //创建出库任务
                await _stockTaskManagement.CreatGoodsOutAsync(ManageType.CTUStockOut.ToString(), storageBoxObj, inputs, 0, endCell.Id);
            }
            else
            {
                throw new UserFriendlyException(message: "当前出库位置已有容器或任务");
            }


            //return base.ObjectMapper.Map<StockTask, StockTaskDto>(stockTask);
        }

        public async Task RclfdCreateGoodsOutAsync(GoodsOutDto inputs)
        {

            List<PickAssignDto> storageBoxDetails = new List<PickAssignDto>();
            StorageBox storageBoxObj = await _storageBoxManagement.GetByIdAsync(inputs.StorageBoxId);
            var endCell = await _cellRepository.FindByCodeAsync(inputs.EndCode);
            if (endCell == null)
                throw new UserFriendlyException(message: "出库位置不存在");

            if (endCell.CellStatus == CellStatus.Nohave & endCell.RunStatus == CellRunStatus.Enable)
            {
                //创建出库任务
                await _stockTaskManagement.CreatGoodsOutAsync(ManageType.CTUNpFullStockOut.ToString(), storageBoxObj, inputs, 0, endCell.Id);
            }
            else
            {
                throw new UserFriendlyException(message: "当前出库位置已有容器或任务");
            }


            //return base.ObjectMapper.Map<StockTask, StockTaskDto>(stockTask);
        }

        /// <summary>
        /// 地面缓存区出库：逻辑同 rclfdcreateGoodsOut，库存任务类型为 GrdCacheAreaStockOut，RCS 下发 F021
        /// </summary>
        public async Task CreateGroundCacheAreaGoodsOutAsync(GoodsOutDto inputs)
        {
            StorageBox storageBoxObj = await _storageBoxManagement.GetByIdAsync(inputs.StorageBoxId);
            var endCell = await _cellRepository.FindByCodeAsync(inputs.EndCode);
            if (endCell == null)
                throw new UserFriendlyException(message: "出库位置不存在");

            if (endCell.CellStatus == CellStatus.Nohave & endCell.RunStatus == CellRunStatus.Enable)
            {
                await _stockTaskManagement.CreatGoodsOutAsync(ManageType.GrdCacheAreaStockOut.ToString(), storageBoxObj, inputs, 0, endCell.Id);
            }
            else
            {
                throw new UserFriendlyException(message: "当前出库位置已有容器或任务");
            }
        }

        public async Task CreateRKMGoodsOutAsync(GoodsOutDto inputs)
        {
            // 首先处理空箱绑定到91-8-1库位
            if (!string.IsNullOrWhiteSpace(inputs.EmptyBoxCode))
            {
                // 查找空箱
                var emptyBox = await _storageBoxRepository.FindByBarcodeAsync(inputs.EmptyBoxCode);
                if (emptyBox == null)
                {
                    throw new UserFriendlyException(message: $"空箱编号 {inputs.EmptyBoxCode} 不存在");
                }

                // 查找库位91-8-1
                var targetCell = await _cellRepository.FindByCodeAsync("91-8-1");
                if (targetCell == null)
                {
                    throw new UserFriendlyException(message: "库位91-8-1不存在");
                }

                // 检查库位状态
                if (targetCell.RunStatus != CellRunStatus.Enable)
                {
                    throw new UserFriendlyException(message: "库位91-8-1当前不可用");
                }

                // 获取容器类型
                string ctnrTyp = string.IsNullOrEmpty(emptyBox.CtnrTyp) ? "1" : emptyBox.CtnrTyp;

                // 如果库位已有容器，检查是否是传入的空箱
                if (targetCell.CellStatus == CellStatus.Have || targetCell.CellStatus == CellStatus.Full)
                {
                    // 获取91-8-1库位上的容器
                    var existingContainer = await _storageBoxManagement.GetByCellIdAsync(targetCell.Id);
                    if (existingContainer != null)
                    {
                        // 检查是否是传入的空箱
                        if (existingContainer.StorageBoxBarcode == inputs.EmptyBoxCode)
                        {
                            // 空箱已经在91-8-1上了，但需要先解绑RCS中的旧绑定，再重新绑定
                            Log.Information($"空箱 {inputs.EmptyBoxCode} 已在库位91-8-1上，先解绑RCS再重新绑定");
                            
                            // 先解绑RCS中的91-8-1库位（容器类型1）
                            try
                            {
                                await _agvTaskManager.BindCtnrAndBinAsync(targetCell.CellName, "1", null, "1", "0");
                                Log.Information($"RCS解绑成功：库位91-8-1（容器类型1）");
                            }
                            catch (Exception ex)
                            {
                                Log.Warning($"RCS解绑失败（可能RCS中无绑定）: {ex.Message}，继续执行绑定");
                                // 继续执行，不中断流程
                            }
                            
                            // 重新绑定到RCS
                            try
                            {
                                await _agvTaskManager.BindCtnrAndBinAsync(targetCell.CellName, ctnrTyp, null, "1", "1");
                                Log.Information($"RCS重新绑定成功：空箱 {inputs.EmptyBoxCode} 绑定到库位91-8-1");
                            }
                            catch (Exception ex)
                            {
                                Log.Error($"RCS绑定失败: {ex.Message}", ex);
                                throw new UserFriendlyException(message: $"RCS绑定失败: {ex.Message}");
                            }
                            
                            // WMS中的绑定关系已经存在，不需要更新
                            Log.Information($"空箱 {inputs.EmptyBoxCode} 已在库位91-8-1上，RCS已重新绑定");
                        }
                        else
                        {
                            // 是其他容器，不能绑定
                            throw new UserFriendlyException(message: $"库位91-8-1已有其他容器: {existingContainer.StorageBoxBarcode}，无法绑定空箱 {inputs.EmptyBoxCode}");
                        }
                    }
                    else
                    {
                        // 库位状态显示有货，但查询不到容器，可能是数据不一致
                        // 先解绑RCS，再绑定
                        Log.Warning($"库位91-8-1状态显示有货但查询不到容器，先解绑RCS再绑定");
                        
                        // 先解绑RCS中的91-8-1库位（容器类型1）
                        try
                        {
                            await _agvTaskManager.BindCtnrAndBinAsync(targetCell.CellName, "1", null, "1", "0");
                            Log.Information($"RCS解绑成功：库位91-8-1（容器类型1）");
                        }
                        catch (Exception ex)
                        {
                            Log.Warning($"RCS解绑失败（可能RCS中无绑定）: {ex.Message}，继续执行绑定");
                            // 继续执行，不中断流程
                        }
                        
                        // 绑定到RCS
                        try
                        {
                            await _agvTaskManager.BindCtnrAndBinAsync(targetCell.CellName, ctnrTyp, null, "1", "1");
                            Log.Information($"RCS绑定成功：空箱 {inputs.EmptyBoxCode} 绑定到库位91-8-1");
                        }
                        catch (Exception ex)
                        {
                            Log.Error($"RCS绑定失败: {ex.Message}", ex);
                            throw new UserFriendlyException(message: $"RCS绑定失败: {ex.Message}");
                        }

                        // 绑定空箱到库位91-8-1（更新WMS内部绑定）
                        await _storageBoxManagement.UpdateStockCellAsync(inputs.EmptyBoxCode, targetCell.Id);
                        
                        // 更新库位状态为有货
                        targetCell.SetCellStatus(CellStatus.Have.ToString());
                        await _cellRepository.UpdateAsync(targetCell);
                        
                        Log.Information($"空箱 {inputs.EmptyBoxCode} 已绑定到库位91-8-1");
                    }
                }
                else
                {
                    // 库位无货，先解绑RCS确保干净，再执行绑定操作
                    // 先解绑RCS中的91-8-1库位（容器类型1），确保RCS中该库位是干净的
                    try
                    {
                        await _agvTaskManager.BindCtnrAndBinAsync(targetCell.CellName, "1", null, "1", "0");
                        Log.Information($"RCS解绑成功：库位91-8-1（容器类型1）");
                    }
                    catch (Exception ex)
                    {
                        Log.Warning($"RCS解绑失败（可能RCS中无绑定）: {ex.Message}，继续执行绑定");
                        // 继续执行，不中断流程
                    }

                    // 调用AGV绑定接口
                    try
                    {
                        //不要编号
                        await _agvTaskManager.BindCtnrAndBinAsync(targetCell.CellName, ctnrTyp, null, "1", "1");
                        Log.Information($"AGV绑定成功：空箱 {inputs.EmptyBoxCode} 绑定到库位91-8-1");
                    }
                    catch (Exception ex)
                    {
                        Log.Error($"AGV绑定失败: {ex.Message}", ex);
                        throw new UserFriendlyException(message: $"AGV绑定失败: {ex.Message}");
                    }

                    // 绑定空箱到库位91-8-1（更新WMS内部绑定）
                    await _storageBoxManagement.UpdateStockCellAsync(inputs.EmptyBoxCode, targetCell.Id);
                    
                    // 更新库位状态为有货
                    targetCell.SetCellStatus(CellStatus.Have.ToString());
                    await _cellRepository.UpdateAsync(targetCell);
                    
                    Log.Information($"空箱 {inputs.EmptyBoxCode} 已绑定到库位91-8-1");
                }
            }

            List<PickAssignDto> storageBoxDetails = new List<PickAssignDto>();
            StorageBox storageBoxObj = await _storageBoxManagement.GetByIdAsync(inputs.StorageBoxId);
            var endCell = await _cellRepository.FindByCodeAsync(inputs.EndCode);
            if (endCell == null)
                throw new UserFriendlyException(message: "出库位置不存在");

            // 检查缓存线上层空箱位置（92-4-2和92-3-2）是否都有容器
            var cell9242 = await _cellRepository.FindByCodeAsync("92-4-2");
            var cell9232 = await _cellRepository.FindByCodeAsync("92-3-2");
            
            bool cell9242HasContainer = false;
            bool cell9232HasContainer = false;
            
            if (cell9242 != null)
            {
                cell9242HasContainer = cell9242.CellStatus == CellStatus.Have || cell9242.CellStatus == CellStatus.Full;
            }
            
            if (cell9232 != null)
            {
                cell9232HasContainer = cell9232.CellStatus == CellStatus.Have || cell9232.CellStatus == CellStatus.Full;
            }
            
            // 如果92-4-2和92-3-2都有容器，则不能下发任务
            if (cell9242HasContainer && cell9232HasContainer)
            {
                Log.Warning($"CreateRKMGoodsOut: 缓存线上层空箱位置都有容器 - 92-4-2状态:{cell9242?.CellStatus}, 92-3-2状态:{cell9232?.CellStatus}");
                throw new UserFriendlyException(message: "缓存线上层空箱位置 目前有容器 请下发单先缓存叫料任务");
            }

            if (endCell.CellStatus == CellStatus.Nohave & endCell.RunStatus == CellRunStatus.Enable)
            {
                // 选定91-8-1和92-4-2库位
                var cell9181 = await _cellRepository.FindByCodeAsync("91-8-1");
                if (cell9181 != null)
                {
                    await _cellManager.SetSelectedAsync(cell9181.CellCode);
                    Log.Information($"CreateRKMGoodsOut: 已选定库位91-8-1");
                }
                else
                {
                    Log.Warning($"CreateRKMGoodsOut: 库位91-8-1不存在");
                }
                
                // 复用之前已获取的cell9242变量
                if (cell9242 != null)
                {
                    await _cellManager.SetSelectedAsync(cell9242.CellCode);
                    Log.Information($"CreateRKMGoodsOut: 已选定库位92-4-2");
                }
                else
                {
                    Log.Warning($"CreateRKMGoodsOut: 库位92-4-2不存在");
                }
                
                //创建出库任务-使用RKM001模板
                await _stockTaskManagement.CreatGoodsOutAsync(ManageType.CTUNpFullStockOutRKM.ToString(), storageBoxObj, inputs, 0, endCell.Id);
            }
            else
            {
                throw new UserFriendlyException(message: "当前出库位置已有容器或任务");
            }


            //return base.ObjectMapper.Map<StockTask, StockTaskDto>(stockTask);
        }

        public async Task CreateGoodsOutToTransAsync(GoodsOutDto inputs)
        {

            List<PickAssignDto> storageBoxDetails = new List<PickAssignDto>();
            StorageBox storageBoxObj = await _storageBoxManagement.GetByIdAsync(inputs.StorageBoxId);
            var endCell = await _cellRepository.FindByCodeAsync(inputs.EndCode);
            if (endCell == null)
                throw new UserFriendlyException(message: "出库位置不存在");

            if (endCell.CellStatus == CellStatus.Nohave & endCell.RunStatus == CellRunStatus.Enable)
            {
                //创建出库任务
                await _stockTaskManagement.CreatGoodsOutAsync(ManageType.CTUNpFullStockOutDZ.ToString(), storageBoxObj, inputs, 0, endCell.Id);
            }
            else
            {
                throw new UserFriendlyException(message: "当前出库位置已有容器或任务");
            }


            //return base.ObjectMapper.Map<StockTask, StockTaskDto>(stockTask);
        }
        public async Task CreateGoodsOutAsync2(GoodsOutDto inputs)
        {

            List<PickAssignDto> storageBoxDetails = new List<PickAssignDto>();
            StorageBox storageBoxObj = await _storageBoxManagement.GetByBoxCodeAsync(inputs.BoxCode);
            var endCell = await _cellRepository.FindByCodeAsync(inputs.EndCode);
            if (endCell == null)
                throw new UserFriendlyException(message: "出库位置不存在");

            if (endCell.CellStatus == CellStatus.Nohave & endCell.RunStatus == CellRunStatus.Enable)
            {
                //创建出库任务
                await _stockTaskManagement.CreatGoodsOutAsync2(ManageType.CTUNpFullStockOut.ToString(), storageBoxObj, inputs, 0, endCell.Id, inputs.ProcessStatusCode, inputs.MaterialStatusCode);
            }
            else
            {
                throw new UserFriendlyException(message: "当前出库位置已有容器或任务");
            }


            //return base.ObjectMapper.Map<StockTask, StockTaskDto>(stockTask);
        }
        public async Task CreateCTUOutlgp(GoodsOutDto inputs)
        {
            Cell startCell = null;
            StorageBox storageBox = await _storageBoxManagement.GetByIdAsync(inputs.StorageBoxId);

            var endCell = await _cellRepository.FindByCodeAsync(inputs.EndCode);
            if (endCell == null)
                throw new UserFriendlyException(message: "出库位置不存在:" + inputs.EndCode);

            if (endCell.CellStatus == CellStatus.Nohave & endCell.RunStatus == CellRunStatus.Enable)
            {
                var boxDetail = await _storageBoxDetailRepository.GetListAsync(x => x.GoodsProperty1 == inputs.GoodsProperty1 & x.GoodsProperty2 == inputs.GoodsProperty2 & x.GoodsId == inputs.GoodsId);
                if (boxDetail.Count == 0)
                {
                    throw new UserFriendlyException(message: "没有可出库物料容器");
                }
                boxDetail = boxDetail.OrderBy(f => f.GoodsProperty1).ToList();
                foreach (var dto in boxDetail)
                {
                    //查询料箱的库位状态
                    storageBox = await _storageBoxManagement.GetByIdAsync(dto.StorageBoxId);
                    if (storageBox.CellId != 0)
                    {
                        startCell = await _cellRepository.FindAsync(storageBox.CellId);
                        if (startCell.RunStatus == CellRunStatus.Enable)
                        {
                            //创建出库任务
                            Log.Debug("创建出库任务料箱" + storageBox.StorageBoxBarcode + "开始库位" + startCell.CellCode + "结束库位" + endCell.CellCode);
                            await _stockTaskManagement.CreatGoodslpgOutAsync(ManageType.CTUNpFullStockOut.ToString(), storageBox, inputs, endCell.Id, startCell.CellCode, endCell.CellCode);
                        }
                    }
                }
                throw new UserFriendlyException(message: "物料容器已分配完");

            }
            else
            {
                if (endCell.CellStatus != CellStatus.Nohave)
                    throw new UserFriendlyException(message: "当前出库位置" + endCell.CellCode + "已有容器");
                if (endCell.RunStatus != CellRunStatus.Enable)
                    throw new UserFriendlyException(message: "当前出库位置" + endCell.CellCode + "已有任务");
            }


            //return base.ObjectMapper.Map<StockTask, StockTaskDto>(stockTask);
        }

        //[Authorize(WarehouseManagementPermissions.StockTaskManagement.Create)]
        public async Task<StockTaskDto> CreateByCodeAsync(CreateStockTaskDto input)
        {
            var storageBoxObj = await _storageBoxRepository.FindByBarcodeAsync(input.StockBarcode);
            //var stockTaskEntity = base.ObjectMapper.Map<CreateStockTaskDto, StockTask>(input);
            //var stockTask=  await _stockTaskRepository.InsertAsync(stockTaskEntity);
            var stockTask = await _stockTaskManagement.CreateStockInAsync(input.ManageTypeCode, storageBoxObj, storageBoxObj.Details, input.StartCellCode, input.EndCellId);
            return base.ObjectMapper.Map<StockTask, StockTaskDto>(stockTask);
        }


        public async Task<PagedResultDto<StockTaskDto>> GetPagingListAsync(PagingStockTaskListInput input)
        {

            //var result = new PagedResultDto<StockTaskDto>();
            //var totalCount = await _stockTaskRepository.GetPagingCountAsync(input.Filter);
            //result.TotalCount = totalCount;
            //if (totalCount <= 0) return result;

            //var entities = await _stockTaskRepository.GetPagingListAsync(input.Filter, input.PageSize,
            //    input.SkipCount, false);
            //result.Items = ObjectMapper.Map<List<StockTask>, List<StockTaskDto>>(entities);

            //return result;

            //Get the IQueryable<Book> from the repository
            var queryable = await _stockTaskRepository.GetQueryableAsync();

            //Prepare a query to join books and authors
            var query = from stockTask in queryable
                        join scelltemp in await _cellRepository.GetQueryableAsync() on stockTask.StartCellId equals scelltemp.Id into sc
                        from scell in sc.DefaultIfEmpty()
                        join ecelltemp in await _cellRepository.GetQueryableAsync() on stockTask.EndCellId equals ecelltemp.Id into ec
                        from ecell in ec.DefaultIfEmpty()
                        where stockTask.CreationTime >= input.StartCreationTime & stockTask.CreationTime <= input.EndCreationTime
                        & stockTask.StockBarcode.Contains(input.Filter.IsNullOrEmpty() ? "" : input.Filter.Trim())
                        //& stockTask.ManageStatus.ToString().Contains(input.ManageStatus=="All"?"":input.ManageStatus)
                        & (input.ManageStatus == "All" ? 1 == 1 : stockTask.ManageStatus == Enum.Parse<ManageStatus>(input.ManageStatus))
                        select new { stockTask, scell, ecell };

            //Paging
            query = query
                //.OrderBy(NormalizeSorting(input.Sorting))
                .OrderByDescending(f => f.stockTask.Id)
                .Skip(input.SkipCount)
                .Take(1000);
            //.Take(input.MaxResultCount);

            //Execute the query and get a list
            var queryResult = await AsyncExecuter.ToListAsync(query);

            //Convert the query result to a list of BookDto objects
            var stockTaskDtos = queryResult.Select(x =>
            {
                var stockTaskDtos = ObjectMapper.Map<StockTask, StockTaskDto>(x.stockTask);
                stockTaskDtos.StartCellCode = x.scell?.CellCode;
                stockTaskDtos.EndCellCode = x.ecell?.CellCode;
                return stockTaskDtos;
            }).ToList();

            //Get the total count with another query
            //var totalCount = await _stockTaskDetailRepository.GetCountAsync();
            var totalCount = queryResult.Count() + input.SkipCount;

            return new PagedResultDto<StockTaskDto>(
                totalCount,
                stockTaskDtos
            );
        }

        public async Task<PagedResultDto<StockTaskDetailDto>> GetPagingDetailListAsync(
    PagingStockTaskDetailInput input)
        {
            //Get the IQueryable<Book> from the repository
            var queryable = await _stockTaskDetailRepository.GetQueryableAsync();

            //Prepare a query to join books and authors
            var query = from stockTaskDetail in queryable
                        join goods in await _goodsRepository.GetQueryableAsync() on stockTaskDetail.GoodsId equals goods.Id
                        join stockTask in await _stockTaskRepository.GetQueryableAsync() on stockTaskDetail.StockTaskId equals stockTask.Id
                        where stockTaskDetail.StockTaskId == input.StockTaskId
                        select new { stockTaskDetail, goods, stockTask };

            //Paging
            query = query
                //.OrderBy(NormalizeSorting(input.Sorting))
                .OrderBy(f => f.stockTaskDetail.Id)
                .Skip(input.SkipCount)
                .Take(1000);
            //.Take(input.MaxResultCount);

            //Execute the query and get a list
            var queryResult = await AsyncExecuter.ToListAsync(query);

            //Convert the query result to a list of BookDto objects
            var stockTaskDetailDtos = queryResult.Select(x =>
            {
                var stockTaskDetailDtos = ObjectMapper.Map<StockTaskDetail, StockTaskDetailDto>(x.stockTaskDetail);
                stockTaskDetailDtos.StockBarcode = x.stockTask.StockBarcode;
                stockTaskDetailDtos.GoodsCode = x.goods.GoodsCode;
                stockTaskDetailDtos.GoodsName = x.goods.GoodsName;
                stockTaskDetailDtos.GoodsSpec = x.goods.GoodsSpec;
                stockTaskDetailDtos.GoodsBand = x.goods.GoodsConstProperty1;
                stockTaskDetailDtos.GoodsUnits = x.goods.GoodsUnits;
                stockTaskDetailDtos.Quantity = x.stockTaskDetail.ManageListQuantity;
                stockTaskDetailDtos.GoodsProperty1 = x.stockTaskDetail.GoodsProperty1;
                stockTaskDetailDtos.GoodsProperty2 = x.stockTaskDetail.GoodsProperty2;

                return stockTaskDetailDtos;
            }).Take(input.PageSize).ToList();

            //Get the total count with another query
            //var totalCount = await _stockTaskDetailRepository.GetCountAsync();
            var totalCount = queryResult.Count() + input.SkipCount;

            return new PagedResultDto<StockTaskDetailDto>(
                totalCount,
                stockTaskDetailDtos
            );
        }


        /// <summary>
        /// 更新用户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        //[Authorize(WarehouseManagementPermissions.StockTaskManagement.Update)]
        public virtual async Task<StockTaskDto> UpdateAsync(UpdateStockTaskDto input)
        {
            var stockTask = await _stockTaskManagement.UpdateAsync(input.Id, input.ManageTypeCode, input.StockBarcode, input.StartCellId, input.EndCellId);
            return base.ObjectMapper.Map<StockTask, StockTaskDto>(stockTask);
        }
        //[Authorize(WarehouseManagementPermissions.StockTaskManagement.Update)]
        public async Task UpdateDetailAsync(UpdateStockTaskDetailDto input)
        {
            await _stockTaskManagement.UpdateDetailAsync(input.Id, input.StockTaskId, input.StorageBoxDetailId, input.PlanListId, input.GoodsBatchNo, input.ManageListQuantity, input.TaskDetailRemark);
        }
        /// <summary>
        /// 删除用户
        /// </summary>
        //[Authorize(WarehouseManagementPermissions.StockTaskManagement.Delete)]
        public virtual async Task DeleteAsync(IdIntInput input)
        {
            await _stockTaskManagement.DeleteAsync(input.Id);
            //await _stockTaskRepository.DeleteAsync(input.Id);
        }
        //[Authorize(WarehouseManagementPermissions.StockTaskManagement.Delete)]
        public async Task DeleteDetailAsync(DeleteStockTaskDetailInput input)
        {
            await _stockTaskManagement.DeleteDetailAsync(input.StockTaskId, input.Id);
        }
        //[Authorize(WarehouseManagementPermissions.StockTaskManagement.Create)]
        public async Task CreateDetailAsync(CreateStockTaskDetailInput input)
        {
            await _stockTaskManagement.CreateDetailAsync(input.StockTaskId, input.StorageBoxDetailId, input.PlanListId, 0, input.GoodsBatchNo, input.ManageListQuantity, input.TaskDetailRemark, input.GoodsProperty1, input.GoodsProperty2);
        }
        ////[Authorize(WarehouseManagementPermissions.StockTaskManagement.Create)]
        //public async Task CreateDetailByBarcodeAsync(CreateStockTaskDetailByBarcodeInput input)
        //{
        //    await _stockTaskManagement.CreateDetailByBarcodeAsync(input.StorageBoxBarCode, input.StockTaskId, input.StorageBoxDetailId, Guid.Empty, input.ManageListQuantity);
        //}
        //[Authorize(WarehouseManagementPermissions.StockTaskManagement.Update)]
        public async Task<StockTaskDto> SetStartCellAsync(UpdateStockTaskCellDto input)
        {
            var cell = await _cellRepository.GetAsync(input.StartCellId);
            if (cell == null)
                throw new UserFriendlyException(message: "库位不存在");
            var stockTask = await _stockTaskManagement.SetStartCellAsync(input.Id, input.StartCellId, cell.CellCode);
            return base.ObjectMapper.Map<StockTask, StockTaskDto>(stockTask);
        }
        //[Authorize(WarehouseManagementPermissions.StockTaskManagement.Update)]
        public async Task<StockTaskDto> SetEndCellAsync(UpdateStockTaskCellDto input)
        {
            var cell = await _cellRepository.GetAsync(input.EndCellId);
            if (cell == null)
                throw new UserFriendlyException(message: "库位不存在");
            var stockTask = await _stockTaskManagement.SetEndCellAsync(input.Id, input.EndCellId, cell.CellCode);
            return base.ObjectMapper.Map<StockTask, StockTaskDto>(stockTask);
        }
        //[Authorize(WarehouseManagementPermissions.StockTaskManagement.Update)]
        public async Task<StockTaskDto> SetAsCompletedAsync(IdIntInput input)
        {
            var stockTask = await _stockTaskManagement.SetAsCompletedAsync(input.Id);
            return base.ObjectMapper.Map<StockTask, StockTaskDto>(stockTask);
        }
        //[Authorize(WarehouseManagementPermissions.StockTaskManagement.Update)]
        public async Task<StockTaskDto> SetAsExecutingAsync(IdIntInput input)
        {
            Log.Information($"Task:{input.Id.ToString()} SetAsExecuting is start");
            var stockTask = await _stockTaskManagement.SetAsExecutingAsync(input.Id);


            return base.ObjectMapper.Map<StockTask, StockTaskDto>(stockTask);
        }
        //[Authorize(WarehouseManagementPermissions.StockTaskManagement.Update)]
        public async Task<StockTaskDto> SetAsCancelAsync(IdIntInput input)
        {
            var stockTask = await _stockTaskManagement.SetAsCancelAsync(input.Id);

            //通过任务id 找到agvtask 数据 找到后 用agvtaskid 调用取消agv任务
            var agvTaskRepository = await _agvTaskRepository.FindByStockTaskIdAsync(input.Id);

            await _agvTaskAppService.SetAsCancelAsync(agvTaskRepository.Id, true);

            // 如果是HCKMTransfer任务取消，需要解锁相关库位
            if (stockTask != null && stockTask.ManageTypeCode == ManageType.HCKMTransfer)
            {
                Log.Information($"SetAsCancelAsync: HCKMTransfer任务取消，开始解锁相关库位");
                
                // 解锁ManageLaneWay字段指定的库位（如果被锁定）
                if (!string.IsNullOrEmpty(stockTask.ManageLaneWay))
                {
                    var manageLaneWayCell = await _cellRepository.FindByCodeAsync(stockTask.ManageLaneWay);
                    if (manageLaneWayCell != null && manageLaneWayCell.RunStatus == CellRunStatus.Selected)
                    {
                        await _cellManager.SetAsEnableAsync(manageLaneWayCell.CellCode);
                        Log.Information($"SetAsCancelAsync: 已解锁ManageLaneWay指定的库位: {stockTask.ManageLaneWay}");
                    }
                    else if (manageLaneWayCell == null)
                    {
                        Log.Warning($"SetAsCancelAsync: ManageLaneWay指定的库位不存在: {stockTask.ManageLaneWay}");
                    }
                }
                
                // 解锁92-3-2库位（如果被锁定）
                var cell9232 = await _cellRepository.FindByCodeAsync("92-3-2");
                if (cell9232 != null && cell9232.RunStatus == CellRunStatus.Selected)
                {
                    await _cellManager.SetAsEnableAsync(cell9232.CellCode);
                    Log.Information($"SetAsCancelAsync: 已解锁92-3-2库位");
                }
                else if (cell9232 == null)
                {
                    Log.Warning($"SetAsCancelAsync: 92-3-2库位不存在");
                }
            }
            
            // 如果是CTUNpFullStockOutRKM任务取消，需要解绑91-8-1和92-4-2库位
            if (stockTask != null && stockTask.ManageTypeCode == ManageType.CTUNpFullStockOutRKM)
            {
                Log.Information($"SetAsCancelAsync: CTUNpFullStockOutRKM任务取消，开始解绑91-8-1和92-4-2库位");
                
                // 解绑91-8-1库位（容器类型1）
                var cell9181 = await _cellRepository.FindByCodeAsync("91-8-1");
                if (cell9181 != null)
                {
                    try
                    {
                        // 调用RCS解绑91-8-1库位（容器类型1）
                        await _agvTaskManager.BindCtnrAndBinAsync(cell9181.CellName, "1", null, "1", "0");
                        Log.Information($"SetAsCancelAsync: RCS解绑91-8-1库位成功");
                    }
                    catch (Exception ex)
                    {
                        Log.Warning($"SetAsCancelAsync: RCS解绑91-8-1库位失败: {ex.Message}，继续执行");
                        // 继续执行，不中断流程
                    }
                    
                    // 解锁91-8-1库位（如果被锁定）
                    if (cell9181.RunStatus == CellRunStatus.Selected)
                    {
                        await _cellManager.SetAsEnableAsync(cell9181.CellCode);
                        Log.Information($"SetAsCancelAsync: 已解锁91-8-1库位");
                    }
                }
                else
                {
                    Log.Warning($"SetAsCancelAsync: 库位91-8-1不存在");
                }
                
                // 解绑92-4-2库位（容器类型1）
                var cell9242 = await _cellRepository.FindByCodeAsync("92-4-2");
                if (cell9242 != null)
                {
                    try
                    {
                        // 调用RCS解绑92-4-2库位（容器类型1）
                        await _agvTaskManager.BindCtnrAndBinAsync(cell9242.CellName, "1", null, "1", "0");
                        Log.Information($"SetAsCancelAsync: RCS解绑92-4-2库位成功");
                    }
                    catch (Exception ex)
                    {
                        Log.Warning($"SetAsCancelAsync: RCS解绑92-4-2库位失败: {ex.Message}，继续执行");
                        // 继续执行，不中断流程
                    }
                    
                    // 解锁92-4-2库位（如果被锁定）
                    if (cell9242.RunStatus == CellRunStatus.Selected)
                    {
                        await _cellManager.SetAsEnableAsync(cell9242.CellCode);
                        Log.Information($"SetAsCancelAsync: 已解锁92-4-2库位");
                    }
                }
                else
                {
                    Log.Warning($"SetAsCancelAsync: 库位92-4-2不存在");
                }
            }

            return base.ObjectMapper.Map<StockTask, StockTaskDto>(stockTask);
        }
        [AllowAnonymous]
        public async Task<DaysSumDto> GetDaysSumAsync(int days)
        {
            var list = await _stockTaskRepository.GetListAsync(f => f.CreationTime > DateTime.Today.AddDays(-days));
            DaysSumDto daysSumDto = new DaysSumDto();
            daysSumDto.StockInSums = new int[days];
            daysSumDto.StockOutSums = new int[days];
            daysSumDto.Days = new int[days];
            for (int i = 0; i < days; i++)
            {
                int aa = (DateTime.Today - DateTime.Today.AddDays(-i)).Days;
                daysSumDto.Days[i] = DateTime.Today.AddDays(-i).Day;

                //去除重复数据
                var stockInDistcList = list.FindAll(f => f.ManageTypeCode == ManageType.CTUStockIn & (DateTime.Today.AddDays(1) - f.CreationTime).Days == i);
                //var stockInSum = stockInDistcList.Count();
                daysSumDto.StockInSums[i] = stockInDistcList.Count;

                //去除重复数据
                var stockOutDistcList = list.FindAll(f => f.ManageTypeCode == ManageType.CTUStockOut & (DateTime.Today.AddDays(1) - f.CreationTime).Days == i);
                //var stockOutSum = stockOutDistcList.Count();
                daysSumDto.StockOutSums[i] = stockOutDistcList.Count;
            }
            return daysSumDto;
        }

        [AllowAnonymous]
        public async Task<DaysSumDto> GetTodayHourSumAsync(int hours)
        {
            var list = await _stockTaskRepository.GetListAsync(f => f.CreationTime > DateTime.Now.AddHours(-hours));
            DaysSumDto daysSumDto = new DaysSumDto();
            daysSumDto.StockInSums = new int[hours];
            daysSumDto.StockOutSums = new int[hours];
            daysSumDto.Days = new int[hours];
            for (int i = 0; i < hours; i++)
            {
                //int aa = (DateTime.Today - DateTime.Today.AddHours(-i)).Days;
                int aa = DateTime.Now.AddHours(-i).Hour;
                daysSumDto.Days[i] = aa;

                //去除重复数据
                var stockInDistcList = list.FindAll(f => f.ManageTypeCode == ManageType.CTUStockIn & f.CreationTime.Hour == aa);
                //var stockInSum = stockInDistcList.Count();
                daysSumDto.StockInSums[i] = stockInDistcList.Count;

                //去除重复数据
                var stockOutDistcList = list.FindAll(f => f.ManageTypeCode == ManageType.CTUStockOut & f.CreationTime.Hour == aa);
                //var stockOutSum = stockOutDistcList.Count();
                daysSumDto.StockOutSums[i] = stockOutDistcList.Count;
            }
            return daysSumDto;
        }

        [AllowAnonymous]
        public async Task<ListResultDto<StockTaskDto>> GetAgvTaskListAsync()
        {
            var list = await _stockTaskRepository.GetListAsync(f => (f.ManageStatus != ManageStatus.Complete & f.ManageStatus != ManageStatus.Cancel));
            var agvTaskDtos = ObjectMapper.Map<List<StockTask>, List<StockTaskDto>>(list);
            return new ListResultDto<StockTaskDto>(agvTaskDtos);
        }
        [AllowAnonymous]
        public async Task<List<StockTaskDetailDto>> GetListByBoxCode(StockTaskDto input)
        {
            var queryable = await _stockTaskRepository.GetQueryableAsync();

            //Prepare a query to join books and authors
            var query = from stockTask in queryable
                        join stockTaskDetail in await _stockTaskDetailRepository.GetQueryableAsync() on stockTask.Id equals stockTaskDetail.StockTaskId
                        join goods in await _goodsRepository.GetQueryableAsync() on stockTaskDetail.GoodsId equals goods.Id
                        where stockTask.StockBarcode == input.StockBarcode && stockTask.ManageTypeCode == ManageType.CTUNpFullStockOut && stockTask.ManageStatus == ManageStatus.WaitingConfirm
                        select new { stockTaskDetail, goods, stockTask };



            //Execute the query and get a list
            var queryResult = await AsyncExecuter.ToListAsync(query);

            //Convert the query result to a list of BookDto objects
            var taskHisDetailDtos = queryResult.Select(x =>
            {
                var taskHisDetailDtos = ObjectMapper.Map<StockTaskDetail, StockTaskDetailDto>(x.stockTaskDetail);
                taskHisDetailDtos.StockBarcode = x.stockTask.StockBarcode;
                taskHisDetailDtos.GoodsCode = x.goods.GoodsCode;
                taskHisDetailDtos.GoodsName = x.goods.GoodsName;
                taskHisDetailDtos.GoodsSpec = x.goods.GoodsSpec;
                taskHisDetailDtos.GoodsBand = x.goods.GoodsConstProperty1;
                taskHisDetailDtos.GoodsUnits = x.goods.GoodsUnits;//单位
                taskHisDetailDtos.Quantity = x.stockTaskDetail.ManageListQuantity;
                taskHisDetailDtos.GoodsProperty1 = x.stockTaskDetail.GoodsProperty1;
                taskHisDetailDtos.StockId = x.stockTaskDetail.StockTaskId;
                return taskHisDetailDtos;
            }).ToList();

            //Get the total count with another query
            //var totalCount = await _taskHisDetailRepository.GetCountAsync();
            //var totalCount = queryResult.Count();

            return new List<StockTaskDetailDto>(taskHisDetailDtos);
        }
        /// <summary>
        /// 确认出库
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [AllowAnonymous]
        public async Task<List<StockTaskDetailDto>> GetOutListComplete(OutCellTrue inputs)
        {

            //更新任务明细表
            // int stockTaskDetailId, int stockTaskId, int storageBoxDetailId, int planDetailId,
            //string goodsBatchNo,decimal manageListQuantity,
            foreach (var input in inputs.Output)
            {
                await _stockTaskManagement.UpdateDetailQuantityAsync(input.Id, input.StockTaskId, input.ManageListQuantity);
            }

            //出库任务完成 含有多个任务
            var inputsGroup = inputs.Output.GroupBy(g => g.StockTaskId);
            foreach (var input in inputsGroup)
            {
                await _stockTaskManagement.SetAsCompletedAsync(input.Key);
            }
            //await _stockTaskManagement.SetAsCompletedAsync(input.)
            //var stockTask = await _stockTaskManagement.UpdateDetailAsync();
            //创建回库任务
            var create = new CreateStockTaskDto();
            create.StockBarcode = inputs.BoxCode;
            create.StartCellCode = inputs.StartCellCode;
            create.ManageTypeCode = "CTUNPFullStockIn";
            await CreateCTUStockInAsync(create);

            return new List<StockTaskDetailDto>();
        }
        //更新物料状态和工序状态
        public async Task<bool> ChangeMaterialStatus(ChangeMaterialStatusDto input)
        {
            try
            {
                //var s = await _storageBoxDetailRepository.GetAsync(x => x.GoodsCode == input.Goodscode & x.StorageBoxId == Convert.ToInt64(input.Taskid));
                var s = await _storageBoxDetailRepository.GetListAsync(x => x.GoodsCode == input.GoodsCode & x.GoodsProperty1 == input.BatchNumber & x.GoodsProperty2 == input.Supplier);
                foreach (StorageBoxDetail A in s)
                {
                    A.MaterialStatusCode = input.MaterialStatus;
                    A.ProcessStatusCode = input.ProcessStatus;
                    //s.ProcessStatusCode = Enum.Parse<ProcessStatus>(input.Processstatus);
                    await _storageBoxDetailRepository.UpdateAsync(A);

                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        //通知U8
        public async Task<ResultYongYouDto> CallYongYouUp(YongYouReqDto yongYouReqDto)
        {
            try
            {
                return await _yongYouApiManager.AddAsync(yongYouReqDto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        //登录U8
        public async Task<YongYouLoginResDto> YongYouLogin()
        {
            try
            {
                return await _yongYouApiManager.LoginAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        //获取交易码
        public async Task<YongYouGetTradeIdDto> GetTradeIdAsync()
        {
            try
            {
                return await _yongYouApiManager.GetTradeidAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        //查询调拨单
        public async Task<YongYouGetTaskDto> GetAsync(string tradeId)
        {
            try
            {
                return await _yongYouApiManager.GetAsync(tradeId);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<string> GetdefaultlocationCodeAsync(string name)
        {
            // 查询数据库中DefaultLocation表中LocationName等于name的数据
            var defaultLocation = await defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == name);

            if (defaultLocation != null)
            {
                // 如果找到匹配的数据，则返回LocationCode
                return defaultLocation.LocationCode;
            }
            else
            {
                // 如果未找到匹配的数据，则返回空字符串或者其他默认值
                return string.Empty; // 或者返回null或其他默认值
            }
        }

        /// <summary>
        /// 通过点位编码检查该点位是否存在任务
        /// </summary>
        /// <param name="input">包含点位编码的请求DTO</param>
        /// <returns>点位任务存在情况</returns>
        public async Task<CellTaskExistResultDto> CheckCellTaskExistAsync(CheckCellTaskExistDto input)
        {
            try
            {
                Log.Information($"开始检查点位 {input.CellCode} 是否存在任务");

                // 查询该点位的信息
                var cell = await _cellRepository.FindByCodeAsync(input.CellCode);
                if (cell == null)
                {
                    throw new UserFriendlyException(message: $"点位编码 {input.CellCode} 不存在");
                }

                // 查询作为起始点位的未完成任务（排除已完成和已取消的任务）
                var startCellTasks = await _stockTaskRepository.GetListAsync(
                    f => f.StartCellCode == input.CellCode 
                    && f.ManageStatus != ManageStatus.Complete 
                    && f.ManageStatus != ManageStatus.Cancel
                );

                // 查询作为结束点位的未完成任务
                var endCellTasks = await _stockTaskRepository.GetListAsync(
                    f => f.EndCellCode == input.CellCode 
                    && f.ManageStatus != ManageStatus.Complete 
                    && f.ManageStatus != ManageStatus.Cancel
                );

                // 构建返回结果
                var result = new CellTaskExistResultDto
                {
                    CellCode = input.CellCode,
                    StartCellTaskCount = startCellTasks.Count,
                    EndCellTaskCount = endCellTasks.Count,
                    TotalTaskCount = startCellTasks.Count + endCellTasks.Count,
                    HasTask = startCellTasks.Count > 0 || endCellTasks.Count > 0
                };

                // 添加任务简要信息
                foreach (var task in startCellTasks)
                {
                    result.Tasks.Add(new TaskBriefInfo
                    {
                        TaskId = task.Id,
                        ManageTypeCode = task.ManageTypeCode.ToString(),
                        ManageStatus = task.ManageStatus.ToString(),
                        StockBarcode = task.StockBarcode,
                        StartCellCode = task.StartCellCode,
                        EndCellCode = task.EndCellCode,
                        CellRole = "StartCell",
                        CreationTime = task.CreationTime.ToString("yyyy-MM-dd HH:mm:ss")
                    });
                }

                foreach (var task in endCellTasks)
                {
                    result.Tasks.Add(new TaskBriefInfo
                    {
                        TaskId = task.Id,
                        ManageTypeCode = task.ManageTypeCode.ToString(),
                        ManageStatus = task.ManageStatus.ToString(),
                        StockBarcode = task.StockBarcode,
                        StartCellCode = task.StartCellCode,
                        EndCellCode = task.EndCellCode,
                        CellRole = "EndCell",
                        CreationTime = task.CreationTime.ToString("yyyy-MM-dd HH:mm:ss")
                    });
                }

                Log.Information($"点位 {input.CellCode} 检查完成：存在任务={result.HasTask}，总任务数={result.TotalTaskCount}");

                return result;
            }
            catch (UserFriendlyException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Log.Error($"检查点位任务失败: {ex.Message}", ex);
                throw new UserFriendlyException(message: $"检查点位任务失败: {ex.Message}");
            }
        }
    }
}
