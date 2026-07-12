using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WarehouseManagement.Shelfs.Dto
{
    public class UpdateShelfDto
    {
        [Required]
        public int Id { get; set; }
        /// <summary>
        /// 料架编码
        /// </summary>
        public string ShelfCode { get; set; }
        /// <summary>
        /// 料架最大层数
        /// </summary>
        public int MaxLayerCount { get; set; }

    }
}
