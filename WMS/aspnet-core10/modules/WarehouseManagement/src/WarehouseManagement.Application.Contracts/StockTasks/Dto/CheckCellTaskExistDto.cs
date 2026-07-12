using System.ComponentModel.DataAnnotations;

namespace WarehouseManagement.StockTasks.Dto
{
    /// <summary>
    /// 检查点位是否存在任务-请求DTO
    /// </summary>
    public class CheckCellTaskExistDto
    {
        /// <summary>
        /// 点位编码（库位编码）
        /// </summary>
        [Required(ErrorMessage = "点位编码不能为空")]
        public string CellCode { get; set; }
    }
}

