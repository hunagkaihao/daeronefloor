namespace WarehouseManagement.StorageBoxs.Dto
{
    /// <summary>
    /// 容器解绑库位-响应DTO
    /// </summary>
    public class UnbindStorageBoxCellResultDto
    {
        public string StorageBoxBarcode { get; set; }

        public int OldCellId { get; set; }

        public string OldCellCode { get; set; }

        public string OldCellName { get; set; }

        public bool Success { get; set; }

        public string Message { get; set; }

        public string RcsUnbindResult { get; set; }
    }
}
