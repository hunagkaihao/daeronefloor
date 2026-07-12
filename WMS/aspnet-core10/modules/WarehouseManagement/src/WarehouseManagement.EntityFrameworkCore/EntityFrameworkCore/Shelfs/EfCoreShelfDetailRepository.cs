using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using WarehouseManagement.Shelfs;
using WarehouseManagement.Shelfs.Aggregates;

namespace WarehouseManagement.EntityFrameworkCore.Shelfs
{
    public class EfCoreShelfDetailRepository : EfCoreRepository<IWarehouseManagementDbContext, ShelfDetail, int>, IShelfDetailRepository
    {
        public EfCoreShelfDetailRepository(IDbContextProvider<IWarehouseManagementDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }

        public async Task<ShelfDetail> FindByBoxCodeAsync(string boxCode, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            return await (await GetDbSetAsync())
            .OrderBy(t => t.CreationTime)
            .FirstOrDefaultAsync(t => t.StorageBoxBarcode== boxCode, GetCancellationToken(cancellationToken));
        }

        public async Task<ShelfDetail> FindByIdAsync(int id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            return await (await GetDbSetAsync())
            .OrderBy(t => t.CreationTime)
            .FirstOrDefaultAsync(t => t.Id == id, GetCancellationToken(cancellationToken));
        }
    }
}
