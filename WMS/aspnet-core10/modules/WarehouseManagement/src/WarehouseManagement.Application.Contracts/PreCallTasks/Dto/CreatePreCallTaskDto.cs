using System.ComponentModel.DataAnnotations;

namespace WarehouseManagement.PreCallTasks.Dto
{
    /// <summary>
    /// 创建预叫料任务Dto
    /// </summary>
    public class CreatePreCallTaskDto
    {
        /// <summary>
        /// 批次号
        /// </summary>
        [Required]
        public string BatchNo { get; set; }

        /// <summary>
        /// 供应商物料名称
        /// </summary>
        public string SupplierMaterialName { get; set; }

        /// <summary>
        /// 料号
        /// </summary>
        [Required]
        public string MaterialCode { get; set; }

        /// <summary>
        /// 容器编号
        /// </summary>
        public string ContainerCode { get; set; }

        /// <summary>
        /// 库位
        /// </summary>
        public string CellCode { get; set; }

        /// <summary>
        /// 重量
        /// </summary>
        public decimal Weight { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }
}

