using System;
using System.ComponentModel.DataAnnotations;

namespace Ecs.Domain.DaerSsx.Models
{
    /// <summary>ASN 明细业务状态（写入数据库的取值须与之一致）。</summary>
    public static class PuAsnListDetailStatus
    {
        public const string Created = "创建";
        public const string InStock = "入库中";
        public const string Completed = "已完成";
    }

    /// <summary>
    /// ERP 采购 ASN 明细（同步时落库；OverQuantity 由业务后续更新）。
    /// </summary>
    public class PuAsnListDetail
    {
        [Key]
        public int Id { get; set; }

        public string Ccode { get; set; } = string.Empty;
        public string? COrderCode { get; set; }
        public string? CInvName { get; set; }
        public string? CInvCode { get; set; }
        public string? CBatch { get; set; }
        public decimal? IpoQuantity { get; set; }

        /// <summary>后续业务填写的数量，新建时为 null。</summary>
        public decimal? OverQuantity { get; set; }

        /// <summary>创建 | 入库中 | 已完成</summary>
        public string Status { get; set; } = PuAsnListDetailStatus.Created;

        /// <summary>本系统写入时间（UTC）。</summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
