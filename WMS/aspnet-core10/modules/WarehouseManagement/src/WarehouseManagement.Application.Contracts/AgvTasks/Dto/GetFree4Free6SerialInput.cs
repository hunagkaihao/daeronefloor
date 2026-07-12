namespace WarehouseManagement.AgvTasks.Dto
{
    /// <summary>
    /// 查询 U8 Storage/Get 所需参数（与远端 Header 一致）
    /// </summary>
    public class GetFree4Free6SerialInput
    {
        /// <summary>仓库编码 cWhCode</summary>
        public string CWhCode { get; set; }

        /// <summary>存货编码 cinvCode</summary>
        public string CinvCode { get; set; }

        /// <summary>批次号前 6 位 cBatch</summary>
        public string CBatch { get; set; }

        /// <summary>供应商 suppliers</summary>
        public string Suppliers { get; set; }
    }
}
