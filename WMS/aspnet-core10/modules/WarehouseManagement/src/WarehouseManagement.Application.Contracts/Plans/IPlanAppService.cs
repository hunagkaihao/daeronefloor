using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Application.Dtos;
using Lion.AbpPro.Extension.Customs.Dtos;
using WarehouseManagement.Plans.Dto;
using WarehouseManagement.StorageBoxs;

namespace WarehouseManagement.Plans
{
    public interface IPlanAppService : IApplicationService
    {
        /// <summary>
        /// 创建计划
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task CreateAsync(CreatePlanDto input);
        Task CreateDetailAsync(CreatePlanDetailInput input);

        Task<PagedResultDto<PlanDto>> GetPagingListAsync(PagingPlanListInput input);

    //    Task<PagedResultDto<PlanDetailDto>> GetPagingDetailListAsync(
    //PagingPlanDetailInput input);
        /// <summary>
        /// 修改计划
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PlanDto> UpdateAsync(UpdatePlanDto input);

        //Task UpdateDetailAsync(UpdatePlanDetailDto input);
        /// <summary>
        /// 删除计划
        /// </summary>
        Task DeleteAsync(IdIntInput input);

        /// <summary>
        /// 扫描入库订单获取入库物料清单
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        Task<List<GoodsInBox>> GetMatListByScanOrderNoAsync(string orderNo);

        //Task DeleteDetailAsync(DeletePlanDetailInput input);

        //Task<PlanDto> SetAsCompletedAsync(IdIntInput input);

        //Task<PlanDto> SetAsExecutingAsync(IdIntInput input);
        //Task<PlanDto> SetAsCancelAsync(IdIntInput input);



    }
}
