using System;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Lion.AbpPro.Extension.Customs.Dtos;
using WarehouseManagement.PreCallTasks.Aggregates;
using WarehouseManagement.PreCallTasks.Dto;

namespace WarehouseManagement.PreCallTasks
{
    /// <summary>
    /// 预叫料任务应用服务
    /// </summary>
    public class PreCallTaskAppService : WarehouseManagementAppService, IPreCallTaskAppService
    {
        private readonly IPreCallTaskRepository _preCallTaskRepository;
        private readonly PreCallTaskManager _preCallTaskManager;

        public PreCallTaskAppService(
            IPreCallTaskRepository preCallTaskRepository,
            PreCallTaskManager preCallTaskManager)
        {
            _preCallTaskRepository = preCallTaskRepository;
            _preCallTaskManager = preCallTaskManager;
        }

        /// <summary>
        /// 创建预叫料任务
        /// </summary>
        public async Task<PreCallTaskDto> CreateAsync(CreatePreCallTaskDto input)
        {
            var task = await _preCallTaskManager.CreateAsync(
                input.BatchNo,
                input.SupplierMaterialName,
                input.MaterialCode,
                input.ContainerCode,
                input.CellCode,
                input.Weight,
                input.Remark);

            return ObjectMapper.Map<PreCallTask, PreCallTaskDto>(task);
        }

        /// <summary>
        /// 更新预叫料任务
        /// </summary>
        public async Task<PreCallTaskDto> UpdateAsync(int id, UpdatePreCallTaskDto input)
        {
            var task = await _preCallTaskManager.UpdateAsync(
                id,
                input.BatchNo,
                input.SupplierMaterialName,
                input.MaterialCode,
                input.ContainerCode,
                input.CellCode,
                input.Weight,
                input.Remark);

            return ObjectMapper.Map<PreCallTask, PreCallTaskDto>(task);
        }

        /// <summary>
        /// 删除预叫料任务
        /// </summary>
        public async Task DeleteAsync(IdIntInput input)
        {
            await _preCallTaskManager.DeleteAsync(input.Id);
        }

        /// <summary>
        /// 根据ID获取预叫料任务
        /// </summary>
        public async Task<PreCallTaskDto> GetAsync(IdIntInput input)
        {
            var task = await _preCallTaskRepository.GetAsync(input.Id);
            return ObjectMapper.Map<PreCallTask, PreCallTaskDto>(task);
        }

        /// <summary>
        /// 分页查询预叫料任务
        /// </summary>
        public async Task<PagedResultDto<PreCallTaskDto>> GetPagingListAsync(PagingPreCallTaskInput input)
        {
            var queryable = await _preCallTaskRepository.GetQueryableAsync();

            var query = from task in queryable
                        where (string.IsNullOrEmpty(input.BatchNo) || task.BatchNo.Contains(input.BatchNo))
                        && (string.IsNullOrEmpty(input.MaterialCode) || task.MaterialCode.Contains(input.MaterialCode))
                        && (string.IsNullOrEmpty(input.ContainerCode) || task.ContainerCode.Contains(input.ContainerCode))
                        && (input.TaskStatus == null || task.TaskStatus == input.TaskStatus.Value)
                        && (input.StartCreationTime == null || task.CreationTime >= input.StartCreationTime.Value)
                        && (input.EndCreationTime == null || task.CreationTime <= input.EndCreationTime.Value)
                        select task;

            query = query
                .OrderByDescending(x => x.Id)
                .Skip(input.SkipCount)
                .Take(input.PageSize);

            var queryResult = await AsyncExecuter.ToListAsync(query);

            var taskDtos = queryResult.Select(x =>
                ObjectMapper.Map<PreCallTask, PreCallTaskDto>(x)
            ).ToList();

            var queryableForCount = await _preCallTaskRepository.GetQueryableAsync();
            var totalCount = queryableForCount
                .Where(x => (string.IsNullOrEmpty(input.BatchNo) || x.BatchNo.Contains(input.BatchNo))
                && (string.IsNullOrEmpty(input.MaterialCode) || x.MaterialCode.Contains(input.MaterialCode))
                && (string.IsNullOrEmpty(input.ContainerCode) || x.ContainerCode.Contains(input.ContainerCode))
                && (input.TaskStatus == null || x.TaskStatus == input.TaskStatus.Value)
                && (input.StartCreationTime == null || x.CreationTime >= input.StartCreationTime.Value)
                && (input.EndCreationTime == null || x.CreationTime <= input.EndCreationTime.Value))
                .Count();

            return new PagedResultDto<PreCallTaskDto>(totalCount, taskDtos);
        }

        /// <summary>
        /// 设置为执行中
        /// </summary>
        public async Task<PreCallTaskDto> SetAsExecutingAsync(IdIntInput input)
        {
            var task = await _preCallTaskManager.SetAsExecutingAsync(input.Id);
            return ObjectMapper.Map<PreCallTask, PreCallTaskDto>(task);
        }

        /// <summary>
        /// 设置为已完成
        /// </summary>
        public async Task<PreCallTaskDto> SetAsCompletedAsync(IdIntInput input)
        {
            var task = await _preCallTaskManager.SetAsCompletedAsync(input.Id);
            return ObjectMapper.Map<PreCallTask, PreCallTaskDto>(task);
        }
    }
}

