using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Services;
using WarehouseManagement.PreCallTasks.Aggregates;

namespace WarehouseManagement.PreCallTasks
{
    public class PreCallTaskGroundManager : DomainService
    {
        private readonly IPreCallTaskGroundRepository _preCallTaskGroundRepository;

        public PreCallTaskGroundManager(IPreCallTaskGroundRepository preCallTaskGroundRepository)
        {
            _preCallTaskGroundRepository = preCallTaskGroundRepository;
        }

        public async Task<PreCallTaskGround> CreateAsync(string batchNo, string supplierMaterialName, string materialCode,
            string containerCode, string cellCode, decimal weight, string remark = null)
        {
            if (!string.IsNullOrEmpty(batchNo) && !string.IsNullOrEmpty(materialCode) && !string.IsNullOrEmpty(containerCode))
            {
                var existingTask = await _preCallTaskGroundRepository.FindUncompletedByBatchNoAndMaterialAndContainerAsync(batchNo, materialCode, containerCode);
                if (existingTask != null)
                {
                    throw new UserFriendlyException($"批次号 {batchNo}、料号 {materialCode} 和容器编号 {containerCode} 的组合已存在未完成的任务");
                }
            }

            var task = new PreCallTaskGround(batchNo, supplierMaterialName, materialCode, containerCode, cellCode, weight, remark);
            return await _preCallTaskGroundRepository.InsertAsync(task);
        }

        public async Task<PreCallTaskGround> SetAsExecutingAsync(int id)
        {
            var task = await _preCallTaskGroundRepository.GetAsync(id);
            if (task == null)
            {
                throw new UserFriendlyException("地面预叫料任务不存在");
            }

            task.SetAsExecuting();
            return await _preCallTaskGroundRepository.UpdateAsync(task);
        }

        public async Task<PreCallTaskGround> SetAsCompletedAsync(int id)
        {
            var task = await _preCallTaskGroundRepository.GetAsync(id);
            if (task == null)
            {
                throw new UserFriendlyException("地面预叫料任务不存在");
            }

            task.SetAsCompleted();
            return await _preCallTaskGroundRepository.UpdateAsync(task);
        }

        public async Task DeleteAsync(int id)
        {
            var task = await _preCallTaskGroundRepository.GetAsync(id);
            if (task == null)
            {
                throw new UserFriendlyException("地面预叫料任务不存在");
            }

            await _preCallTaskGroundRepository.DeleteAsync(task);
        }
    }
}
