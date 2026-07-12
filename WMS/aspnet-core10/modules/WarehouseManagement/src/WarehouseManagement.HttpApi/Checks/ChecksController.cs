using Lion.AbpPro.Extension.Customs.Dtos;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using WarehouseManagement.Checks.Dto;
using WarehouseManagement.StorageBoxs;

namespace WarehouseManagement.Checks
{
    [Route("Checks")]
    public class ChecksController : WarehouseManagementController, ICheckAppService
    {
        private readonly ICheckAppService _checkAppService;

        public ChecksController(ICheckAppService checkAppService)
        {
            _checkAppService = checkAppService;
        }

        [HttpPost("createWithArea")]
        [SwaggerOperation(summary: "创建区域盘点计划", Tags = new[] { "Checks" })]
        public async Task<CheckDto> CreateByAreaCodeAsync(CreateCheckDto input)
        {
            return await _checkAppService.CreateByAreaCodeAsync(input);
        }
        [HttpPost("checkExecute")]
        [SwaggerOperation(summary: "执行计划", Tags = new[] { "Checks" })]
        public async Task SetAsExecutingAsync(IdIntInput input)
        {
            await _checkAppService.SetAsExecutingAsync(input);
        }
        [HttpPost("page")]
        [SwaggerOperation(summary: "获取出盘点计划", Tags = new[] { "Checks" })]
        public async Task<PagedResultDto<CheckDto>> GetPagingListAsync(PagingCheckListInput input)
        {
            return await _checkAppService.GetPagingListAsync(input); ;
        }
        [HttpPost("pageDetail")]
        [SwaggerOperation(summary: "获取盘点计划明细", Tags = new[] { "Checks" })]
        public async Task<PagedResultDto<CheckDetailDto>> GetPagingDetailListAsync(
PagingCheckDetailInput input)
        {
            return await _checkAppService.GetPagingDetailListAsync(input);
        }
        [HttpPost("delete")]
        [SwaggerOperation(summary: "删除盘点计划", Tags = new[] { "Checks" })]
        public async Task DeleteAsync(IdIntInput input)
        {
            await _checkAppService.DeleteAsync(input);
        }
        [HttpPost("updateRealAmount")]
        [SwaggerOperation(summary: "更新盘点数量", Tags = new[] { "Checks" })]
        public async Task UpdateRealAmountAsync(UpdateCheckDetailDto input)
        {
            await _checkAppService.UpdateRealAmountAsync(input);
        }
    }
}
