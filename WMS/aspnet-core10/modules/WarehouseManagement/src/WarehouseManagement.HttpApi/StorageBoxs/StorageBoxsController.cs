using Lion.AbpPro.Extension.Customs.Dtos;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using WarehouseManagement.StorageBoxs.Dto;

namespace WarehouseManagement.StorageBoxs
{
    [Route("StorageBoxs")]
    public class StorageBoxsController : WarehouseManagementController, IStorageBoxAppService
    {
        private readonly IStorageBoxAppService _storageBoxAppService;

        public StorageBoxsController(IStorageBoxAppService storageBoxAppService)
        {
            _storageBoxAppService = storageBoxAppService;
        }

        [HttpPost("create")]
        [SwaggerOperation(summary: "创建托盘", Tags = new[] { "StorageBoxs" })]
        public async Task<StorageBoxDto> CreateAsync(CreateStorageBoxDto input)
        {
            return await _storageBoxAppService.CreateAsync(input);
        }
        [HttpPost("createMany")]
        [SwaggerOperation(summary: "批量创建托盘", Tags = new[] { "StorageBoxs" })]
        public async Task CreateManyAsync(List<CreateStorageBoxDto> inputs)
        {
            await _storageBoxAppService.CreateManyAsync(inputs);
        }
        
        [HttpPost("createDetail")]
        [SwaggerOperation(summary: "绑定托盘物料", Tags = new[] { "StorageBoxs" })]
        public async Task CreateDetailAsync(CreateStorageDetailInput input)
        {
            await _storageBoxAppService.CreateDetailAsync(input);
        }
        [HttpPost("createDetailByCode")]
        [SwaggerOperation(summary: "绑定托盘物料", Tags = new[] { "StorageBoxs" })]
        public async Task CreateDetailByBarcodeAsync(CreateStorageDetailByBarcodeInput input)
        {
            await _storageBoxAppService.CreateDetailByBarcodeAsync(input);
        }
        [HttpPost("createGoods")]
        [SwaggerOperation(summary: "绑定托盘物料", Tags = new[] { "StorageBoxs" })]
        public async Task CreateGoodsAsync(CreateStorageGoodsInput input)
        {
            await _storageBoxAppService.CreateGoodsAsync(input);
        }
        [HttpPost("delete")]
        [SwaggerOperation(summary: "删除托盘", Tags = new[] { "StorageBoxs" })]
        public async Task DeleteAsync(IdIntInput input)
        {
            await _storageBoxAppService.DeleteAsync(input);
        }
        [HttpPost("deleteDetail")]
        [SwaggerOperation(summary: "解绑托盘物料", Tags = new[] { "StorageBoxs" })]
        public async Task DeleteDetailAsync(DeleteStorageBoxDetailInput input)
        {
            await _storageBoxAppService.DeleteDetailAsync(input);
        }
        [HttpPost("deleteGoods")]
        [SwaggerOperation(summary: "解绑托盘物料", Tags = new[] { "StorageBoxs" })]
        public async Task DeleteGoodsAsync(DeleteStorageBoxGoodsInput input)
        {
            await _storageBoxAppService.DeleteGoodsAsync(input);
        }
        [HttpPost("page")]
        [SwaggerOperation(summary: "获取托盘清单", Tags = new[] { "StorageBoxs" })]
        public async Task<PagedResultDto<StorageBoxDto>> GetPagingListAsync(PagingStorageBoxListInput input)
        {
            return await _storageBoxAppService.GetPagingListAsync(input); ;
        }
        [HttpPost("pageDetail")]
        [SwaggerOperation(summary: "获取入库物料清单", Tags = new[] { "StorageBoxs" })]
        public async Task<PagedResultDto<StorageBoxDetailDto>> GetPagingDetailListAsync(
    PagingStorageBoxDetailInput input)
        {
            return await _storageBoxAppService.GetPagingDetailListAsync(input);
        }

        [HttpPost("pageEmptyBoxs")]
        [SwaggerOperation(summary: "获取空托盘清单", Tags = new[] { "StorageBoxs" })]
        public async Task<PagedResultDto<StorageBoxDto>> GetPagingEmptyBoxListAsync(PagingStorageBoxListInput input)
        {
            return await _storageBoxAppService.GetPagingEmptyBoxListAsync(input); ;
        }
        [HttpPost("pageGoods")]
        [SwaggerOperation(summary: "获取入库物料清单", Tags = new[] { "StorageBoxs" })]
        public async Task<PagedResultDto<PagingStorageBoxGoodsOutput>> GetPagingGoodsListAsync(
PagingStorageBoxGoodsInput input)
        {
            return await _storageBoxAppService.GetPagingGoodsListAsync(input);
        }
        [HttpPost("update")]
        [SwaggerOperation(summary: "修改托盘", Tags = new[] { "StorageBoxs" })]
        public async Task<StorageBoxDto> UpdateAsync(UpdateStorageBoxDto input)
        {
            return await _storageBoxAppService.UpdateAsync(input);
        }
        [HttpPost("updateDetail")]
        [SwaggerOperation(summary: "修改托盘物料绑定", Tags = new[] { "StorageBoxs" })]
        public async Task UpdateDetailAsync(UpdateStorageBoxDetailDto input)
        {
            await _storageBoxAppService.UpdateDetailAsync(input);
        }
        [HttpPost("updateGoods")]
        [SwaggerOperation(summary: "修改托盘物料绑定", Tags = new[] { "StorageBoxs" })]
        public async Task UpdateGoodsAsync(UpdateStorageBoxGoodsDto input)
        {
            await _storageBoxAppService.UpdateGoodsAsync(input);
        }
        [HttpPost("pageBoxDetailsByCode")]
        [SwaggerOperation(summary: "通过条码获取料盒明细", Tags = new[] { "StorageBoxs" })]
        public async Task<PagedResultDto<StorageBoxDetailDto>> GetPagingDetailListByBoxCodeAsync(PagingStorageBoxDetailByCodeInput input)
        {
            return await _storageBoxAppService.GetPagingDetailListByBoxCodeAsync(input);
        }

