using Lion.AbpPro.Extension.Customs.Dtos;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using WarehouseManagement.Plans.Dto;
using WarehouseManagement.StorageBoxs;

namespace WarehouseManagement.Plans
{
    [Route("Plans")]
    public class PlansController : WarehouseManagementController, IPlanAppService
    {
        private readonly IPlanAppService _PlanAppService;

        public PlansController(IPlanAppService PlanAppService)
        {
            _PlanAppService = PlanAppService;
        }
        [HttpPost("create")]
        [SwaggerOperation(summary: "创建计划任务", Tags = new[] { "Plans" })]
        public async Task CreateAsync(CreatePlanDto input)
        {
            await _PlanAppService.CreateAsync(input);
        }
        [HttpPost("createDetail")]
        [SwaggerOperation(summary: "创建计划明细", Tags = new[] { "Plans" })]
        public async Task CreateDetailAsync(CreatePlanDetailInput input)
        {
            await _PlanAppService.CreateDetailAsync(input);
        }
        [HttpPost("delete")]
        [SwaggerOperation(summary: "删除计划任务", Tags = new[] { "Plans" })]
        public async Task DeleteAsync(IdIntInput input)
        {
            await _PlanAppService.DeleteAsync(input);
        }
        [HttpPost("getMatListByScanOrderNo")]
        [SwaggerOperation(summary: "扫描入库订单获取入库物料清单", Tags = new[] { "Plans" })]
        public async Task<List<GoodsInBox>> GetMatListByScanOrderNoAsync(string orderNo)
        {
           return  await _PlanAppService.GetMatListByScanOrderNoAsync(orderNo);
        }
        
        //[HttpPost("deleteDetail")]
        //[SwaggerOperation(summary: "解绑托盘物料", Tags = new[] { "Plans" })]
        //public async Task DeleteDetailAsync(DeletePlanDetailInput input)
        //{
        //    await _PlanAppService.DeleteDetailAsync(input);
        //}
        [HttpPost("page")]
        [SwaggerOperation(summary: "获取计划任务清单", Tags = new[] { "Plans" })]
        public async Task<PagedResultDto<PlanDto>> GetPagingListAsync(PagingPlanListInput input)
        {
            return await _PlanAppService.GetPagingListAsync(input); ;
        }
    //    [HttpPost("pageDetail")]
    //    [SwaggerOperation(summary: "获取入库物料清单", Tags = new[] { "Plans" })]
    //    public async Task<PagedResultDto<PlanDetailDto>> GetPagingDetailListAsync(
    //PagingPlanDetailInput input)
    //    {
    //        return await _PlanAppService.GetPagingDetailListAsync(input);
    //    }
        [HttpPost("update")]
        [SwaggerOperation(summary: "修改计划任务", Tags = new[] { "Plans" })]
        public async Task<PlanDto> UpdateAsync(UpdatePlanDto input)
        {
            return await _PlanAppService.UpdateAsync(input);
        }
        //[HttpPost("updateDetail")]
        //[SwaggerOperation(summary: "修改托盘物料绑定", Tags = new[] { "Plans" })]
        //public async Task UpdateDetailAsync(UpdatePlanDetailDto input)
        //{
        //    await _PlanAppService.UpdateDetailAsync(input);
        //}

        //[HttpPost("taskCompleted")]
        //[SwaggerOperation(summary: "完成任务", Tags = new[] { "Plans" })]
        //public async Task<PlanDto> SetAsCompletedAsync(IdIntInput input)
        //{
        //    return await _PlanAppService.SetAsCompletedAsync(input);
        //}
        //[HttpPost("taskExecute")]
        //[SwaggerOperation(summary: "下达任务", Tags = new[] { "Plans" })]
        //public async Task<PlanDto> SetAsExecutingAsync(IdIntInput input)
        //{
        //    return await _PlanAppService.SetAsExecutingAsync(input);
        //}
        //[HttpPost("taskCancel")]
        //[SwaggerOperation(summary: "下达任务", Tags = new[] { "Plans" })]
        //public async Task<PlanDto> SetAsCancelAsync(IdIntInput input)
        //{
        //    return await _PlanAppService.SetAsCancelAsync(input);
        //}
    }
}
