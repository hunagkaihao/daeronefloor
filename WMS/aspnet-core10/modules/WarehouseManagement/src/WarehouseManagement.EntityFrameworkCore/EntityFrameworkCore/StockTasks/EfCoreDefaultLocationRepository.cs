using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using WarehouseManagement.StockTasks.Aggregates;
using WarehouseManagement.StockTasks;
using Volo.Abp.EntityFrameworkCore;

namespace WarehouseManagement.EntityFrameworkCore.StockTasks
{
    public class EfCoreDefaultLocationRepository : EfCoreRepository<IWarehouseManagementDbContext, DefaultLocation, int>, IDefaultLocationRepository
    {
        public EfCoreDefaultLocationRepository(IDbContextProvider<IWarehouseManagementDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }
    }
}
