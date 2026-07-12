using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace WarehouseManagement.Shelfs.Dto
{
    public class PagingShelfOutput : EntityDto<int>
    {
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
