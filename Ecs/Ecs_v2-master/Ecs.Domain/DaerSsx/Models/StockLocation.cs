using System;
using System.ComponentModel.DataAnnotations;

namespace Ecs.Domain.DaerSsx.Models
{
    /// <summary>
    /// 库位表
    /// </summary>
    public class StockLocation
    {
        [Key]
        public int Id { get; set; }
        
        /// <summary>
        /// 库位编号
        /// </summary>
        public string LocationCode { get; set; } = string.Empty;
        
        /// <summary>
        /// 库位状态：NoHave-空闲，Have-有货
        /// </summary>
        public string LocationStatus { get; set; } = "NoHave";
        
        /// <summary>
        /// 运行状态：select-选中，enable-启用
        /// </summary>
        public string RunStatus { get; set; } = "enable";
        
        /// <summary>
        /// 备注
        /// </summary>
        public string? Remark { get; set; }
        
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? UpdatedAt { get; set; }
    }
}

