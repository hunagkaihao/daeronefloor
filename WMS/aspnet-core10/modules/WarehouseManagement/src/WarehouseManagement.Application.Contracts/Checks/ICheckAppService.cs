using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Application.Dtos;
using Lion.AbpPro.Extension.Customs.Dtos;
using WarehouseManagement.Checks.Dto;

namespace WarehouseManagement.Checks
{
    public interface ICheckAppService : IApplicationService
    {

        /// <summary>
        /// 创建区域盘点计划
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<CheckDto> CreateByAreaCodeAsync(CreateCheckDto input);
        /// <summary>
        /// 将计划设置为执行
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task SetAsExecutingAsync(IdIntInput input);

        Task<PagedResultDto<CheckDto>> GetPagingListAsync(PagingCheckListInput input);

        Task<PagedResultDto<CheckDetailDto>> GetPagingDetailListAsync(
    PagingCheckDetailInput input);

        Task DeleteAsync(IdIntInput input);
        /// <summary>
        /// 更新实盘数量
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        Task UpdateRealAmountAsync(UpdateCheckDetailDto input);

    }
}
