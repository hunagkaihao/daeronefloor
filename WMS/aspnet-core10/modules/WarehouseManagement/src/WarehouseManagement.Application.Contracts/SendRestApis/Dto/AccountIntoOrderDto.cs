using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace WarehouseManagement.SendRestApis.Dto
{
    public class AccountIntoOrderDto
    {
        /// <summary>
        /// 唯一性，iWMS 的转储单编号+项目号
        /// </summary>
        [Required]
        public string Id { get; set; }
        /// <summary>
        /// 单据类型（PK 主键）
        /// </summary>
        [Required]
        public string OrderType { get; set; }
        /// <summary>
        /// 单据编号（PK 主键）
        /// </summary>
        [Required]
        public string OrderNum { get; set; }
        /// <summary>
        /// 单据项目（PK 主键）
        /// </summary>
        [Required]
        public string OrderItem { get; set; }
        /// <summary>
        /// 单据子项（PK 主键，默认为 0，备用字段）
        /// </summary>
        public string OrderKeyThird { get; set; }
        /// <summary>
        /// 物料数量
        /// </summary>
        [Required]
        public double MatQty { get; set; }
        /// <summary>
        /// 容器号/托盘号/跟踪号/LPN
        /// </summary>
        public string TraceCode { get; set; }
        /// <summary>
        /// 仓位号
        /// </summary>
        public string BinCode { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }


    }
}
