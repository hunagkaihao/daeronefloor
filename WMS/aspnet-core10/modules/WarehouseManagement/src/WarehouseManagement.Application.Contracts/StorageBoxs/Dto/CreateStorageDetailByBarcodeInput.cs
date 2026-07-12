using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.StorageBoxs.Dto
{
    public class CreateStorageDetailByBarcodeInput
    {
        [Required]
        /// <summary>
        /// 托盘ID
        /// </summary>
        public string StorageBoxBarCode { get; set; }
        [Required]
        /// <summary>
        /// 物料ID
        /// </summary>
        public int GoodsId { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public System.Decimal Quantity { get; set; }
        /// <summary>
        /// 物料批次号
        /// </summary>
        public string GoodsBatchNo { get; set; }
        /// <summary>
        /// 计划明细ID
        /// </summary>
        public int PlanListId { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string GoodsProperty1 { get; set; }
    }
}
