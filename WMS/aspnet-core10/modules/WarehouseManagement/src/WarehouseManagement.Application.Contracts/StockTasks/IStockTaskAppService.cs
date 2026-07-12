using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Application.Dtos;
using Lion.AbpPro.Extension.Customs.Dtos;
using WarehouseManagement.StockTasks.Dto;
using WarehouseManagement.StorageBoxs;
using WarehouseManagement.AgvTasks.Dto;

namespace WarehouseManagement.StockTasks
{
    public interface IStockTaskAppService : IApplicationService
    {

        /// <summary>
        /// 创建立库入库
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<StockTaskDto> CreateStockInAsync(CreateStockTaskDto input);
        /// <summary>
        /// 创建CTU入库
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<StockTaskDto> CreateCTUStockInAsync(CreateStockTaskDto input);
        /// <summary>
        /// 缓存线空箱入仓库
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<StockTaskDto> CreateCacheLineEmptyBoxInAsync(CreateStockTaskDto input);
        /// <summary>
        /// 热翻空箱入大输送线上层（RCS 任务模板 F006，固定终点 92-1-2）
        /// </summary>
        Task<StockTaskDto> CreateHotFlipEmptyBoxToUpperBigConveyorAsync(CreateStockTaskDto input);
        /// <summary>
        /// 创建组盘入库
        /// </summary>
        /// <param name="inputs"></param>
        /// <returns></returns>
        Task<StockTaskDto> CreateBindBoxStockInAsync(CreateBindBoxStockTaskDto input);
        Task<StockTaskDto> CreateSSXStockInAsync(CreateBindBoxStockTaskDto input);

        /// <summary>
        /// 创建立库整托盘出库任务
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<StockTaskDto> CreateStockOutAsync(CreateStockTaskDto input);
        /// <summary>
        /// 创建CTU出库
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<StockTaskDto> CreateCTUStockOutAsync(CreateStockTaskDto input);
        /// <summary>
        /// 创建CTU移库
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<StockTaskDto> CreateCTUTransferAsync(CreateCTUTransferDto input);
        /// <summary>
        /// 地面-热翻斗备料（93排备料位，模板F0004）
        /// </summary>
        Task<StockTaskDto> CreateGroundHotFlipperPrepareAsync(CreateCTUTransferDto input);
        /// <summary>
        /// 创建缓存备料快空满交换
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<StockTaskDto> CreateHCKMTransferAsync(CreateCTUTransferDto input);
        /// <summary>
        /// 创建拣选出库任务
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task CreatePickStockOutAsync(List<PickAssignDto> inputs);
        //创建叉车物料出库
        Task CreateGoodsOutAsync(GoodsOutDto inputs);

        //创建叉车物料出库-到待转
        Task CreateGoodsOutToTransAsync(GoodsOutDto inputs);
        Task CreateGoodsOutAsync2(GoodsOutDto inputs);

        //创建叉车物料出库-使用F016模板
        Task RclfdCreateGoodsOutAsync(GoodsOutDto inputs);

        /// <summary>
        /// 地面缓存区出库（库存类型 GrdCacheAreaStockOut，RCS F021）
        /// </summary>
        Task CreateGroundCacheAreaGoodsOutAsync(GoodsOutDto inputs);

        //创建物料出库且空满交换-使用RKM001模板
        Task CreateRKMGoodsOutAsync(GoodsOutDto inputs);

        Task<StockTaskDto> CreateByCodeAsync(CreateStockTaskDto input);

        Task CreateDetailAsync(CreateStockTaskDetailInput input);

        //Task CreateDetailByBarcodeAsync(CreateStockTaskDetailByBarcodeInput input);
        /// <summary>
        /// 分页查询书籍
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResultDto<StockTaskDto>> GetPagingListAsync(PagingStockTaskListInput input);

        Task<PagedResultDto<StockTaskDetailDto>> GetPagingDetailListAsync(
    PagingStockTaskDetailInput input);

        /// <summary>
        /// 更新书籍
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<StockTaskDto> UpdateAsync(UpdateStockTaskDto input);

        Task UpdateDetailAsync(UpdateStockTaskDetailDto input);
        /// <summary>
        /// 删除书籍
        /// </summary>
        Task DeleteAsync(IdIntInput input);

        Task DeleteDetailAsync(DeleteStockTaskDetailInput input);

        Task<StockTaskDto> SetStartCellAsync(UpdateStockTaskCellDto input);

        Task<StockTaskDto> SetEndCellAsync(UpdateStockTaskCellDto input);

        Task<StockTaskDto> SetAsCompletedAsync(IdIntInput input);

        Task<StockTaskDto> SetAsExecutingAsync(IdIntInput input);
        Task<StockTaskDto> SetAsCancelAsync(IdIntInput input);

        /// <summary>
        /// 获取每日出入库报表
        /// </summary>
        /// <returns></returns>
        Task<DaysSumDto> GetDaysSumAsync(int days);
        /// <summary>
        /// 获取当天分时出入库报表
        /// </summary>
        /// <param name="hours"></param>
        /// <returns></returns>
        Task<DaysSumDto> GetTodayHourSumAsync(int hours);

        /// <summary>
        /// 依获取AGV任务清单
        /// </summary>
        /// <returns></returns>
        Task<ListResultDto<StockTaskDto>> GetAgvTaskListAsync();
        Task<List<StockTaskDetailDto>> GetListByBoxCode(StockTaskDto stockTaskDto);
        Task<List<StockTaskDetailDto>> GetOutListComplete(OutCellTrue outCellTrue);

        //创建叉车物料出库
        Task CreateCTUOutlgp(GoodsOutDto inputs);

        //跟更新物料状态
        Task<bool> ChangeMaterialStatus(ChangeMaterialStatusDto changeMaterialStatusDto );
        //添加调拨单
        Task<ResultYongYouDto> CallYongYouUp(YongYouReqDto yongYouReqDto);
        //登录U8
        Task<YongYouLoginResDto> YongYouLogin();
        //获取交易码
        Task<YongYouGetTradeIdDto> GetTradeIdAsync(); 
        //查询调拨单
        Task<YongYouGetTaskDto> GetAsync(string tradeId);

        //获取热处理点位 默认位置

        Task<string> GetdefaultlocationCodeAsync(string name);

        /// <summary>
        /// 通过点位编码检查该点位是否存在任务
        /// </summary>
        /// <param name="input">包含点位编码的请求DTO</param>
        /// <returns>点位任务存在情况</returns>
        Task<CellTaskExistResultDto> CheckCellTaskExistAsync(CheckCellTaskExistDto input);
    }
}
