using Lion.AbpPro.Extension.Customs.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace WarehouseManagement.ERPApis.Dto
{
    public class GetWMSStocksInput
    {
        /// <summary>
        /// 查询物料清单
        /// </summary>
        public List<WMSGoodsDto> WMSGoodss { get; set; }

    }
    public class WMSGoodsDto
    {
        /// <summary>
        /// 物料编码
        /// </summary>
        public string GoodsCode { get; set; }
        ///// <summary>
        ///// 检前流转单号
        ///// </summary>
        //public string TestAfterOrderNO { get; set; }
    }
}
