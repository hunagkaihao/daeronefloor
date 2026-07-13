using Lion.AbpPro.Extension.Customs.Dtos;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using WarehouseManagement.StorageBoxs;
using WarehouseManagement.StorageBoxs.Dto;
using WarehouseManagement.PreCallTasks.Dto;

namespace WarehouseManagement.StorageBoxDetails
{
    [Route("StorageBoxDetails")]
    public class StorageBoxDetailsController : WarehouseManagementController, IStorageBoxDetailAppService
    {
        private readonly IStorageBoxDetailAppService _storageBoxAppService;

        public StorageBoxDetailsController(IStorageBoxDetailAppService storageBoxAppService)
        {
            _storageBoxAppService = storageBoxAppService;
        }

        [HttpPost("page")]
        [SwaggerOperation(summary: "获取托盘清单", Tags = new[] { "StorageBoxDetails" })]
        public async Task<PagedResultDto<StorageBoxDetailDto>> GetPagingListAsync(PagingStorageBoxDetailInput input)
        {
            return await _storageBoxAppService.GetPagingListAsync(input); ;
        }
        [HttpPost("pageByOrder")]
        [SwaggerOperation(summary: "通过订单号获取托盘清单", Tags = new[] { "StorageBoxDetails" })]
        public async Task<PagedResultDto<StorageBoxDetailDto>> GetPagingListByOrderAsync(PageStorageBoxDetailByOrderandGoods input)
        {
            return await _storageBoxAppService.GetPagingListByOrderAsync(input); 
        }

        [HttpPost("pageByOrderForLailiao")]
        [SwaggerOperation(summary: "通过订单号获取托盘清单用于来料备料热翻斗叫料", Tags = new[] { "StorageBoxDetails" })]
        public async Task<PagedResultDto<StorageBoxDetailDto>> GetPagingListByOrderForLailiaoAsync(PageStorageBoxDetailByOrderandGoods input)
        {
            return await _storageBoxAppService.GetPagingListByOrderForLailiaoAsync(input);
        }

        [HttpGet("getCacheLineStock")]
        [SwaggerOperation(summary: "获取输送线缓存位置的库存", Tags = new[] { "StorageBoxDetails" })]
        public async Task<PagedResultDto<StorageBoxDetailDto>> GetCacheLineStockAsync()
        {
            return await _storageBoxAppService.GetCacheLineStockAsync();
        }

        [HttpGet("getGroundCacheStock")]
        [SwaggerOperation(summary: "地面缓存位库存查看（93-1-1～93-7-1）", Tags = new[] { "StorageBoxDetails" })]
        public async Task<PagedResultDto<StorageBoxDetailDto>> GetGroundCacheStockAsync()
        {
            return await _storageBoxAppService.GetGroundCacheStockAsync();
        }

        [HttpPost("pageByOrderForDZ")]
        [SwaggerOperation(summary: "获取待转区的库存信息", Tags = new[] { "StorageBoxDetails" })]
        public async Task<PagedResultDto<StorageBoxDetailDto>> GetPagingListByOrderForDZAsync(PageStorageBoxDetailByOrderandGoods input)
        {
            return await _storageBoxAppService.GetPagingListByOrderForDZAsync(input);
        }


        [HttpPost("pageByOrderPC")]
        [SwaggerOperation(summary: "通过订单号获取托盘清单", Tags = new[] { "StorageBoxDetails" })]
        public async Task<PagedResultDto<StorageBoxDetailDto>> GetPagingListByOrderPCAsync(PageStorageBoxDetailByOrderandGoods input)
        {
            return await _storageBoxAppService.GetPagingListByOrderPCAsync(input);
        }
        [HttpPost("pageByOrderdetailPC")]
        [SwaggerOperation(summary: "通过订单号获取托盘清单", Tags = new[] { "StorageBoxDetails" })]
        public async Task<PagedResultDto<StorageBoxDetailDto>> GetPagingListBydetailOrderPCAsync(PageStorageBoxDetailByOrderandGoods input)
        {
            return await _storageBoxAppService.GetPagingListBydetailOrderPCAsync(input);
        }

        //---------------------------------
        [HttpPost("GetAllListStorageBoxDetailAsync")]
        [SwaggerOperation(summary: "获取库存明细表所有的数据 加上托盘所在库位", Tags = new[] { "StorageBoxDetails" })]
        public async Task<PagedResultDto<ResultRcljZmcallPCDto>> GetAllListStorageBoxDetailAsync()
        {
            return await _storageBoxAppService.GetAllListStorageBoxDetailAsync();
        }

        [HttpPost("GetAllListStorageBoxDetailAsync2")]
        [SwaggerOperation(summary: "获取库存明细表所有的数据 加上托盘所在库位2", Tags = new[] { "StorageBoxDetails" })]
        public async Task<PagedResultDto<ResultRcljZmcallPCDto>> GetAllListStorageBoxDetailAsync2(RcljZmcallPCDto input)
        {
            return await _storageBoxAppService.GetAllListStorageBoxDetailAsync2(input);
        }

        [HttpPost("addPreCallTask")]
        [SwaggerOperation(summary: "添加预叫料任务", Tags = new[] { "StorageBoxDetails" })]
        public async Task<PreCallTaskDto> AddPreCallTaskAsync(CreatePreCallTaskDto input)
        {
            return await _storageBoxAppService.AddPreCallTaskAsync(input);
        }

        [HttpPost("addPreCallTasks")]
        [SwaggerOperation(summary: "批量添加预叫料任务", Tags = new[] { "StorageBoxDetails" })]
        public async Task<List<PreCallTaskDto>> AddPreCallTasksAsync(List<CreatePreCallTaskDto> inputs)
        {
            return await _storageBoxAppService.AddPreCallTasksAsync(inputs);
        }

        [HttpPost("addGroundCachePreCallTasks")]
        [SwaggerOperation(summary: "地面缓存位预叫料任务（批量，写入 precalltaskground）", Tags = new[] { "StorageBoxDetails" })]
        public async Task<List<PreCallTaskDto>> AddGroundCachePreCallTasksAsync(List<CreatePreCallTaskDto> inputs)
        {
            return await _storageBoxAppService.AddGroundCachePreCallTasksAsync(inputs);
        }

        [HttpPost("getUncompletedPreCallTasks")]
        [SwaggerOperation(summary: "分页获取未完成的预叫料任务列表", Tags = new[] { "StorageBoxDetails" })]
        public async Task<PagedResultDto<PreCallTaskDto>> GetUncompletedPreCallTasksAsync(PagingUncompletedPreCallTaskInput input)
        {
            return await _storageBoxAppService.GetUncompletedPreCallTasksAsync(input);
        }

        [HttpPost("getUncompletedGroundPreCallTasks")]
        [SwaggerOperation(summary: "分页获取未完成的地面缓存位预叫料任务列表（precalltaskground）", Tags = new[] { "StorageBoxDetails" })]
        public async Task<PagedResultDto<PreCallTaskDto>> GetUncompletedGroundPreCallTasksAsync(PagingUncompletedPreCallTaskInput input)
        {
            return await _storageBoxAppService.GetUncompletedGroundPreCallTasksAsync(input);
        }

        [HttpPost("deletePreCallTaskGround")]
        [SwaggerOperation(summary: "删除地面缓存位预叫料任务及其对应库位数据（precalltaskground）", Tags = new[] { "StorageBoxDetails" })]
        public async Task DeletePreCallTaskGroundAsync([FromBody] int id)
        {
            await _storageBoxAppService.DeletePreCallTaskGroundAsync(id);
        }
    }
}
