using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace WarehouseManagement.PreCallTasks
{
    public interface IPreCallTaskRepository : IRepository<Aggregates.PreCallTask, int>
    {
        /// <summary>
        /// 根据批次号查询
        /// </summary>
        Task<Aggregates.PreCallTask> FindByBatchNoAsync(string batchNo, CancellationToken cancellationToken = default);

        /// <summary>
        /// 根据容器编号查询
        /// </summary>
        Task<Aggregates.PreCallTask> FindByContainerCodeAsync(string containerCode, CancellationToken cancellationToken = default);

        /// <summary>
        /// 根据任务状态查询列表
        /// </summary>
        Task<List<Aggregates.PreCallTask>> GetListByStatusAsync(PreCallTaskStatus status, CancellationToken cancellationToken = default);

        /// <summary>
        /// 根据物料号和容器编号查询未完成的任务
        /// </summary>
        Task<Aggregates.PreCallTask> FindUncompletedByMaterialAndContainerAsync(string materialCode, string containerCode, CancellationToken cancellationToken = default);

        /// <summary>
        /// 根据批次号、料号和容器编号查询未完成的任务
        /// </summary>
        Task<Aggregates.PreCallTask> FindUncompletedByBatchNoAndMaterialAndContainerAsync(string batchNo, string materialCode, string containerCode, CancellationToken cancellationToken = default);
    }
}

