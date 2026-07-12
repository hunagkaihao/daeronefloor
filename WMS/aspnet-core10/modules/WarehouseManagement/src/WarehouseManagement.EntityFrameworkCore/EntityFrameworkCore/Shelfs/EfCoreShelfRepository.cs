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
    public class EfCoreShelfRepository : EfCoreRepository<IWarehouseManagementDbContext, Shelf, int>, IShelfRepository
    {
        public EfCoreShelfRepository(IDbContextProvider<IWarehouseManagementDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }
        public async Task<List<Shelf>> GetPagingListAsync(string filter = null, int maxResultCount = 10, int skipCount = 0, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            return await (await GetDbSetAsync())
                .IncludeDetails(includeDetails)
                .WhereIf(!filter.IsNullOrWhiteSpace(),
                    e => (e.ShelfCode.Contains(filter)))
                .OrderByDescending(e => e.CreationTime)
                .PageBy(skipCount, maxResultCount)
                .ToListAsync(GetCancellationToken(cancellationToken));
        }

        public async Task<long> GetPagingCountAsync(string filter = null, CancellationToken cancellationToken = default)
        {
            return await (await GetDbSetAsync())
                .WhereIf(!filter.IsNullOrWhiteSpace(),
                    e => (e.ShelfCode.Contains(filter)))
                .CountAsync(cancellationToken: cancellationToken);
        }
        public async Task<long> GetCountAsync(string filter = null, CancellationToken cancellationToken = default)
        {
            return await (await GetDbSetAsync())
                .WhereIf(!filter.IsNullOrWhiteSpace(), x => x.ShelfCode.Contains(filter))
                .LongCountAsync(GetCancellationToken(cancellationToken));
        }

        public async Task<Shelf> FindByIdAsync(int id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            return await(await GetDbSetAsync())
                .IncludeDetails(includeDetails)//包含明细
                .OrderBy(t => t.CreationTime)
                .FirstOrDefaultAsync(t => t.Id == id, GetCancellationToken(cancellationToken));
        }

        public async Task<Shelf> FindByBarcodeAsync(string shelfCode, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            return await(await GetDbSetAsync())
                .IncludeDetails(includeDetails)//包含明细
                .OrderBy(t => t.CreationTime)
                .FirstOrDefaultAsync(t => t.ShelfCode == shelfCode, GetCancellationToken(cancellationToken));
        }
        public async Task<List<Shelf>> FindByCellCodesAsync(string cellCodes, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            return await (await GetDbSetAsync())
                .IncludeDetails(includeDetails)
                //.WhereIf(!cellCodes.IsNullOrWhiteSpace(),
                //    e => (cellCodes.Contains(e.Position.IsNullOrWhiteSpace() ? "NULL" : e.Position)))
                .WhereIf(!cellCodes.IsNullOrWhiteSpace(),
                    e => (cellCodes.Contains(e.Position)))
                .OrderByDescending(e => e.CreationTime)
                .ToListAsync(GetCancellationToken(cancellationToken));
        }
        
    }
}
