using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace WarehouseManagement.Shelfs.Dto
{
    public class ShelfDetailDto : AuditedEntityDto<int>
    {
        /// <summary>
        /// 料架ID
        /// </summary>
        public int ShelfId { get; set; }
        /// <summary>
        /// 料箱ID
        /// </summary>
        public int StotageBoxId { get; set; }
        /// <summary>
        /// 料箱条码
        /// </summary>
        public string StorageBoxBarcode { get; set; }
        /// <summary>
        /// 料箱所在层
        /// </summary>
        public int LayerNo { get; set; }
        public DateTime? TestDate { get; set; }

    }
}
