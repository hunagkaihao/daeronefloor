using System;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Services;
using WarehouseManagement.PreCallTasks.Aggregates;

namespace WarehouseManagement.PreCallTasks
{
    public class PreCallTaskManager : DomainService
    {
        private readonly IPreCallTaskRepository _preCallTaskRepository;

        public PreCallTaskManager(IPreCallTaskRepository preCallTaskRepository)
        {
            _preCallTaskRepository = preCallTaskRepository;
        }

        /// <summary>
        /// 创建预叫料任务
        /// </summary>
        public async Task<PreCallTask> CreateAsync(string batchNo, string supplierMaterialName, string materialCode,
            string containerCode, string cellCode, decimal weight, string remark = null)
        {
            // 检查批次号+料号+容器编号的组合是否已有未完成的任务
            if (!string.IsNullOrEmpty(batchNo) && !string.IsNullOrEmpty(materialCode) && !string.IsNullOrEmpty(containerCode))
            {
                var existingTask = await _preCallTaskRepository.FindUncompletedByBatchNoAndMaterialAndContainerAsync(batchNo, materialCode, containerCode);
                if (existingTask != null)
                {
                    throw new UserFriendlyException($"批次号 {batchNo}、料号 {materialCode} 和容器编号 {containerCode} 的组合已存在未完成的任务");
                }
            }

            var task = new PreCallTask(batchNo, supplierMaterialName, materialCode, containerCode, cellCode, weight, remark);
            return await _preCallTaskRepository.InsertAsync(task);
        }

        /// <summary>
        /// 更新预叫料任务
        /// </summary>
        public async Task<PreCallTask> UpdateAsync(int id, string batchNo, string supplierMaterialName, string materialCode,
            string containerCode, string cellCode, decimal weight, string remark = null)
        {
            var task = await _preCallTaskRepository.GetAsync(id);
            if (task == null)
            {
                throw new UserFriendlyException("预叫料任务不存在");
            }

            // 如果批次号、料号或容器编号有变化，检查新的组合是否已有未完成的任务
            if (task.BatchNo != batchNo || task.MaterialCode != materialCode || task.ContainerCode != containerCode)
            {
                if (!string.IsNullOrEmpty(batchNo) && !string.IsNullOrEmpty(materialCode) && !string.IsNullOrEmpty(containerCode))
                {
                    var existingTask = await _preCallTaskRepository.FindUncompletedByBatchNoAndMaterialAndContainerAsync(batchNo, materialCode, containerCode);
                    if (existingTask != null && existingTask.Id != id)
                    {
                        throw new UserFriendlyException($"批次号 {batchNo}、料号 {materialCode} 和容器编号 {containerCode} 的组合已存在未完成的任务");
                    }
                }
            }

            task.Update(batchNo, supplierMaterialName, materialCode, containerCode, cellCode, weight, remark);
            return await _preCallTaskRepository.UpdateAsync(task);
        }

        /// <summary>
        /// 设置为执行中
        /// </summary>
        public async Task<PreCallTask> SetAsExecutingAsync(int id)
        {
            var task = await _preCallTaskRepository.GetAsync(id);
            if (task == null)
            {
                throw new UserFriendlyException("预叫料任务不存在");
            }

            task.SetAsExecuting();
            return await _preCallTaskRepository.UpdateAsync(task);
        }

        /// <summary>
        /// 设置为已完成
        /// </summary>
        public async Task<PreCallTask> SetAsCompletedAsync(int id)
        {
            var task = await _preCallTaskRepository.GetAsync(id);
            if (task == null)
            {
                throw new UserFriendlyException("预叫料任务不存在");
            }

            task.SetAsCompleted();
            return await _preCallTaskRepository.UpdateAsync(task);
        }

        /// <summary>
        /// 删除预叫料任务
        /// </summary>
        public async Task DeleteAsync(int id)
        {
            var task = await _preCallTaskRepository.GetAsync(id);
            if (task == null)
            {
                throw new UserFriendlyException("预叫料任务不存在");
            }

            await _preCallTaskRepository.DeleteAsync(task);
        }
    }
}

