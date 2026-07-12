using Lion.AbpPro.Extension.Customs.Dtos;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WarehouseManagement.ERPApis.Dto
{
    public class GetWMSStocksOutput
    {
        /// <summary>
        /// 查询物料清单
        /// </summary>
        public List<WMSGoodsOutDto> WMSGoodss { get; set; }

    }
    public class WMSGoodsOutDto
    {
        /// <summary>
        /// 物料编码
        /// </summary>
        [Required]
        public string GoodsCode { get; set; }
        /// <summary>
        /// 物料名称
        /// </summary>
        public string GoodsName { get; set; }
        /// <summary>
        /// 物料批次号
        /// </summary>
        public string GoodsBatchNo { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public decimal Quantity { get; set; }
        /// <summary>
        /// 料箱编码
        /// </summary>
        public string BoxCode { get; set; }
        /// <summary>
        /// 库位编码
        /// </summary>
        public string CellCode { get; set; }
        /// <summary>
        /// 仓库编码
        /// </summary>
        public string WareHouse { get; set; }
    }
}
