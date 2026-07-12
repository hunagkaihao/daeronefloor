using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using WarehouseManagement.StockTasks.Aggregates;

namespace WarehouseManagement.StockTasks
{
    public interface IYyPushRepository : IRepository<YyPush, int>
    {

    }
}
