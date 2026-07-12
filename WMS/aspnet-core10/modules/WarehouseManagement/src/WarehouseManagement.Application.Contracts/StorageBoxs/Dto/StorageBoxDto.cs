using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace WarehouseManagement.StorageBoxs.Dto
{
    public class StorageBoxDto : AuditedEntityDto<int>
    {
        /// <summary>
        /// 托盘、料箱条码
        /// </summary>
        public string StorageBoxBarcode { get; set; }
        public int CellId { get; set; }
        public string CellCode { get; set; }

    }
}
