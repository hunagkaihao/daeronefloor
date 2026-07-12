using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using WarehouseManagement.PreCallTasks;
using WarehouseManagement.PreCallTasks.Aggregates;

namespace WarehouseManagement.EntityFrameworkCore.PreCallTasks
{
    public class EfCorePreCallTaskGroundRepository : EfCoreRepository<IWarehouseManagementDbContext, PreCallTaskGround, int>,
        IPreCallTaskGroundRepository
    {
        public EfCorePreCallTaskGroundRepository(IDbContextProvider<IWarehouseManagementDbContext> dbContextProvider)
            : base(dbContextProvider)
        {
        }

        public async Task<PreCallTaskGround> FindByBatchNoAsync(string batchNo, CancellationToken cancellationToken = default)
        {
            return await (await GetDbSetAsync())
                .FirstOrDefaultAsync(x => x.BatchNo == batchNo, GetCancellationToken(cancellationToken));
        }

        public async Task<PreCallTaskGround> FindByContainerCodeAsync(string containerCode, CancellationToken cancellationToken = default)
        {
            return await (await GetDbSetAsync())
                .FirstOrDefaultAsync(x => x.ContainerCode == containerCode, GetCancellationToken(cancellationToken));
        }

        public async Task<List<PreCallTaskGround>> GetListByStatusAsync(PreCallTaskStatus status, CancellationToken cancellationToken = default)
        {
            return await (await GetDbSetAsync())
                .Where(x => x.TaskStatus == status)
                .OrderByDescending(x => x.CreationTime)
                .ToListAsync(GetCancellationToken(cancellationToken));
        }

        public async Task<PreCallTaskGround> FindUncompletedByMaterialAndContainerAsync(string materialCode, string containerCode, CancellationToken cancellationToken = default)
        {
            return await (await GetDbSetAsync())
                .Where(x => x.MaterialCode == materialCode
                    && x.ContainerCode == containerCode
                    && x.TaskStatus != PreCallTaskStatus.Completed)
                .FirstOrDefaultAsync(GetCancellationToken(cancellationToken));
        }

        public async Task<PreCallTaskGround> FindUncompletedByBatchNoAndMaterialAndContainerAsync(string batchNo, string materialCode, string containerCode, CancellationToken cancellationToken = default)
        {
            return await (await GetDbSetAsync())
                .Where(x => x.BatchNo == batchNo
                    && x.MaterialCode == materialCode
                    && x.ContainerCode == containerCode
                    && x.TaskStatus != PreCallTaskStatus.Completed)
                .FirstOrDefaultAsync(GetCancellationToken(cancellationToken));
        }
    }
}
