using Lion.AbpPro.Extension.Customs.Dtos;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using WarehouseManagement.Shelfs.Dto;

namespace WarehouseManagement.Shelfs
{
    [Route("Shelfs")]
    public class ShelfsController : WarehouseManagementController, IShelfAppService
    {
        private readonly IShelfAppService _shelfAppService;

        public ShelfsController(IShelfAppService shelfAppService)
        {
            _shelfAppService = shelfAppService;
        }
        [HttpPost("bindCell")]
        [SwaggerOperation(summary: "绑定库位", Tags = new[] { "Shelfs" })]
        public async Task BindToCellAsync(ShelfBindCellDto input)
        {
            await _shelfAppService.BindToCellAsync(input);
        }

        [HttpPost("create")]
        [SwaggerOperation(summary: "创建托盘", Tags = new[] { "Shelfs" })]
        public async Task<ShelfDto> CreateAsync(CreateShelfDto input)
        {
            return await _shelfAppService.CreateAsync(input);
        }
        [HttpPost("createdetail")]
        [SwaggerOperation(summary: "创建托盘", Tags = new[] { "Shelfs" })]
        public async Task CreateDetailAsync(CreateShelfDetailInput input)
        {
             await _shelfAppService.CreateDetailAsync(input);
        }

        [HttpPost("delete")]
        [SwaggerOperation(summary: "删除托盘", Tags = new[] { "Shelfs" })]
        public async Task DeleteAsync(IdIntInput input)
        {
            await _shelfAppService.DeleteAsync(input);
        }
        [HttpPost("deleteDetail")]
        [SwaggerOperation(summary: "删除托盘料箱", Tags = new[] { "Shelfs" })]
        public async Task DeleteDetailAsync(DeleteShelfDetailInput input)
        {
            await _shelfAppService.DeleteDetailAsync(input);
        }
        [HttpPost("deleteDetailByCode")]
        [SwaggerOperation(summary: "删除托盘料箱", Tags = new[] { "Shelfs" })]
        public async Task DeleteDetailByBoxCodeAsync(DeleteShelfDetailWithCodeInput input)
        {
            await _shelfAppService.DeleteDetailByBoxCodeAsync(input);
        }

        [HttpPost("pagedetail")]
        [SwaggerOperation(summary: "获取托盘清单", Tags = new[] { "Shelfs" })]
        public async Task<PagedResultDto<ShelfDetailDto>> GetPagingDetailListAsync(PagingShelfDetailInput input)
        {
            return await _shelfAppService.GetPagingDetailListAsync(input);
        }

        [HttpPost("page")]
        [SwaggerOperation(summary: "获取托盘清单", Tags = new[] { "Shelfs" })]
        public async Task<PagedResultDto<ShelfDto>> GetPagingListAsync(PagingShelfListInput input)
        {
            return await _shelfAppService.GetPagingListAsync(input);
        }
    //    [HttpPost("pageDetail")]
    //    [SwaggerOperation(summary: "获取入库物料清单", Tags = new[] { "Shelfs" })]
    //    public async Task<PagedResultDto<ShelfDetailDto>> GetPagingDetailListAsync(
    //PagingShelfDetailInput input)
    //    {
    //        return await _shelfAppService.GetPagingDetailListAsync(input);
    //    }
        [HttpPost("update")]
        [SwaggerOperation(summary: "修改托盘", Tags = new[] { "Shelfs" })]
        public async Task<ShelfDto> UpdateAsync(UpdateShelfDto input)
        {
            return await _shelfAppService.UpdateAsync(input);
        }
    }
}
