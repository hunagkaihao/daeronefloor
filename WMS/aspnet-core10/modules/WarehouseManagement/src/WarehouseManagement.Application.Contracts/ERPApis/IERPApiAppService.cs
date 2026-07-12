using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Application.Dtos;
using Lion.AbpPro.Extension.Customs.Dtos;
using WarehouseManagement.ERPApis.Dto;
using WarehouseManagement.StorageBoxs;

namespace WarehouseManagement.ERPApis
{
    public interface IERPApiAppService : IApplicationService
    {
        /// <summary>
        /// 获取WMS中的物料库存
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<List<WMSGoodsOutDto>> GetWMSStocksAsync(List<WMSGoodsDto> input);
        /// <summary>
        /// 申请WMS出库
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task ApplyStockOutAsync(ApplyStockOutInput input);
        /// <summary>
        /// 申请WMS入库
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task ApplyStockInAsync(ApplyStockInInput input);
        /// <summary>
        /// 通过上层业务条码获取组箱数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<List<GoodsInBox>> GetGoodsListByAPIAsync(GetGoodsListInput input);



    }
}
