using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WarehouseManagement.Shelfs.Dto
{
    public class ShelfBindCellDto
    {
        /// <summary>
        /// 托盘、料箱条码
        /// </summary>
        [Required]
        public string CellCode { get; set; }
        /// <summary>
        /// 料架最大层数
        /// </summary>
        public int ShelfId { get; set; }
        public string ShelfCode { get; set; }

    }
}
