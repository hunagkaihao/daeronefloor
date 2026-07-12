namespace Ecs.Domain.Models
{
    public class Goods
    {
        public int goodsId { get; set; }
        public string? goodsCode { get; set; }
        public string? goodsName { get; set; }
        public string? goodsSpec { get; set; }
        public string? goodsUnits { get; set; }
        public decimal? quantity { get; set; }
        public string? goodsBatchNo { get; set; }
        public int planListId { get; set; }
        public string? goodsProperty1 { get; set; }
        public string? goodsProperty2 { get; set; }
        public int goodsNumber { get; set; }
        public string? processStatus { get; set; }
        public string? materialstatus { get; set; }
        public string? goodsConstProperty1 { get; set; }
    }
} 