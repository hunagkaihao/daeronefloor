using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WarehouseManagement.Shelfs.Dto
{
    public class CreateShelfDetailInput
    {

        [Required]
        public int ShelfId { get; set; }
        /// <summary>
        /// 料箱ID
        /// </summary>
        public int? StotageBoxId { get; set; }
        /// <summary>
        /// 料箱条码
        /// </summary>
        public string StorageBoxBarcode { get; set; }
        /// <summary>
        /// 料箱所在层
        /// </summary>
        public int LayerNo { get; set; }

    }
}
