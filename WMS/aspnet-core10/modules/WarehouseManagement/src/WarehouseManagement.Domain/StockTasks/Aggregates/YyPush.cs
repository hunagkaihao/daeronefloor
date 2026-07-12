using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;
using Volo.Abp.MultiTenancy;

namespace WarehouseManagement.StockTasks.Aggregates
{
    public class YyPush : Entity<int>
    {
        public string Parameters { get; set; }
        public string ReturnValue { get; set; }

        public string Succeed { get; set; }

        public string PushTime { get; set; }

        //public Guid? TenantId => throw new NotImplementedException();
    }
}
