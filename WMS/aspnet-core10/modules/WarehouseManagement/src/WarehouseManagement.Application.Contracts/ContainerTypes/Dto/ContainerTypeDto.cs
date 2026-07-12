using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;
using WarehouseManagement.Goodss;

namespace WarehouseManagement.ContainerTypes.Dto
{
    public class ContainerTypeDto : AuditedEntityDto<int>
    {
        /// <summary>
        /// 容器类型编号
        /// </summary>
        public string CtnrCode { get; set; }
        /// <summary>
        /// 容器类型名称
        /// </summary>
        public string CtnrName { get; set; }
        /// <summary>
        /// 长度（mm）
        /// </summary>
        public int Length { get; set; }
        /// <summary>
        /// 宽度（mm）
        /// </summary>
        public int Width { get; set; }
        /// <summary>
        /// 深度（mm）
        /// </summary>
        public int Depth { get; set; }

    }
}
