using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Application.Dtos;
using Lion.AbpPro.Extension.Customs.Dtos;
using WarehouseManagement.StorageBoxs.Dto;
using WarehouseManagement.PreCallTasks.Dto;

namespace WarehouseManagement.StorageBoxs
{
    public interface IStorageBoxDetailAppService : IApplicationService
    {

        /// <summary>
        /// 分页查询库存
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResultDto<StorageBoxDetailDto>> GetPagingListAsync(PagingStorageBoxDetailInput input);
        Task<PagedResultDto<StorageBoxDetailDto>> GetPagingListByOrderAsync(PageStorageBoxDetailByOrderandGoods input);

        Task<PagedResultDto<StorageBoxDetailDto>> GetPagingListByOrderForLailiaoAsync(PageStorageBoxDetailByOrderandGoods input);
        Task<PagedResultDto<StorageBoxDetailDto>> GetCacheLineStockAsync();
        /// <summary>
        /// 地面缓存位（93-1-1～93-7-1）库存查看，逻辑同输送线缓存接口，库位过滤不同。
        /// </summary>
        Task<PagedResultDto<StorageBoxDetailDto>> GetGroundCacheStockAsync();
        Task<PagedResultDto<StorageBoxDetailDto>> GetPagingListByOrderForDZAsync(PageStorageBoxDetailByOrderandGoods input);
        Task<PagedResultDto<StorageBoxDetailDto>> GetPagingListByOrderPCAsync(PageStorageBoxDetailByOrderandGoods input); 
        Task<PagedResultDto<StorageBoxDetailDto>> GetPagingListBydetailOrderPCAsync(PageStorageBoxDetailByOrderandGoods input);

        Task<PagedResultDto<ResultRcljZmcallPCDto>> GetAllListStorageBoxDetailAsync();

        Task<PagedResultDto<ResultRcljZmcallPCDto>> GetAllListStorageBoxDetailAsync2(RcljZmcallPCDto input);

        /// <summary>
        /// 添加预叫料任务
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PreCallTaskDto> AddPreCallTaskAsync(CreatePreCallTaskDto input);

        /// <summary>
        /// 批量添加预叫料任务
        /// </summary>
        /// <param name="inputs"></param>
        /// <returns></returns>
        Task<List<PreCallTaskDto>> AddPreCallTasksAsync(List<CreatePreCallTaskDto> inputs);

        /// <summary>
        /// 地面缓存位：批量添加预叫料任务（写入 precalltaskground，规则同 AddPreCallTasksAsync）
        /// </summary>
        Task<List<PreCallTaskDto>> AddGroundCachePreCallTasksAsync(List<CreatePreCallTaskDto> inputs);

        /// <summary>
        /// 分页获取未完成的预叫料任务列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResultDto<PreCallTaskDto>> GetUncompletedPreCallTasksAsync(PagingUncompletedPreCallTaskInput input);

        /// <summary>
        /// 分页获取未完成的地面缓存位预叫料任务列表（precalltaskground，逻辑同 GetUncompletedPreCallTasksAsync）
        /// </summary>
        Task<PagedResultDto<PreCallTaskDto>> GetUncompletedGroundPreCallTasksAsync(PagingUncompletedPreCallTaskInput input);

        /// <summary>
        /// 删除地面缓存位预叫料任务及其对应库位数据
        /// </summary>
        Task DeletePreCallTaskGroundAsync(int id);
    }
}
