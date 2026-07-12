using System;
using System.Text.Json.Serialization;

namespace Ecs.Domain.DaerSsx.Models
{
    /// <summary>分页查询 PuAsnListDetails的请求体（JSON）；模糊条件可省略或置 null。</summary>
    public class PuAsnListDetailsPageQuery
    {
        /// <summary>页码，从 1 开始。</summary>
        [JsonPropertyName("pageIndex")]
        public int PageIndex { get; set; } = 1;

        /// <summary>每页条数，最大 200。</summary>
        [JsonPropertyName("pageSize")]
        public int PageSize { get; set; } = 10;

        [JsonPropertyName("ccode")]
        public string? Ccode { get; set; }

        [JsonPropertyName("cOrderCode")]
        public string? COrderCode { get; set; }

        [JsonPropertyName("cInvCode")]
        public string? CInvCode { get; set; }

        [JsonPropertyName("cInvName")]
        public string? CInvName { get; set; }

        [JsonPropertyName("cBatch")]
        public string? CBatch { get; set; }

        [JsonPropertyName("status")]
        public string? Status { get; set; }

        /// <summary>按创建时间筛选：大于等于该时刻（含）。ISO 8601，如 2026-04-14T00:00:00Z</summary>
        [JsonPropertyName("startTime")]
        public DateTime? StartTime { get; set; }

        /// <summary>按创建时间筛选：小于等于该时刻（含）。</summary>
        [JsonPropertyName("endTime")]
        public DateTime? EndTime { get; set; }
    }
}
