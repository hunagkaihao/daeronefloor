using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;

namespace WarehouseManagement.StockTasks.Aggregates
{
    public class DefaultLocation : Entity<int>
    {
        public string LocationName { get; set; }
        public string LocationCode { get; set; }
    }
}
