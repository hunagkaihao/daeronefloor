using Lion.AbpPro.Extension.Customs.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace WarehouseManagement.ERPApis.Dto
{
    public class ApplyStockInInput
    {
        /// <summary>
        /// 申请出库物料清单
        /// </summary>
        public List<ApplyStockInGoodsDto> Goodss { get; set; }

    }
    public class ApplyStockInGoodsDto
    {
        /// <summary>
        /// 物料编码
        /// </summary>
        public string GoodsCode { get; set; }

    }
}
