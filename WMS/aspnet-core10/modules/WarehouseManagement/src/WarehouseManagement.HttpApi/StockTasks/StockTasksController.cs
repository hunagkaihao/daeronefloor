using Lion.AbpPro.Extension.Customs.Dtos;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using WarehouseManagement.AgvTasks.Dto;
using WarehouseManagement.StockTasks.Dto;
using WarehouseManagement.StorageBoxs;
using WarehouseManagement.StorageBoxs.Dto;

namespace WarehouseManagement.StockTasks
{
    [Route("StockTasks")]
    public class StockTasksController : WarehouseManagementController, IStockTaskAppService
    {
        private readonly IStockTaskAppService _stockTaskAppService;
        private static IStockTaskAppService __stockTaskAppService = null;

        public StockTasksController(IStockTaskAppService stockTaskAppService)
        {
            _stockTaskAppService = stockTaskAppService;
        }

        [HttpPost("createIn")]
        [SwaggerOperation(summary: "创建入库", Tags = new[] { "StockTasks" })]
        public async Task<StockTaskDto> CreateStockInAsync(CreateStockTaskDto input)
        {
            return await _stockTaskAppService.CreateStockInAsync(input);
        }
        //达尔空容器入库
        [HttpPost("createCTUIn")]
        [SwaggerOperation(summary: "创建CTU入库", Tags = new[] { "StockTasks" })]
        public async Task<StockTaskDto> CreateCTUStockInAsync(CreateStockTaskDto input)
        {
            return await _stockTaskAppService.CreateCTUStockInAsync(input);
        }
        //缓存线空箱入仓库
        [HttpPost("createCacheLineEmptyBoxIn")]
        [SwaggerOperation(summary: "缓存线空箱入仓库", Tags = new[] { "StockTasks" })]
        public async Task<StockTaskDto> CreateCacheLineEmptyBoxInAsync(CreateStockTaskDto input)
        {
            return await _stockTaskAppService.CreateCacheLineEmptyBoxInAsync(input);
        }
        /// <summary>热翻空箱入大输送线上层（F006，终点 92-1-2）</summary>
        [HttpPost("createHotFlipEmptyBoxToUpperBigConveyor")]
        [SwaggerOperation(summary: "热翻空箱入大输送线上层", Tags = new[] { "StockTasks" })]
        public async Task<StockTaskDto> CreateHotFlipEmptyBoxToUpperBigConveyorAsync(CreateStockTaskDto input)
        {
            return await _stockTaskAppService.CreateHotFlipEmptyBoxToUpperBigConveyorAsync(input);
        }
        /// <summary>
        /// 达尔创建组盘入库
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("createBindBoxIn")]
        [SwaggerOperation(summary: "达尔创建组盘入库", Tags = new[] { "StockTasks" })]
        public async Task<StockTaskDto> CreateBindBoxStockInAsync(CreateBindBoxStockTaskDto input)
        {
            return await _stockTaskAppService.CreateBindBoxStockInAsync(input);
        }

