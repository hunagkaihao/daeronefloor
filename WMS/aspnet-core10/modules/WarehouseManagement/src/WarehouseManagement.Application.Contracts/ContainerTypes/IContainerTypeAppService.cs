using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Application.Dtos;
using Lion.AbpPro.Extension.Customs.Dtos;
using WarehouseManagement.ContainerTypes.Dto;

namespace WarehouseManagement.ContainerTypes
{
    public interface IContainerTypeAppService : IApplicationService
    {

        /// <summary>
        /// 新增容器类型
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ContainerTypeDto> CreateAsync(CreateContainerTypeDto input);
        /// <summary>
        /// 分页查询容器类型
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResultDto<ContainerTypeDto>> GetPagingListAsync(PagingContainerTypeListInput input);
        /// <summary>
        /// 更新容器类型
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ContainerTypeDto> UpdateAsync(UpdateContainerTypeDto input);
        /// <summary>
        /// 删除容器类型
        /// </summary>
        Task DeleteAsync(IdIntInput input);

    }
}
