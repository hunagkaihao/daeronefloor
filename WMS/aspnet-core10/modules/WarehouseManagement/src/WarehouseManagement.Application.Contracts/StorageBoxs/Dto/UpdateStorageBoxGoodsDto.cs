using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WarehouseManagement.StorageBoxs.Dto
{
    public class UpdateStorageBoxGoodsDto
    {

        /// <summary>
        /// 托盘ID
        /// </summary>
        [Required]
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