        /// <summary>
        /// 达尔创建输送线入库
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("createSSXBoxIn")]
        [SwaggerOperation(summary: "达尔创建输送线入库", Tags = new[] { "StockTasks" })]
        public async Task<StockTaskDto> CreateSSXStockInAsync(CreateBindBoxStockTaskDto input)
        {
            return await _stockTaskAppService.CreateSSXStockInAsync(input);
        }




        [HttpPost("createOut")]
        [SwaggerOperation(summary: "创建空箱出库", Tags = new[] { "StockTasks" })]
        public async Task<StockTaskDto> CreateStockOutAsync(CreateStockTaskDto input)
        {
            return await _stockTaskAppService.CreateStockOutAsync(input);
        }
        /// <summary>
        /// 达尔创建空容器出库
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("createCTUOut")]
        [SwaggerOperation(summary: "创建CTU出库", Tags = new[] { "StockTasks" })]
        public async Task<StockTaskDto> CreateCTUStockOutAsync(CreateStockTaskDto input)
        {
            return await _stockTaskAppService.CreateCTUStockOutAsync(input);
        }
        /// <summary>
        /// 达尔创建CTU移库
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("createCTUTransfer")]
        [SwaggerOperation(summary: "创建CTU移库", Tags = new[] { "StockTasks" })]
        public async Task<StockTaskDto> CreateCTUTransferAsync(CreateCTUTransferDto input)
        {
            return await _stockTaskAppService.CreateCTUTransferAsync(input);
        }

        /// <summary>
        /// 地面-热翻斗备料（目标为93-1-1～93-7-1 中首个可用空位，RCS F0004）
        /// </summary>
        [HttpPost("createGroundHotFlipperPrepare")]
        [SwaggerOperation(summary: "地面-热翻斗备料任务", Tags = new[] { "StockTasks" })]
        public async Task<StockTaskDto> CreateGroundHotFlipperPrepareAsync(CreateCTUTransferDto input)
        {
            return await _stockTaskAppService.CreateGroundHotFlipperPrepareAsync(input);
        }

        /// <summary>
        /// 缓存备料快空满交换
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("createHCKMTransfer")]
        [SwaggerOperation(summary: "创建缓存备料快空满交换", Tags = new[] { "StockTasks" })]
        public async Task<StockTaskDto> CreateHCKMTransferAsync(CreateCTUTransferDto input)
        {
            return await _stockTaskAppService.CreateHCKMTransferAsync(input);
        }



        [HttpPost("createPickOut")]
        [SwaggerOperation(summary: "创建拣选出库", Tags = new[] { "StockTasks" })]
        public async Task CreatePickStockOutAsync(List<PickAssignDto> inputs)
        {
            await _stockTaskAppService.CreatePickStockOutAsync(inputs);
        }

        //达尔创建物料出库 pda 页面
        [HttpPost("createGoodsOut")]
        [SwaggerOperation(summary: "创建物料直接出库", Tags = new[] { "StockTasks" })]
        public async Task CreateGoodsOutAsync(GoodsOutDto inputs)
        {
            await _stockTaskAppService.CreateGoodsOutAsync(inputs);
        }

        //达尔创建物料出库-使用F016模板 pda 页面
        [HttpPost("rclfdcreateGoodsOut")]
        [SwaggerOperation(summary: "创建物料直接出库-使用F016模板", Tags = new[] { "StockTasks" })]
        public async Task RclfdCreateGoodsOutAsync(GoodsOutDto inputs)
        {
            await _stockTaskAppService.RclfdCreateGoodsOutAsync(inputs);
        }

        /// <summary>
        /// 地面缓存区出库（GrdCacheAreaStockOut，RCS F021）
        /// </summary>
        [HttpPost("createGroundCacheAreaGoodsOut")]
        [SwaggerOperation(summary: "地面缓存区出库任务", Tags = new[] { "StockTasks" })]
        public async Task CreateGroundCacheAreaGoodsOutAsync(GoodsOutDto inputs)
        {
            await _stockTaskAppService.CreateGroundCacheAreaGoodsOutAsync(inputs);
        }

        //达尔创建物料出库且空满交换-使用RKM001模板 pda 页面
        [HttpPost("createRKMGoodsOut")]
        [SwaggerOperation(summary: "创建物料出库且空满交换-使用RKM001模板", Tags = new[] { "StockTasks" })]
        public async Task CreateRKMGoodsOutAsync(GoodsOutDto inputs)
        {
            await _stockTaskAppService.CreateRKMGoodsOutAsync(inputs);
        }

        //达尔创建物料出库-到热处理待转区 pda 页面
        [HttpPost("createGoodsOutToTrans")]
        [SwaggerOperation(summary: "创建物料直接出库-到待转区", Tags = new[] { "StockTasks" })]
        public async Task CreateGoodsOutToTransAsync(GoodsOutDto inputs)
        {
            await _stockTaskAppService.CreateGoodsOutToTransAsync(inputs);
        }

        //达尔创建物料出库2 pc端页面
        [HttpPost("createGoodsOut2")]
        [SwaggerOperation(summary: "创建物料直接出库", Tags = new[] { "StockTasks" })]
        public async Task CreateGoodsOutAsync2(GoodsOutDto inputs)
        {

             await _stockTaskAppService.CreateGoodsOutAsync2(inputs);

        }

        [HttpPost("createByCode")]
        [SwaggerOperation(summary: "创建托盘", Tags = new[] { "StockTasks" })]
        public async Task<StockTaskDto> CreateByCodeAsync(CreateStockTaskDto input)
        {
            return await _stockTaskAppService.CreateByCodeAsync(input);
        }
        [HttpPost("createDetail")]
        [SwaggerOperation(summary: "绑定托盘物料", Tags = new[] { "StockTasks" })]
        public async Task CreateDetailAsync(CreateStockTaskDetailInput input)
        {
            await _stockTaskAppService.CreateDetailAsync(input);
        }
        //[HttpPost("createDetailByCode")]
        //[SwaggerOperation(summary: "绑定托盘物料", Tags = new[] { "StockTasks" })]
        //public async Task CreateDetailByBarcodeAsync(CreateStockTaskDetailByBarcodeInput input)
        //{
        //    await _stockTaskAppService.CreateDetailByBarcodeAsync(input);
        //}
        [HttpPost("delete")]
        [SwaggerOperation(summary: "删除托盘", Tags = new[] { "StockTasks" })]
        public async Task DeleteAsync(IdIntInput input)
        {
            await _stockTaskAppService.DeleteAsync(input);
        }
        [HttpPost("deleteDetail")]
        [SwaggerOperation(summary: "解绑托盘物料", Tags = new[] { "StockTasks" })]
        public async Task DeleteDetailAsync(DeleteStockTaskDetailInput input)
        {
            await _stockTaskAppService.DeleteDetailAsync(input);
        }
        [HttpPost("page")]
        [SwaggerOperation(summary: "获取托盘清单", Tags = new[] { "StockTasks" })]
        public async Task<PagedResultDto<StockTaskDto>> GetPagingListAsync(PagingStockTaskListInput input)
        {
            return await _stockTaskAppService.GetPagingListAsync(input); ;
        }
        [HttpPost("pageDetail")]
        [SwaggerOperation(summary: "获取入库物料清单", Tags = new[] { "StockTasks" })]
        public async Task<PagedResultDto<StockTaskDetailDto>> GetPagingDetailListAsync(
    PagingStockTaskDetailInput input)
        {
            return await _stockTaskAppService.GetPagingDetailListAsync(input);
        }
        [HttpPost("update")]
        [SwaggerOperation(summary: "修改托盘", Tags = new[] { "StockTasks" })]
        public async Task<StockTaskDto> UpdateAsync(UpdateStockTaskDto input)
        {
            return await _stockTaskAppService.UpdateAsync(input);
        }
        [HttpPost("updateDetail")]
        [SwaggerOperation(summary: "修改托盘物料绑定", Tags = new[] { "StockTasks" })]
        public async Task UpdateDetailAsync(UpdateStockTaskDetailDto input)
        {
            await _stockTaskAppService.UpdateDetailAsync(input);
        }
        [HttpPost("updateSCell")]
        [SwaggerOperation(summary: "设置入库库位", Tags = new[] { "StockTasks" })]
        public async Task<StockTaskDto> SetStartCellAsync(UpdateStockTaskCellDto input)
        {
            return await _stockTaskAppService.SetStartCellAsync(input);
        }
        [HttpPost("updateECell")]
        [SwaggerOperation(summary: "设置入库库位", Tags = new[] { "StockTasks" })]
        public async Task<StockTaskDto> SetEndCellAsync(UpdateStockTaskCellDto input)
        {
            return await _stockTaskAppService.SetEndCellAsync(input);
        }
        [HttpPost("taskCompleted")]
        [SwaggerOperation(summary: "完成任务", Tags = new[] { "StockTasks" })]
        public async Task<StockTaskDto> SetAsCompletedAsync(IdIntInput input)
        {
            return await _stockTaskAppService.SetAsCompletedAsync(input);
        }
        [HttpPost("taskExecute")]
        [SwaggerOperation(summary: "下达任务", Tags = new[] { "StockTasks" })]
        public async Task<StockTaskDto> SetAsExecutingAsync(IdIntInput input)
        {
            return await _stockTaskAppService.SetAsExecutingAsync(input);
        }
        [HttpPost("taskCancel")]
        [SwaggerOperation(summary: "下达任务", Tags = new[] { "StockTasks" })]
        public async Task<StockTaskDto> SetAsCancelAsync(IdIntInput input)
        {
            return await _stockTaskAppService.SetAsCancelAsync(input);
        }
        [HttpPost("getDaysSum")]
        [SwaggerOperation(summary: "获取每日出入库报表", Tags = new[] { "StockTasks" })]
        public async Task<DaysSumDto> GetDaysSumAsync(int days)
        {
            return await _stockTaskAppService.GetDaysSumAsync(days);
        }
        [HttpPost("getHoursSum")]
        [SwaggerOperation(summary: "获取当前分时出入库报表", Tags = new[] { "StockTasks" })]
        public async Task<DaysSumDto> GetTodayHourSumAsync(int days)
        {
            return await _stockTaskAppService.GetTodayHourSumAsync(days);
        }
        [HttpPost("getAgvTaskList")]
        [SwaggerOperation(summary: "获取当前正在执行的任务", Tags = new[] { "StockTasks" })]
        public async Task<ListResultDto<StockTaskDto>> GetAgvTaskListAsync()
        {
            return await _stockTaskAppService.GetAgvTaskListAsync();
        }

        [HttpPost("getOutListByBoxCode")]
        [SwaggerOperation(summary: "获取出库任务清单通过料箱", Tags = new[] { "StorageBoxDetails" })]
        public async Task<List<StockTaskDetailDto>> GetListByBoxCode(StockTaskDto input)
        {
            return await _stockTaskAppService.GetListByBoxCode(input);
        }

        [HttpPost("getOutListComplete")]
        [SwaggerOperation(summary: "出库确认", Tags = new[] { "StorageBoxDetails" })]
        public async Task<List<StockTaskDetailDto>> GetOutListComplete(OutCellTrue input)
        {
            return await _stockTaskAppService.GetOutListComplete(input);
        }
        //PC创建出库
        [HttpPost("createCTUOutlgp")]
        [SwaggerOperation(summary: "通过料号供应商批号找到最早时间创建出库", Tags = new[] { "StockTasks" })]
        public async Task CreateCTUOutlgp(GoodsOutDto inputs)
        {
            await _stockTaskAppService.CreateCTUOutlgp(inputs);
        }
        [HttpPost("changeMaterialStatus")]
        [SwaggerOperation(summary: "改变物料状态和工序状态", Tags = new[] { "StockTasks" })]
        public async Task<bool> ChangeMaterialStatus(ChangeMaterialStatusDto inputs)
        {
            return await _stockTaskAppService.ChangeMaterialStatus(inputs);
        }
        [HttpPost("yongyoulogin")]
        [SwaggerOperation(summary: "达尔U8登录", Tags = new[] { "YongYouApi" })]
        public async Task<YongYouLoginResDto> YongYouLogin()
        {
            return await _stockTaskAppService.YongYouLogin();
        }
        [HttpPost("yongyougetTradeId")]
        [SwaggerOperation(summary: "达尔U8获取交易识别码", Tags = new[] { "YongYouApi" })]
        public async Task<YongYouGetTradeIdDto> GetTradeIdAsync()
        {
            return await _stockTaskAppService.GetTradeIdAsync();
        }
        [HttpPost("yongyouadd")]
        [SwaggerOperation(summary: "达尔U8添加调拨单", Tags = new[] { "YongYouApi" })]
        public async Task<ResultYongYouDto> CallYongYouUp(YongYouReqDto yongYouReqDto)
        {
            return await _stockTaskAppService.CallYongYouUp(yongYouReqDto);
        }
        [HttpPost("yongyouget")]
        [SwaggerOperation(summary: "达尔U8查询调拨单", Tags = new[] { "YongYouApi" })]
        public async Task<YongYouGetTaskDto> GetAsync(string tradeId)
        {
            return await _stockTaskAppService.GetAsync(tradeId);
        }

  

        [HttpPost("getDefaultLocation")]
        [SwaggerOperation(summary: "根据默认点位名称获取默认库位码", Tags = new[] { "getDefaultLocation" })]
        public async Task<string> GetdefaultlocationCodeAsync(string name)
        {
            return await _stockTaskAppService.GetdefaultlocationCodeAsync(name);
        }

        /// <summary>
        /// 通过点位编码检查该点位是否存在任务
        /// </summary>
        /// <param name="input">包含点位编码的请求DTO</param>
        /// <returns>点位任务存在情况</returns>
        [HttpPost("checkCellTaskExist")]
        [SwaggerOperation(summary: "检查点位是否存在任务", Tags = new[] { "StockTasks" })]
        public async Task<CellTaskExistResultDto> CheckCellTaskExistAsync(CheckCellTaskExistDto input)
        {
            return await _stockTaskAppService.CheckCellTaskExistAsync(input);
        }
       
    }
}
