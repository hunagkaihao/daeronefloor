using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Validation;

namespace WarehouseManagement.IOControls
{
    public class IOControlApply : CreationAuditedEntity<int>
    {
        private IOControlApply()
        {


        }
        public int ControlId { get; set; }
        public string ControlApplyType { get; set; }
        public string WarehouseCode { get; set; }
        public string DeviceCode { get; set; }
        public string StockBarcode { get; set; }
        public ControlApplyStatus ApplyTaskStatus { get; set; }
        public string ControlApplyError { get; set; }
        public string CreateTime { get; set; }
        public string ControlApplyPara01 { get; set; }
        public string ControlApplyPara02 { get; set; }
        public string ControlApplyRemark { get; set; }
    }
}
