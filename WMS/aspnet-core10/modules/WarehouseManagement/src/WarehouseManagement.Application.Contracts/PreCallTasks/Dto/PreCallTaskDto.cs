using System;
using Volo.Abp.Application.Dtos;
using WarehouseManagement.PreCallTasks;

namespace WarehouseManagement.PreCallTasks.Dto
{
    /// <summary>
    /// 预叫料任务Dto
    /// </summary>
    public class PreCallTaskDto : AuditedEntityDto<int>
    {
        /// <summary>
        /// 批次号
        /// </summary>
        public string BatchNo { get; set; }

        /// <summary>
        /// 供应商物料名称
        /// </summary>
        public string SupplierMaterialName { get; set; }

        /// <summary>
        /// 料号
        /// </summary>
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
        /// 任务状态
        /// </summary>
        public PreCallTaskStatus TaskStatus { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }
}

