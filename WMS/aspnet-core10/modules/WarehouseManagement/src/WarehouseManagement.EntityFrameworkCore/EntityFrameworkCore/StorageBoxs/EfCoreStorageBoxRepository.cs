using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using WarehouseManagement.StorageBoxs;
using WarehouseManagement.StorageBoxs.Aggregates;

namespace WarehouseManagement.EntityFrameworkCore.StorageBoxs
{
    public class EfCoreStorageBoxRepository : EfCoreRepository<IWarehouseManagementDbContext, StorageBox, int>, IStorageBoxRepository
    {
        public EfCoreStorageBoxRepository(IDbContextProvider<IWarehouseManagementDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }

        /// <summary>将跟踪中的料箱纳入更新，由 ABP 使用原并发版本检查并生成新版本。</summary>
        public async Task SaveConveyorStockInVersionAsync(StorageBox storageBox, CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();
            dbContext.Entry(storageBox).Property(box => box.ConcurrencyStamp).IsModified = true;
            await dbContext.SaveChangesAsync(GetCancellationToken(cancellationToken));
        }

        public async Task<List<StorageBox>> GetPagingListAsync(string filter = null, int maxResultCount = 10, int skipCount = 0, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            return await (await GetDbSetAsync())
                .IncludeDetails(includeDetails)
                .WhereIf(!filter.IsNullOrWhiteSpace(),
                    e => (e.StorageBoxBarcode.Contains(filter)))
                .OrderByDescending(e => e.CreationTime)
                .PageBy(skipCount, maxResultCount)
                .ToListAsync(GetCancellationToken(cancellationToken));
        }

        public async Task<long> GetPagingCountAsync(string filter = null, CancellationToken cancellationToken = default)
        {
            return await (await GetDbSetAsync())
                .WhereIf(!filter.IsNullOrWhiteSpace(),
                    e => (e.StorageBoxBarcode.Contains(filter)))
                .CountAsync(cancellationToken: cancellationToken);
        }
        public async Task<long> GetCountAsync(string filter = null, CancellationToken cancellationToken = default)
        {
            return await (await GetDbSetAsync())
                .WhereIf(!filter.IsNullOrWhiteSpace(), x => x.StorageBoxBarcode.Contains(filter))
                .LongCountAsync(GetCancellationToken(cancellationToken));
        }

        public async Task<StorageBox> FindByIdAsync(int id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            return await(await GetDbSetAsync())
                .IncludeDetails(includeDetails)//包含明细
                .OrderBy(t => t.CreationTime)
                .FirstOrDefaultAsync(t => t.Id == id, GetCancellationToken(cancellationToken));
        }
        public async Task<StorageBox> FindByCellIdAsync(int cellId, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            return await (await GetDbSetAsync())
                .IncludeDetails(includeDetails)//包含明细
                .OrderBy(t => t.CreationTime)
                .FirstOrDefaultAsync(t => t.CellId == cellId, GetCancellationToken(cancellationToken));
        }

        public async Task<StorageBox> FindByBarcodeAsync(string storageBoxBarcode, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            return await(await GetDbSetAsync())
                .IncludeDetails(includeDetails)//包含明细
                .OrderBy(t => t.CreationTime)
                .FirstOrDefaultAsync(t => t.StorageBoxBarcode == storageBoxBarcode, GetCancellationToken(cancellationToken));
        }




    }
}
