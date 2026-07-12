using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace WarehouseManagement.TestSites
{
    public interface ITestSiteRepository : IRepository<TestSite, int>
    {
        Task<TestSite> FindByIdAsync(
            int id,
            bool includeDetails = true,
            CancellationToken cancellationToken = default);
        Task<TestSite> FindByNameAsync(
    string testSiteName,
    bool includeDetails = true,
    CancellationToken cancellationToken = default);

        Task<List<TestSite>> GetPagingListAsync(
            string filter = null,
            int maxResultCount = 10,
            int skipCount = 0,
            bool includeDetails = false,
            CancellationToken cancellationToken = default);

        Task<long> GetPagingCountAsync(string filter = null,
            CancellationToken cancellationToken = default);
    }
}
