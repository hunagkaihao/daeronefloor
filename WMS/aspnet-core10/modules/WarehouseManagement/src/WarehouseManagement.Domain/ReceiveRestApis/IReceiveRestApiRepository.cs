using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace WarehouseManagement.ReceiveRestApis
{
    public interface IReceiveRestApiRepository : IRepository<ReceiveRestApi, Guid>
    {
        Task<ReceiveRestApi> FindByIdAsync(
            Guid id,
            bool includeDetails = false,
            CancellationToken cancellationToken = default);


        Task<List<ReceiveRestApi>> GetPagingListAsync(
            string filter = null,
            int maxResultCount = 10,
            int skipCount = 0,
            bool includeDetails = false,
            CancellationToken cancellationToken = default);

        Task<long> GetPagingCountAsync(string filter = null,
            CancellationToken cancellationToken = default);
    }
}
