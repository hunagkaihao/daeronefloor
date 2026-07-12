using Lion.AbpPro.Extension.Customs.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace WarehouseManagement.StorageBoxs.Dto
{
    public class PagingStorageBoxGoodsInput : PagingBase
    {
        public int StorageBoxId { get; set; }
        public string Filter { get; set; }
    }
}
