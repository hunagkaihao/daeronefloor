using Lion.AbpPro.Extension.Customs.Dtos;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using WarehouseManagement.ContainerTypes.Dto;
using WarehouseManagement.Shelfs.Dto;

namespace WarehouseManagement.ContainerTypes
{
    [Route("ContainerTypes")]
    public class ContainerTypesController : WarehouseManagementController, IContainerTypeAppService
    {
        private readonly IContainerTypeAppService _containerTypeAppService;

        public ContainerTypesController(IContainerTypeAppService containerTypeAppService)
        {
            _containerTypeAppService = containerTypeAppService;
        }

        [HttpPost("create")]
        [SwaggerOperation(summary: "创建容器类型", Tags = new[] { "ContainerTypes" })]
        public async Task<ContainerTypeDto> CreateAsync(CreateContainerTypeDto input)
        {
            return await _containerTypeAppService.CreateAsync(input);
        }


        [HttpPost("delete")]
        [SwaggerOperation(summary: "删除容器类型", Tags = new[] { "ContainerTypes" })]
        public async Task DeleteAsync(IdIntInput input)
        {
            await _containerTypeAppService.DeleteAsync(input);
        }


        [HttpPost("page")]
        [SwaggerOperation(summary: "获取容器类型清单", Tags = new[] { "ContainerTypes" })]
        public async Task<PagedResultDto<ContainerTypeDto>> GetPagingListAsync(PagingContainerTypeListInput input)
        {
            return await _containerTypeAppService.GetPagingListAsync(input);
        }
    //    [HttpPost("pageDetail")]
    //    [SwaggerOperation(summary: "获取入库物料清单", Tags = new[] { "Shelfs" })]
    //    public async Task<PagedResultDto<ShelfDetailDto>> GetPagingDetailListAsync(
    //PagingShelfDetailInput input)
    //    {
    //        return await _shelfAppService.GetPagingDetailListAsync(input);
    //    }
        [HttpPost("update")]
        [SwaggerOperation(summary: "修改容器类型", Tags = new[] { "ContainerTypes" })]
        public async Task<ContainerTypeDto> UpdateAsync(UpdateContainerTypeDto input)
        {
            return await _containerTypeAppService.UpdateAsync(input);
        }
    }
}
