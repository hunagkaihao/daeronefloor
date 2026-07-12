using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;
using WarehouseManagement.Goodss;

namespace WarehouseManagement.Shelfs.Dto
{
    public class DeleteShelfDetailInput 
    {
        /// <summary>
        /// 料架编码
        /// </summary>
        public int ShelfId { get; set; }
        /// <summary>
        /// 料架最大层数
        /// </summary>
        public int ShelfDetailId { get; set; }

    }
}
