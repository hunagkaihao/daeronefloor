using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace WarehouseManagement.StorageBoxs.Dto
{
    public class PagingStorageBoxOutput : EntityDto<int>
    {
        /// <summary>
        /// 托盘、料箱条码
        /// </summary>
        public string StorageBoxBarcode { get; set; }

    }
}
