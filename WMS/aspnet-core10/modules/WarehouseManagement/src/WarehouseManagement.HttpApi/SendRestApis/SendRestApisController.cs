using Lion.AbpPro.Extension.Customs.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using WarehouseManagement.ReceiveRestApis.Dto;
using WarehouseManagement.SendRestApis.Dto;

namespace WarehouseManagement.SendRestApis
{
    [Route("SendRestApis")]
    public class SendRestApisController : WarehouseManagementController, ISendRestApiAppService
    {
        private readonly ISendRestApiAppService _sendRestApiAppService;

        public SendRestApisController(ISendRestApiAppService sendRestApiAppService)
        {
            _sendRestApiAppService = sendRestApiAppService;

        }



        [HttpPost("page")]
        [SwaggerOperation(summary: "获取接口调用记录清单", Tags = new[] { "SendRestApis" })]
        public async Task<PagedResultDto<SendRestApiDto>> GetPagingListAsync(PagingSendRestApiListInput input)
        {
            return await _sendRestApiAppService.GetPagingListAsync(input);
        }
        [HttpPost("accountIntoOrder")]
        [SwaggerOperation(summary: "上架完成，通知客户 ERP 过账", Tags = new[] { "SendRestApis" })]
        public async Task<RestApiResultDto> AccountIntoOrder(RestApiReqDto<List<AccountIntoOrderDto>> input)
        {
            return await _sendRestApiAppService.AccountIntoOrder(input);
        }
        [HttpPost("accountOutOrder")]
        [SwaggerOperation(summary: "下架完成后，通知 ERP 过账", Tags = new[] { "SendRestApis" })]
        public async Task<RestApiResultDto> AccountOutOrder(RestApiReqDto<List<AccountOutOrderDto>> input)
        {
            return await _sendRestApiAppService.AccountOutOrder(input);
        }
        


    }
}
