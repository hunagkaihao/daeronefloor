using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using WarehouseManagement.StorageBoxs.Aggregates;

namespace WarehouseManagement.StorageBoxs
{
    public interface IStorageBoxRepository : IRepository<StorageBox, int>
    {
        Task<StorageBox> FindByIdAsync(
            int id,
            bool includeDetails = true,
            CancellationToken cancellationToken = default);

        Task<StorageBox> FindByBarcodeAsync(
            string name,
            bool includeDetails = true,
            CancellationToken cancellationToken = default);

        Task<StorageBox> FindByCellIdAsync(
    int cellId,
    bool includeDetails = true,
    CancellationToken cancellationToken = default);

        Task<List<StorageBox>> GetPagingListAsync(
            string filter = null,
            int maxResultCount = 10,
            int skipCount = 0,
            bool includeDetails = false,
            CancellationToken cancellationToken = default);

        Task<long> GetPagingCountAsync(string filter = null,
            CancellationToken cancellationToken = default);
    }
}
