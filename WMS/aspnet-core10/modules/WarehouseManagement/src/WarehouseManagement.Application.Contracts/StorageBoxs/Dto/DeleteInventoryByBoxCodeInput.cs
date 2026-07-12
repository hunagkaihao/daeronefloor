using System.ComponentModel.DataAnnotations;

namespace WarehouseManagement.StorageBoxs.Dto
{
    /// <summary>
    /// 按容器编号删除库存（清空组盘明细与绑定物料，不删除容器本身）
    /// </summary>
    public class DeleteInventoryByBoxCodeInput
    {
        /// <summary>
        /// 容器编号（料箱/托盘条码）
        /// </summary>
        [Required]
        public string StorageBoxBarcode { get; set; }

        /// <summary>
        /// 删除原因（写入日志）
        /// </summary>
        [Required]
        public string DeleteReason { get; set; }
    }
}
