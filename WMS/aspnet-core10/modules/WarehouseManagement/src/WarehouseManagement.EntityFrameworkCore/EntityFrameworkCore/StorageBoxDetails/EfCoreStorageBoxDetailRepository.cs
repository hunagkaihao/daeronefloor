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

namespace WarehouseManagement.EntityFrameworkCore.StorageBoxDetails
{
    public class EfCoreStorageBoxDetailRepository : EfCoreRepository<IWarehouseManagementDbContext, StorageBoxDetail, int>
        , IStorageBoxDetailRepository
    {
        public EfCoreStorageBoxDetailRepository(IDbContextProvider<IWarehouseManagementDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }


        public async Task<List<StorageBoxDetail>> GetAllStorageBoxDetailsAsync(CancellationToken cancellationToken = default)
        {
            return await (await GetDbSetAsync())
                .OrderBy(t => t.CreationTime)
                .ToListAsync(GetCancellationToken(cancellationToken));
        }
        //public override Task<IQueryable<StorageBoxDetail>> GetQueryableAsync()
        //{
        //    return base.GetQueryableAsync();
        //}

    }
}
