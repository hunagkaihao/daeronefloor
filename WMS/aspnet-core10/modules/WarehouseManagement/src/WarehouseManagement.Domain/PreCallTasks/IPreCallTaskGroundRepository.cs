using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using WarehouseManagement.PreCallTasks.Aggregates;

namespace WarehouseManagement.PreCallTasks
{
    public interface IPreCallTaskGroundRepository : IRepository<PreCallTaskGround, int>
    {
        Task<PreCallTaskGround> FindByBatchNoAsync(string batchNo, CancellationToken cancellationToken = default);

        Task<PreCallTaskGround> FindByContainerCodeAsync(string containerCode, CancellationToken cancellationToken = default);

        Task<List<PreCallTaskGround>> GetListByStatusAsync(PreCallTaskStatus status, CancellationToken cancellationToken = default);

        Task<PreCallTaskGround> FindUncompletedByMaterialAndContainerAsync(string materialCode, string containerCode, CancellationToken cancellationToken = default);

        Task<PreCallTaskGround> FindUncompletedByBatchNoAndMaterialAndContainerAsync(string batchNo, string materialCode, string containerCode, CancellationToken cancellationToken = default);
    }
}
