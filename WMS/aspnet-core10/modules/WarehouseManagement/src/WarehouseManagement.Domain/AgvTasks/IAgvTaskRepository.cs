using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using WarehouseManagement.AgvTasks.Aggregates;

namespace WarehouseManagement.AgvTasks
{
    public interface IAgvTaskRepository : IRepository<AgvTask, int>
    {
        Task<AgvTask> FindByIdAsync(
            int id,
            bool includeDetails = true,
            CancellationToken cancellationToken = default);
        Task<AgvTask> FindByReqCodeAsync(
    string reqCode,
    bool includeDetails = true,
    CancellationToken cancellationToken = default);
        Task<AgvTask> FindByTaskCodeAsync(
            string taskCode,
            bool includeDetails = true,
            CancellationToken cancellationToken = default);

        Task<List<AgvTask>> GetPagingListAsync(
            string filter = null,
            int maxResultCount = 10,
            int skipCount = 0,
            bool includeDetails = false,
            CancellationToken cancellationToken = default);

        Task<long> GetPagingCountAsync(string filter = null,
            CancellationToken cancellationToken = default);

        Task<AgvTask> FindByStockTaskIdAsync(
    int stockTaskId,
    bool includeDetails = true,
    CancellationToken cancellationToken = default);
    }
}
