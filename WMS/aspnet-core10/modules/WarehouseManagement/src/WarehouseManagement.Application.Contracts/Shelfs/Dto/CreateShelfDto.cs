using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WarehouseManagement.Shelfs.Dto
{
    public class CreateShelfDto
    {
        /// <summary>
        /// 托盘、料箱条码
        /// </summary>
        [Required]
        public string ShelfCode { get; set; }
        /// <summary>
        /// 料架最大层数
        /// </summary>
        public int MaxLayerCount { get; set; }

    }
}
