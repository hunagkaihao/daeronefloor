using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Application.Dtos;
using Lion.AbpPro.Extension.Customs.Dtos;
using WarehouseManagement.ContainerTypes.Dto;
using WarehouseManagement.ReceiveRestApis.Dto;

namespace WarehouseManagement.ReceiveRestApis
{
    public interface IReceiveRestApiAppService : IApplicationService
    {

        /// <summary>
        /// 分页查询接口调用记录
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResultDto<ReceiveRestApiDto>> GetPagingListAsync(PagingReceiveRestApiListInput input);
        /// <summary>
        /// ERP 推送物料主数据至 iWMS。初始化推送、新增、修改、删除共用该接口。
        /// 
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<RestApiResultDto> SyncMatBasicInfos(RestApiReqDto<List<MatBasicInfosDto>> input);
        /// <summary>
        /// ERP 把入库单据推送给 iWMS
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<RestApiResultDto> PushIntoOrder(RestApiReqDto<List<IntoOrderDto>> input);
        /// <summary>
        /// ERP把出库单推送给  iWMS
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<RestApiResultDto> PushOutOrder(RestApiReqDto<List<OutOrderDto>> input);
    }
}
