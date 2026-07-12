using System.ComponentModel.DataAnnotations;

namespace WarehouseManagement.Cells.Dto
{
    /// <summary>
    /// 按库位编码更新运行状态（Enable / Disable）
    /// </summary>
    public class UpdateCellRunStatusByCodeDto
    {
        /// <summary>库位编号（CellCode）</summary>
        [Required]
        public string CellCode { get; set; }

        /// <summary>运行状态：Enable 或 Disable</summary>
        [Required]
        public string RunStatus { get; set; }
    }
}
