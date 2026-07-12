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

namespace WarehouseManagement.ReceiveRestApis
{
    [Route("ReceiveRestApis")]
    public class ReceiveRestApisController : WarehouseManagementController, IReceiveRestApiAppService
    {
        private readonly IReceiveRestApiAppService _receiveRestApiAppService;

        public ReceiveRestApisController(IReceiveRestApiAppService receiveRestApiAppService)
        {
            _receiveRestApiAppService = receiveRestApiAppService;

        }



        [HttpPost("page")]
        [SwaggerOperation(summary: "获取接口调用记录清单", Tags = new[] { "ReceiveRestApis" })]
        public async Task<PagedResultDto<ReceiveRestApiDto>> GetPagingListAsync(PagingReceiveRestApiListInput input)
        {
            return await _receiveRestApiAppService.GetPagingListAsync(input);
        }
        [HttpPost("syncMatBasicInfos")]
        [SwaggerOperation(summary: "物料主数据同步接口", Tags = new[] { "ReceiveRestApis" })]
        public async Task<RestApiResultDto> SyncMatBasicInfos(RestApiReqDto<List<MatBasicInfosDto>> input)
        {
            return await _receiveRestApiAppService.SyncMatBasicInfos(input);
        }
        [HttpPost("pushIntoOrder")]
        [SwaggerOperation(summary: "ERP把入库单据推送给iWMS", Tags = new[] { "ReceiveRestApis" })]
        public async Task<RestApiResultDto> PushIntoOrder(RestApiReqDto<List<IntoOrderDto>> input)
        {
            return await _receiveRestApiAppService.PushIntoOrder(input);
        }
        [HttpPost("pushOutOrder")]
        [SwaggerOperation(summary: "ERP把出库单据推送给iWMS", Tags = new[] { "ReceiveRestApis" })]
        public async Task<RestApiResultDto> PushOutOrder(RestApiReqDto<List<OutOrderDto>> input)
        {
            return await _receiveRestApiAppService.PushOutOrder(input);
        }
    }
}
