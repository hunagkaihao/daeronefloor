using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WarehouseManagement.StorageBoxs.Dto
{
    public class UpdateStorageBoxDto
    {
        [Required]
        public int Id { get; set; }
        /// <summary>
        /// 托盘、料箱条码
        /// </summary>
        [Required]
        public string StorageBoxBarcode { get; set; }

    }
}
