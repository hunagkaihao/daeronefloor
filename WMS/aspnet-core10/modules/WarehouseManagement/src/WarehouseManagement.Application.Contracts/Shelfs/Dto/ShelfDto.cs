using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;
using WarehouseManagement.Goodss;

namespace WarehouseManagement.Shelfs.Dto
{
    public class ShelfDto : AuditedEntityDto<int>
    {
        /// <summary>
        /// 料架编码
        /// </summary>
        public string ShelfCode { get; set; }
        /// <summary>
        /// 料架最大层数
        /// </summary>
        public int MaxLayerCount { get; set; }
        /// <summary>
        /// 所在位置
        /// </summary>
        public string Position { get; set; }
        public ShelfStatus ShelfStatus { get; set; }
        /// <summary>
        /// 检验科室
        /// </summary>
        public InstrumentType? InstrumentType { get; set; }

        public AreaType AreaType { get; set; }
        /// <summary>
        /// 最小检测时间
        /// </summary>
        public DateTime? MinTestDate { get; set; }
        /// <summary>
        /// 最大检测时间
        /// </summary>

        public DateTime? MaxTestDate { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string ShelfRemark { get; set; }

    }
}
