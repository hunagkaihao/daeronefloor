using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Application.Dtos;
using Lion.AbpPro.Extension.Customs.Dtos;
using WarehouseManagement.StorageBoxs.Dto;

namespace WarehouseManagement.StorageBoxs
{
    public interface IStorageBoxAppService : IApplicationService
    {

        /// <summary>
        /// 新增料箱
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<StorageBoxDto> CreateAsync(CreateStorageBoxDto input);
        /// <summary>
        /// 批量创建
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task CreateManyAsync(List<CreateStorageBoxDto> inputs);
        Task CreateDetailAsync(CreateStorageDetailInput input);

        Task CreateDetailByBarcodeAsync(CreateStorageDetailByBarcodeInput input);

        Task CreateGoodsAsync(CreateStorageGoodsInput input);
        /// <summary>
        /// 分页查询书籍
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResultDto<StorageBoxDto>> GetPagingListAsync(PagingStorageBoxListInput input);
        /// <summary>
        /// 获取空料箱清单
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResultDto<StorageBoxDto>> GetPagingEmptyBoxListAsync(PagingStorageBoxListInput input);

        Task<PagedResultDto<StorageBoxDetailDto>> GetPagingDetailListAsync(
    PagingStorageBoxDetailInput input);
        Task<PagedResultDto<PagingStorageBoxGoodsOutput>> GetPagingGoodsListAsync(
PagingStorageBoxGoodsInput input);

        /// <summary>
        /// 更新书籍
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<StorageBoxDto> UpdateAsync(UpdateStorageBoxDto input);

        Task UpdateDetailAsync(UpdateStorageBoxDetailDto input);
        Task UpdateGoodsAsync(UpdateStorageBoxGoodsDto input);

        /// <summary>
        /// 删除书籍
        /// </summary>
        Task DeleteAsync(IdIntInput input);

        Task DeleteDetailAsync(DeleteStorageBoxDetailInput input);

        Task DeleteGoodsAsync(DeleteStorageBoxGoodsInput input);

        /// <summary>
        /// 通过料箱编码获取物料清单
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResultDto<StorageBoxDetailDto>> GetPagingDetailListByBoxCodeAsync(
PagingStorageBoxDetailByCodeInput input);

        /// <summary>
        /// 通过料盒条码查询
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<StorageBoxDto> GetByBoxCodeAsync(CreateStorageBoxDto input);
        /// <summary>
        /// 组盘--扫码料箱获取已组箱清单
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<List<GoodsInBox>> GetListByScanBoxCodeAsync(CreateStorageBoxDto input);
        /// <summary>
        /// 组箱--扫码物料编码获取物料信息
        /// </summary>
        /// <param name="goodsCode"></param>
        /// <returns></returns>
        Task<List<GoodsInBox>> GetListByScanGoodsCodeAsync(string goodsCode);

       
        /// <summary>
        /// 批量物料组盘
        /// </summary>
        /// <param name="inputs"></param>
        /// <returns></returns>
        Task BindGoodssAsync(BindGoodssInput input);
        /// <summary>
        /// 拣选分配
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PickAssignOutputDto> PickAssignAsync(PickAssignInputDto input);
        /// <summary>
        /// 获取库位水位图
        /// </summary>
        /// <returns></returns>
        Task<WaterLevelChartDto> GetWaterLevelChartAsync();

        /// <summary>
        /// 容器换绑库位（解绑旧库位，绑定新库位，同时通知RCS）
        /// </summary>
        /// <param name="input">换绑请求DTO</param>
        /// <returns>换绑结果</returns>
        Task<RebindStorageBoxCellResultDto> RebindStorageBoxCellAsync(RebindStorageBoxCellDto input);

        /// <summary>
        /// 容器解绑库位（RCS解绑 + 旧库位无货 + WMS容器CellId清零）
        /// </summary>
        Task<UnbindStorageBoxCellResultDto> UnbindStorageBoxCellAsync(UnbindStorageBoxCellDto input);

        /// <summary>
        /// 容器绑定库位（要求容器当前未绑定库位；逻辑与换绑中的绑定段一致）
        /// </summary>
        Task<RebindStorageBoxCellResultDto> BindStorageBoxCellAsync(RebindStorageBoxCellDto input);

        /// <summary>
        /// 库存删除：按容器编号清空组盘明细与绑定物料，删除原因写入日志（不删除容器档案）
        /// </summary>
        Task DeleteInventoryByBoxCodeAsync(DeleteInventoryByBoxCodeInput input);

    }
}
