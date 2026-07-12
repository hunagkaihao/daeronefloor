using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.StorageBoxs.Dto
{
    public class CreateStorageGoodsInput
    {
        [Required]
        /// <summary>
        /// 托盘ID
        /// </summary>
        public int StorageBoxId { get; set; }
        /// <summary>
        /// 物料ID
        /// </summary>
        [Required]
        public int GoodsId { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public System.Decimal Quantity { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string StorageBoxDetailRemark { get; set; }
    }
}
