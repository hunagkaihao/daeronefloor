using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace WarehouseManagement.StorageBoxs.Dto
{
    public class PickAssignInputDto
    {
        /// <summary>
        /// 物料ID
        /// </summary>
        public int GoodsId { get; set; }
        /// <summary>
        /// 请求出库数量
        /// </summary>
        public decimal RequestQty { get; set; }

    }
}
