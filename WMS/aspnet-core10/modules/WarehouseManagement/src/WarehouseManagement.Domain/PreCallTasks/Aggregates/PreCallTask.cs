using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Domain.Entities.Auditing;
using WarehouseManagement.PreCallTasks;

namespace WarehouseManagement.PreCallTasks.Aggregates
{
    /// <summary>
    /// 预叫料任务
    /// </summary>
    public class PreCallTask : AuditedEntity<int>
    {
        /// <summary>
        /// 批次号
        /// </summary>
        [Required]
        [StringLength(100)]
        public string BatchNo { get; set; }

        /// <summary>
        /// 供应商物料名称
        /// </summary>
        [StringLength(200)]
        public string SupplierMaterialName { get; set; }

        /// <summary>
        /// 料号
        /// </summary>
        [Required]
        [StringLength(100)]
        public string MaterialCode { get; set; }

        /// <summary>
        /// 容器编号
        /// </summary>
        [StringLength(100)]
        public string ContainerCode { get; set; }

        /// <summary>
        /// 库位
        /// </summary>
        [StringLength(100)]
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
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [StringLength(500)]
        public string Remark { get; set; }

        private PreCallTask()
        {
        }

        public PreCallTask(string batchNo, string supplierMaterialName, string materialCode, 
            string containerCode, string cellCode, decimal weight, string remark = null)
        {
            BatchNo = batchNo;
            SupplierMaterialName = supplierMaterialName;
            MaterialCode = materialCode;
            ContainerCode = containerCode;
            CellCode = cellCode;
            Weight = weight;
            TaskStatus = PreCallTaskStatus.WaitingExecute;
            Remark = remark;
        }

        /// <summary>
        /// 设置为执行中
        /// </summary>
        public void SetAsExecuting()
        {
            TaskStatus = PreCallTaskStatus.Executing;
        }

        /// <summary>
        /// 设置为已完成
        /// </summary>
        public void SetAsCompleted()
        {
            TaskStatus = PreCallTaskStatus.Completed;
        }

        /// <summary>
        /// 更新任务信息
        /// </summary>
        public void Update(string batchNo, string supplierMaterialName, string materialCode,
            string containerCode, string cellCode, decimal weight, string remark = null)
        {
            BatchNo = batchNo;
            SupplierMaterialName = supplierMaterialName;
            MaterialCode = materialCode;
            ContainerCode = containerCode;
            CellCode = cellCode;
            Weight = weight;
            Remark = remark;
        }
    }
}

