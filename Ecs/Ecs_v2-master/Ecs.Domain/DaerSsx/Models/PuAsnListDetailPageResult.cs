using System.Collections.Generic;

namespace Ecs.Domain.DaerSsx.Models
{
    /// <summary>分页查询 PuAsnListDetails 的返回结果。</summary>
    public class PuAsnListDetailPageResult
    {
        public List<PuAsnListDetail> Items { get; set; } = new List<PuAsnListDetail>();
        public int TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }
}