        [HttpPost("getBoxByCode")]
        [SwaggerOperation(summary: "扫描料箱条码", Tags = new[] { "StorageBoxs" })]
        public async Task<StorageBoxDto> GetByBoxCodeAsync(CreateStorageBoxDto input)
        {
            return await _storageBoxAppService.GetByBoxCodeAsync(input);
        }
        [HttpPost("getListByScanBoxCode")]
        [SwaggerOperation(summary: "入库组箱扫描料箱条码", Tags = new[] { "StorageBoxs" })]
        public async Task<List<GoodsInBox>> GetListByScanBoxCodeAsync(CreateStorageBoxDto input)
        {
            return await _storageBoxAppService.GetListByScanBoxCodeAsync(input);
        }
        [HttpPost("getListByScanGoodsCode")]
        [SwaggerOperation(summary: "入库组箱扫描物料条码", Tags = new[] { "StorageBoxs" })]
        public async Task<List<GoodsInBox>> GetListByScanGoodsCodeAsync(string goodsCode)
        {
            return await _storageBoxAppService.GetListByScanGoodsCodeAsync(goodsCode);
        }
        
        [HttpPost("bindGoodss")]
        [SwaggerOperation(summary: "达尔物料组盘", Tags = new[] { "StorageBoxs" })]
        public async Task BindGoodssAsync(BindGoodssInput input)
        {
            await _storageBoxAppService.BindGoodssAsync(input);
        }
        [HttpPost("pickAssign")]
        [SwaggerOperation(summary: "物料组盘", Tags = new[] { "StorageBoxs" })]
        public async Task<PickAssignOutputDto> PickAssignAsync(PickAssignInputDto input)
        {
            return await _storageBoxAppService.PickAssignAsync(input);
        }
        [HttpPost("getWaterLevelChart")]
        [SwaggerOperation(summary: "获取库位水位图", Tags = new[] { "StorageBoxs" })]
        public async Task<WaterLevelChartDto> GetWaterLevelChartAsync()
        {
            return await _storageBoxAppService.GetWaterLevelChartAsync();
        }

        /// <summary>
        /// 容器换绑库位（解绑旧库位，绑定新库位，同时通知RCS）
        /// </summary>
        /// <param name="input">换绑请求DTO</param>
        /// <returns>换绑结果</returns>
        [HttpPost("rebindCell")]
        [SwaggerOperation(summary: "容器换绑库位", Tags = new[] { "StorageBoxs" })]
        public async Task<RebindStorageBoxCellResultDto> RebindStorageBoxCellAsync(RebindStorageBoxCellDto input)
        {
            return await _storageBoxAppService.RebindStorageBoxCellAsync(input);
        }

        /// <summary>
        /// 容器解绑库位（RCS解绑、旧库位无货、WMS 容器与库位脱离）
        /// </summary>
        [HttpPost("unbindCell")]
        [SwaggerOperation(summary: "容器解绑库位", Tags = new[] { "StorageBoxs" })]
        public async Task<UnbindStorageBoxCellResultDto> UnbindStorageBoxCellAsync(UnbindStorageBoxCellDto input)
        {
            return await _storageBoxAppService.UnbindStorageBoxCellAsync(input);
        }

        /// <summary>
        /// 容器绑定库位（仅允许未绑定库位的容器；RCS绑定 + WMS关联 + 新库位有货）
        /// </summary>
        [HttpPost("bindCell")]
        [SwaggerOperation(summary: "容器绑定库位", Tags = new[] { "StorageBoxs" })]
        public async Task<RebindStorageBoxCellResultDto> BindStorageBoxCellAsync(RebindStorageBoxCellDto input)
        {
            return await _storageBoxAppService.BindStorageBoxCellAsync(input);
        }

        /// <summary>
        /// 库存删除：按容器编号清空组盘明细与绑定物料，删除原因写入日志
        /// </summary>
        [HttpPost("deleteInventoryByBoxCode")]
        [SwaggerOperation(summary: "库存删除（按容器编号）", Tags = new[] { "StorageBoxs" })]
        public async Task DeleteInventoryByBoxCodeAsync(DeleteInventoryByBoxCodeInput input)
        {
            await _storageBoxAppService.DeleteInventoryByBoxCodeAsync(input);
        }

    }
}
