using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Application.Dtos;
using Lion.AbpPro.Extension.Customs.Dtos;
using WarehouseManagement.SendRestApis.Dto;
using WarehouseManagement.ReceiveRestApis.Dto;

namespace WarehouseManagement.SendRestApis
{
    public interface ISendRestApiAppService : IApplicationService
    {

        /// <summary>
        /// 分页查询接口调用记录
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResultDto<SendRestApiDto>> GetPagingListAsync(PagingSendRestApiListInput input);
        /// <summary>
        /// 上架完成，通知客户 ERP 过账
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<RestApiResultDto> AccountIntoOrder(RestApiReqDto<List<AccountIntoOrderDto>> input);
        /// <summary>
        /// 下架完成后，通知 ERP 过账
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<RestApiResultDto> AccountOutOrder(RestApiReqDto<List<AccountOutOrderDto>> input);
        

    }
}
