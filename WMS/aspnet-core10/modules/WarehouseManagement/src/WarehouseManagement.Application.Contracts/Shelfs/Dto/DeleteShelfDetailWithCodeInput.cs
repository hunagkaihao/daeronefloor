using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;
using WarehouseManagement.Goodss;

namespace WarehouseManagement.Shelfs.Dto
{
    public class DeleteShelfDetailWithCodeInput 
    {
        /// <summary>
        /// 料架编码
        /// </summary>
        public int ShelfId { get; set; }
        /// <summary>
        /// 料箱编码
        /// </summary>
        public string BoxCode { get; set; }

    }
}
