using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using WarehouseManagement.PreCallTasks;
using WarehouseManagement.PreCallTasks.Aggregates;

namespace WarehouseManagement.EntityFrameworkCore.PreCallTasks
{
    public class EfCorePreCallTaskRepository : EfCoreRepository<IWarehouseManagementDbContext, PreCallTask, int>,
        IPreCallTaskRepository
    {
        public EfCorePreCallTaskRepository(IDbContextProvider<IWarehouseManagementDbContext> dbContextProvider)
            : base(dbContextProvider)
        {
        }

        public async Task<PreCallTask> FindByBatchNoAsync(string batchNo, CancellationToken cancellationToken = default)
        {
            return await (await GetDbSetAsync())
                .FirstOrDefaultAsync(x => x.BatchNo == batchNo, GetCancellationToken(cancellationToken));
        }

        public async Task<PreCallTask> FindByContainerCodeAsync(string containerCode, CancellationToken cancellationToken = default)
        {
            return await (await GetDbSetAsync())
                .FirstOrDefaultAsync(x => x.ContainerCode == containerCode, GetCancellationToken(cancellationToken));
        }

        public async Task<List<PreCallTask>> GetListByStatusAsync(PreCallTaskStatus status, CancellationToken cancellationToken = default)
        {
            return await (await GetDbSetAsync())
                .Where(x => x.TaskStatus == status)
                .OrderByDescending(x => x.CreationTime)
                .ToListAsync(GetCancellationToken(cancellationToken));
        }

        public async Task<PreCallTask> FindUncompletedByMaterialAndContainerAsync(string materialCode, string containerCode, CancellationToken cancellationToken = default)
        {
            return await (await GetDbSetAsync())
                .Where(x => x.MaterialCode == materialCode 
                    && x.ContainerCode == containerCode
                    && x.TaskStatus != PreCallTaskStatus.Completed)
                .FirstOrDefaultAsync(GetCancellationToken(cancellationToken));
        }

        public async Task<PreCallTask> FindUncompletedByBatchNoAndMaterialAndContainerAsync(string batchNo, string materialCode, string containerCode, CancellationToken cancellationToken = default)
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

