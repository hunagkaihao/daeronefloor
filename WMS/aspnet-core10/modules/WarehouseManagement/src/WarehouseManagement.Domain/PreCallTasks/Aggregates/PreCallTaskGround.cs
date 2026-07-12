using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Domain.Entities.Auditing;
using WarehouseManagement.PreCallTasks;

namespace WarehouseManagement.PreCallTasks.Aggregates
{
    /// <summary>
    /// 地面缓存位预叫料任务（表 precalltaskground，结构与 PreCallTask 一致）
    /// </summary>
    public class PreCallTaskGround : AuditedEntity<int>
    {
        [Required]
        [StringLength(100)]
        public string BatchNo { get; set; }

        [StringLength(200)]
        public string SupplierMaterialName { get; set; }

        [Required]
        [StringLength(100)]
        public string MaterialCode { get; set; }

        [StringLength(100)]
        public string ContainerCode { get; set; }

        [StringLength(100)]
        public string CellCode { get; set; }

        public decimal Weight { get; set; }

        public PreCallTaskStatus TaskStatus { get; set; }

        public Guid? TenantId { get; set; }

        [StringLength(500)]
        public string Remark { get; set; }

        private PreCallTaskGround()
        {
        }

        public PreCallTaskGround(string batchNo, string supplierMaterialName, string materialCode,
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

        public void SetAsExecuting()
        {
            TaskStatus = PreCallTaskStatus.Executing;
        }

        public void SetAsCompleted()
        {
            TaskStatus = PreCallTaskStatus.Completed;
        }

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
