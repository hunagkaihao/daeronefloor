using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace WarehouseManagement.StorageBoxs.Dto
{
    public class PagingStorageBoxDetailOutput : EntityDto<int>
    {
        /// <summary>
        /// 托盘ID
        /// </summary>
        public int StorageBoxId { get; set; }
        /// <summary>
        /// 物料ID
        /// </summary>
        public int GoodsId { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public System.Decimal Quantity { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string StorageBoxDetailRemark { get; set; }

    }
}
