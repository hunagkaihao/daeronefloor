namespace WarehouseManagement.StorageBoxs.Dto
{
    /// <summary>
    /// 容器换绑库位-响应DTO
    /// </summary>
    public class RebindStorageBoxCellResultDto
    {
        /// <summary>
        /// 容器编号
        /// </summary>
        public string StorageBoxBarcode { get; set; }

        /// <summary>
        /// 原库位ID
        /// </summary>
        public int OldCellId { get; set; }

        /// <summary>
        /// 原库位编码
        /// </summary>
        public string OldCellCode { get; set; }

        /// <summary>
        /// 原库位名称
        /// </summary>
        public string OldCellName { get; set; }

        /// <summary>
        /// 新库位ID
        /// </summary>
        public int NewCellId { get; set; }

        /// <summary>
        /// 新库位编码
        /// </summary>
        public string NewCellCode { get; set; }

        /// <summary>
        /// 新库位名称
        /// </summary>
        public string NewCellName { get; set; }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// 消息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// RCS解绑结果
        /// </summary>
        public string RcsUnbindResult { get; set; }

        /// <summary>
        /// RCS绑定结果
        /// </summary>
        public string RcsBindResult { get; set; }
    }
}

