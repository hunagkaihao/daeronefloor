using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using WarehouseManagement.Shelfs.Aggregates;

namespace WarehouseManagement.Shelfs
{
    public interface IShelfDetailRepository : IRepository<ShelfDetail, int>
    {
        Task<ShelfDetail> FindByIdAsync(
    int id,
    bool includeDetails = true,
    CancellationToken cancellationToken = default);

        Task<ShelfDetail> FindByBoxCodeAsync(
            string boxCode,
            bool includeDetails = true,
            CancellationToken cancellationToken = default);
    }
}
