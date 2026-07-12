using Lion.AbpPro.Extension.Customs.Dtos;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using WarehouseManagement.ERPApis.Dto;
using WarehouseManagement.StorageBoxs;

namespace WarehouseManagement.ERPApis
{
    [Route("ERPApis")]
    public class ERPApisController : WarehouseManagementController, IERPApiAppService
    {
        private readonly IERPApiAppService _eRPApiAppService;

        public ERPApisController(IERPApiAppService eRPApiAppService)
        {
            _eRPApiAppService = eRPApiAppService;
        }

        [HttpPost("getStocks")]
        [SwaggerOperation(summary: "获取WMS中的物料库存", Tags = new[] { "ERPApis" })]
        public async Task<List<WMSGoodsOutDto>> GetWMSStocksAsync(List<WMSGoodsDto> input)
        {
            return await _eRPApiAppService.GetWMSStocksAsync(input);
        }
        [HttpPost("applyStockOut")]
        [SwaggerOperation(summary: "申请WMS出库", Tags = new[] { "ERPApis" })]
        public async Task ApplyStockOutAsync(ApplyStockOutInput input)
        {
            await _eRPApiAppService.ApplyStockOutAsync(input);
        }
        [HttpPost("applyStockIn")]
        [SwaggerOperation(summary: "申请WMS入库", Tags = new[] { "ERPApis" })]
        public async Task ApplyStockInAsync(ApplyStockInInput input)
        {
            await _eRPApiAppService.ApplyStockInAsync(input);
        }
        [HttpPost("getGoodsListByAPI")]
        [SwaggerOperation(summary: "通过业务系统条码获取组箱的物料清单", Tags = new[] { "ERPApis" })]
        public async Task<List<GoodsInBox>> GetGoodsListByAPIAsync(GetGoodsListInput input)
        {
           return await _eRPApiAppService.GetGoodsListByAPIAsync(input);
        }

    }
}
