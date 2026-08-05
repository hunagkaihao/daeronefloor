using System;
using System.ComponentModel.DataAnnotations;

namespace Ecs.Domain.DaerSsx.Models
{
    /// <summary>
    /// 任务表
    /// </summary>
    public class LocationTask
    {
        [Key]
        public int Id { get; set; }
        
        /// <summary>
        /// 任务编号
        /// </summary>
        public string TaskCode { get; set; } = string.Empty;
        
        /// <summary>
        /// A点
        /// </summary>
        public string? PointA { get; set; }
        
        /// <summary>
        /// D点
        /// </summary>
        public string? PointD { get; set; }
        
        /// <summary>
        /// 任务状态：执行中，已完成， 已取消
        /// </summary>
        public string TaskStatus { get; set; } = "执行中";
        
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? UpdatedAt { get; set; }
        
        /// <summary>
        /// 完成时间
        /// </summary>
        public DateTime? CompletedAt { get; set; }
    }
}

