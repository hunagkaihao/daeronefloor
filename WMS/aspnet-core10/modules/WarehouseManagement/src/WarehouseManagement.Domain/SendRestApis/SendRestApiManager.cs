using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Uow;
using WarehouseManagement.StockTasks;
using WarehouseManagement.Cells;
using WarehouseManagement.StorageBoxs;
using WarehouseManagement.Goodss;
using Newtonsoft.Json;
using WarehouseManagement.ReceiveRestApis.Dto;
using WarehouseManagement.SendRestApis.Dto;
using System.Net.Http;
using Serilog;
using Lion.AbpPro.Extension.Customs.Http;
using Lion.AbpPro.ConfigurationOptions;
using Microsoft.Extensions.Options;
using WarehouseManagement.StockTasks.Aggregates;

namespace WarehouseManagement.SendRestApis
{
    public class SendRestApiManager : SendRestApiDomainService
    {
        private readonly ISendRestApiRepository _sendRestApiRepository;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ERPOptions _eRPOptions;
        //private readonly IDistributedCache<Check> _cache;//设置缓存

        //    public CheckManager(
        //ICheckRepository CheckRepository,
        //IDistributedCache<CheckDto> cache)
        //    {
        //        _CheckRepository = CheckRepository;
        //        _cache = cache;
        //    }
        public string ERPServer { get; set; }
        public string ERPEnable { get; set; }
        public SendRestApiManager(
            ISendRestApiRepository sendRestApiRepository
            , IHttpClientFactory httpClientFactory
            , IOptionsSnapshot<ERPOptions> eRPOptions)
        {
            _sendRestApiRepository = sendRestApiRepository;
            _httpClientFactory = httpClientFactory;
            _eRPOptions = eRPOptions.Value;
            ERPServer = _eRPOptions.Server;
            ERPEnable = _eRPOptions.Enable;
        }

        /// <summary>
        /// 调用ERP入库过账
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task SendAccountIntoOrder(StockTask stockTask)
        {
            try
            {

                RestApiReqDto<List<AccountIntoOrderDto>> restApiReqDto =new RestApiReqDto<List<AccountIntoOrderDto>>();
                restApiReqDto.ReqCode=Guid.NewGuid().ToString();
                List<AccountIntoOrderDto> accountIntoOrderDtos = new List<AccountIntoOrderDto>();
                foreach (var item in stockTask.Details)
                {
                    AccountIntoOrderDto accountIntoOrderDto = new AccountIntoOrderDto()
                    {

                    };
                    accountIntoOrderDtos.Add(accountIntoOrderDto);
                }
                restApiReqDto.Data = accountIntoOrderDtos;
                string ip = "";
                string reqMsg = "";
                string rcptStatus = "1";
                string sendMsg = JsonConvert.SerializeObject(restApiReqDto);
                string url = "";
                //创建调用记录
                var sendRestApi = await CreateAsync(restApiReqDto.ReqCode, "accountIntoOrder", ip, rcptStatus, reqMsg, "", sendMsg, "1"
                    , "", "Rest", url, "TTIWMS", true);
                var response =
                  await _httpClientFactory.PostAsync<RestApiReqDto<List<AccountIntoOrderDto>>, RestApiResultDto>("TTIWMS",
                  $"{ERPServer}/accountIntoOrder", restApiReqDto);
                Log.Information("ERP调用入库过账" + response.Message);
                //return response;
            }
            catch (System.Exception)
            {
                throw;
            }
        }
        /// <summary>
        /// 调用ERP出库过账
        /// </summary>
        /// <param name="stockTask"></param>
        /// <returns></returns>
        public async Task SendAccountOutOrder(StockTask stockTask)
        {
            try
            {

                RestApiReqDto<List<AccountIntoOrderDto>> restApiReqDto = new RestApiReqDto<List<AccountIntoOrderDto>>();
                restApiReqDto.ReqCode = Guid.NewGuid().ToString();
                List<AccountIntoOrderDto> accountIntoOrderDtos = new List<AccountIntoOrderDto>();
                foreach (var item in stockTask.Details)
                {
                    AccountIntoOrderDto accountIntoOrderDto = new AccountIntoOrderDto()
                    {

                    };
                    accountIntoOrderDtos.Add(accountIntoOrderDto);
                }
                restApiReqDto.Data = accountIntoOrderDtos;
                string ip = "";
                string reqMsg = "";
                string rcptStatus = "1";
                string sendMsg = JsonConvert.SerializeObject(restApiReqDto);
                string url = "";
                //创建调用记录
                var sendRestApi = await CreateAsync(restApiReqDto.ReqCode, "accountOutOrder", ip, rcptStatus, reqMsg, "", sendMsg, "1"
                    , "", "Rest", url, "TTIWMS", true);
                var response =
                  await _httpClientFactory.PostAsync<RestApiReqDto<List<AccountIntoOrderDto>>, RestApiResultDto>("TTIWMS",
                  $"{ERPServer}/accountOutOrder", restApiReqDto);
                Log.Information("ERP调用出库过账" + response.Message);
                //return response;
            }
            catch (System.Exception)
            {
                throw;
            }
        }
        #region 增删改
        /// <summary>
        /// 创建
        /// </summary>
        /// <param name="code"></param>
        /// <param name="displayText"></param>
        /// <param name="description"></param>
        public async Task<SendRestApi> CreateAsync(string reqCode, string method, string msgFrom,
            string rcptStatus, string reqMsg, string reqTyp, string sendMsg
            , string sendStatus, string taskCode, string thirdInvokeTyp, string url, string appCode, bool repeatSend)
        {
            var entity = new SendRestApi(reqCode,method,msgFrom,rcptStatus,reqMsg, reqTyp,sendMsg,sendStatus
                ,taskCode,thirdInvokeTyp,url,appCode,repeatSend);
            return await _sendRestApiRepository.InsertAsync(entity);
        }


        public async Task<SendRestApi> UpdateAsync(int id, string reqCode, string method, string msgFrom,
            string rcptStatus, string reqMsg, string reqTyp, string sendMsg
            , string sendStatus, string taskCode, string thirdInvokeTyp, string url, string appCode, bool repeatSend)
        {
            var entity = await _sendRestApiRepository.FindByIdAsync(id);
            if (entity == null)
                throw new UserFriendlyException(message: "记录不存在");
            entity.Update(reqCode, method, msgFrom, rcptStatus, reqMsg, reqTyp, sendMsg, sendStatus
                , taskCode, thirdInvokeTyp, url, appCode, repeatSend);
            return await _sendRestApiRepository.UpdateAsync(entity);
        }
        public async Task DeleteAsync(int id)
        {
            var entity = await _sendRestApiRepository.FindByIdAsync(id);
            if (entity == null)
                throw new UserFriendlyException(message: "记录不存在");
            await _sendRestApiRepository.DeleteAsync(entity);
        }
        #endregion
    }
}
