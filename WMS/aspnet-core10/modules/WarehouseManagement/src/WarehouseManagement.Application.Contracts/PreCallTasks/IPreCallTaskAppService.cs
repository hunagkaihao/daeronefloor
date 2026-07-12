using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Application.Dtos;
using Lion.AbpPro.Extension.Customs.Dtos;
using WarehouseManagement.PreCallTasks.Dto;

namespace WarehouseManagement.PreCallTasks
{
    /// <summary>
    /// 预叫料任务应用服务接口
    /// </summary>
    public interface IPreCallTaskAppService : IApplicationService
    {
        /// <summary>
        /// 创建预叫料任务
        /// </summary>
        Task<PreCallTaskDto> CreateAsync(CreatePreCallTaskDto input);

        /// <summary>
        /// 更新预叫料任务
        /// </summary>
        Task<PreCallTaskDto> UpdateAsync(int id, UpdatePreCallTaskDto input);

        /// <summary>
        /// 删除预叫料任务
        /// </summary>
        Task DeleteAsync(IdIntInput input);

        /// <summary>
        /// 根据ID获取预叫料任务
        /// </summary>
        Task<PreCallTaskDto> GetAsync(IdIntInput input);

        /// <summary>
        /// 分页查询预叫料任务
        /// </summary>
        Task<PagedResultDto<PreCallTaskDto>> GetPagingListAsync(PagingPreCallTaskInput input);

        /// <summary>
        /// 设置为执行中
        /// </summary>
        Task<PreCallTaskDto> SetAsExecutingAsync(IdIntInput input);

        /// <summary>
        /// 设置为已完成
        /// </summary>
        Task<PreCallTaskDto> SetAsCompletedAsync(IdIntInput input);
    }
}

