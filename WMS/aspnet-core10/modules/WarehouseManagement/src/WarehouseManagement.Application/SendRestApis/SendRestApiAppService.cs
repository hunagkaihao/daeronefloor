using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using WarehouseManagement.Goodss;
using WarehouseManagement.Plans;
using WarehouseManagement.ReceiveRestApis.Dto;
using WarehouseManagement.SendRestApis.Dto;

namespace WarehouseManagement.SendRestApis
{
    //[Authorize(WarehouseManagementPermissions.ShelfManagement.Default)]
    public class SendRestApiAppService : WarehouseManagementAppService,
         ISendRestApiAppService //implement the IShelfAppService
    {
        //private readonly IRepository<Shelf, Guid> _shelfRepository;
        /// <summary>
        ///  注意 为了快速直接注入仓库层 规范上是不允许的
        ///  这里注入仓储也只是为了查询分页
        ///  如果是其他的操作全部通过对应manger进行操作
        /// </summary>
        private readonly ISendRestApiRepository _sendRestApiRepository;
        private readonly SendRestApiManager _sendRestApiManager;
        private readonly GoodsManager _goodsManager;
        private readonly PlanManager _planManager;
        private readonly IHttpContextAccessor _contextAccessor;
        public SendRestApiAppService(ISendRestApiRepository sendRestApiRepository, SendRestApiManager sendRestApiManager
            , GoodsManager goodsManager
            , PlanManager planManager
            , IHttpContextAccessor contextAccessor)
        {
            _sendRestApiRepository = sendRestApiRepository;
            _sendRestApiManager = sendRestApiManager;
            _goodsManager = goodsManager;
            _planManager = planManager;
            _contextAccessor = contextAccessor;
        }
        public async Task<PagedResultDto<SendRestApiDto>> GetPagingListAsync(PagingSendRestApiListInput input)
        {

            var result = new PagedResultDto<SendRestApiDto>();
            var totalCount = await _sendRestApiRepository.GetPagingCountAsync(input.Filter);
            result.TotalCount = totalCount;
            if (totalCount <= 0) return result;

            var entities = await _sendRestApiRepository.GetPagingListAsync(input.Filter, input.PageSize,
                input.SkipCount, false);
            result.Items = ObjectMapper.Map<List<SendRestApi>, List<SendRestApiDto>>(entities);
            return result;
       
        }

        

        public async Task<RestApiResultDto> AccountIntoOrder(RestApiReqDto<List<AccountIntoOrderDto>> input)
        {
            try
            {
                string ip = "";
                string reqTye = "accountIntoOrder";
                string reqMsg = "";
                string rcptStatus = "1";
                string sendMsg = JsonConvert.SerializeObject(input);
                string url = "";
                var sendRestApi = await _sendRestApiManager.CreateAsync(input.ReqCode, "accountIntoOrder",ip, rcptStatus, reqMsg,"", sendMsg,"1"
                    ,"","Rest", url,"iwms",true);
            }
            catch (System.Exception)
            {

                throw;
            }


            return new RestApiResultDto("1", "0", "0");
        }

        public async Task<RestApiResultDto> AccountOutOrder(RestApiReqDto<List<AccountOutOrderDto>> input)
        {
            try
            {
                string ip = "";
                string reqMsg = "";
                string rcptStatus = "1";
                string sendMsg = JsonConvert.SerializeObject(input);
                string url = "";
                var sendRestApi = await _sendRestApiManager.CreateAsync(input.ReqCode, "accountOutOrder", ip, rcptStatus, reqMsg, "", sendMsg, "1"
                    , "", "Rest", url, "iwms", true);
            }
            catch (System.Exception)
            {

                throw;
            }


            return new RestApiResultDto("1", "0", "0");
        }
        
    }
}
