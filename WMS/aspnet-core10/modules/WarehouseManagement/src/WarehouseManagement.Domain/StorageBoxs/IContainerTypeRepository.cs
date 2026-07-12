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
    public interface IContainerTypeRepository : IRepository<ContainerType, int>
    {
        Task<ContainerType> FindByIdAsync(
            int id,
            bool includeDetails = false,
            CancellationToken cancellationToken = default);

        Task<ContainerType> FindByCodeAsync(
            string code,
            bool includeDetails = false,
            CancellationToken cancellationToken = default);

        Task<List<ContainerType>> GetPagingListAsync(
            string filter = null,
            int maxResultCount = 10,
            int skipCount = 0,
            bool includeDetails = false,
            CancellationToken cancellationToken = default);

        Task<long> GetPagingCountAsync(string filter = null,
            CancellationToken cancellationToken = default);
    }
}
