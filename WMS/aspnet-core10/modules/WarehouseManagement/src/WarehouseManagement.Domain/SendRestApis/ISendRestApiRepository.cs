using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace WarehouseManagement.SendRestApis
{
    public interface ISendRestApiRepository : IRepository<SendRestApi, int>
    {
        Task<SendRestApi> FindByIdAsync(
            int id,
            bool includeDetails = false,
            CancellationToken cancellationToken = default);


        Task<List<SendRestApi>> GetPagingListAsync(
            string filter = null,
            int maxResultCount = 10,
            int skipCount = 0,
            bool includeDetails = false,
            CancellationToken cancellationToken = default);

        Task<long> GetPagingCountAsync(string filter = null,
            CancellationToken cancellationToken = default);
    }
}
