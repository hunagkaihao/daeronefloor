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

namespace WarehouseManagement.ReceiveRestApis
{
    //[Authorize(WarehouseManagementPermissions.ShelfManagement.Default)]
    public class ReceiveRestApiAppService : WarehouseManagementAppService,
         IReceiveRestApiAppService //implement the IShelfAppService
    {
        //private readonly IRepository<Shelf, Guid> _shelfRepository;
        /// <summary>
        ///  注意 为了快速直接注入仓库层 规范上是不允许的
        ///  这里注入仓储也只是为了查询分页
        ///  如果是其他的操作全部通过对应manger进行操作
        /// </summary>
        private readonly IReceiveRestApiRepository _receiveRestApiRepository;
        private readonly ReceiveRestApiManager _receiveRestApiManager;
        private readonly GoodsManager _goodsManager;
        private readonly PlanManager _planManager;
        private readonly IHttpContextAccessor _contextAccessor;
        public ReceiveRestApiAppService(IReceiveRestApiRepository receiveRestApiRepository, ReceiveRestApiManager receiveRestApiManager
            , GoodsManager goodsManager
            , PlanManager planManager
            , IHttpContextAccessor contextAccessor)
        {
            _receiveRestApiRepository = receiveRestApiRepository;
            _receiveRestApiManager = receiveRestApiManager;
            _goodsManager = goodsManager;
            _planManager = planManager;
            _contextAccessor = contextAccessor;
        }
        public async Task<PagedResultDto<ReceiveRestApiDto>> GetPagingListAsync(PagingReceiveRestApiListInput input)
        {

            var result = new PagedResultDto<ReceiveRestApiDto>();
            var totalCount = await _receiveRestApiRepository.GetPagingCountAsync(input.Filter);
            result.TotalCount = totalCount;
            if (totalCount <= 0) return result;

            var entities = await _receiveRestApiRepository.GetPagingListAsync(input.Filter, input.PageSize,
                input.SkipCount, false);
            result.Items = ObjectMapper.Map<List<ReceiveRestApi>, List<ReceiveRestApiDto>>(entities);

            return result;

       
        }

        public async Task<RestApiResultDto> SyncMatBasicInfos(RestApiReqDto<List<MatBasicInfosDto>> input)
        {
            try
            {
                string ip = _contextAccessor.HttpContext.Connection.RemoteIpAddress.MapToIPv4().ToString();
                string reqTye = "syncMatBasicInfos";
                string reqMsg = "";
                string rcptStatus = "1";
                string data = JsonConvert.SerializeObject(input);
                //Guid guid =  Guid.Parse(input.ReqCode);
                var rcvRestApi = await _receiveRestApiManager.CreateAsync(input.ReqCode, ip, reqTye, reqMsg, rcptStatus, data);
                foreach (var item in input.Data)
                {
                    if (item.OperType == "A")
                    {
                        //新增物料
                        await _goodsManager.CreateAsync(item.MatCode, item.OwnerCode, item.MatText, item.MatUnit, item.GroWet
                            , item.MatTypCode, item.MatGrpCode, item.AbcFlag, item.MinStkQty, item.MaxStkQty, item.PicUrl, item.AbolishFlag
                            , item.MatStr1, item.MatStr2, item.MatStr3, item.MatStr4, item.MatStr5, item.MatStr6, item.MatStr7, item.MatStr8, item.MatStr9
                            , item.ValidateFlag, item.ValidateRule, item.ValidatePeriod, item.ExpireWarnTime, item.OutPriorTime);
                    }
                    else if (item.OperType == "D")
                    {
                        //删除物料
                    }
                }
            }
            catch (System.Exception)
            {

                throw;
            }
 

            return new RestApiResultDto("1","0","0");
        }
        public async Task<RestApiResultDto> PushIntoOrder(RestApiReqDto<List<IntoOrderDto>> input)
        {
            ReceiveRestApi receiveRestApi=null;
            try
            {
                string ip = _contextAccessor.HttpContext.Connection.RemoteIpAddress.MapToIPv4().ToString();
                string reqTye = "pushIntoOrder";
                string reqMsg = "";
                string rcptStatus = "1";
                string data = JsonConvert.SerializeObject(input);
                //Guid guid =  Guid.Parse(input.ReqCode);
                receiveRestApi = await _receiveRestApiManager.CreateAsync(input.ReqCode, ip, reqTye, reqMsg, rcptStatus, data);
                var intoOrderGroup = input.Data.GroupBy(g => new { g.OperType, g.OrderType, g.OrderNum, g.Priority, g.DateCrtText, g.UserCrt });
                foreach (var item in intoOrderGroup)
                {
                    //创建、修改入库单
                    if (item.Key.OperType == "A")
                    {
                        List<PlanListDto> planLists = new List<PlanListDto>();
                        foreach (var itemA in item.ToList())
                        {
                            PlanListDto planListDto = new PlanListDto()
                            {
                                GoodsCode = itemA.MatCode,
                                GoodsBatchNo = itemA.BatchNum,
                                PlanListQty = Convert.ToDecimal(itemA.MatQty),
                                WarehouseCode = itemA.WhCode,
                                OrderItem = itemA.OrderItem,
                                OrderKeyThird = itemA.OrderKeyThird,
                                OwnerCode = itemA.OwnerCode,
                                TraceCode = itemA.TraceCode,
                                OrderSubType = itemA.OrderSubType,
                                Priority = itemA.Priority,
                                DateExpectIntoText = itemA.DateExpectIntoText,
                                DateGenText = itemA.DateGenText,
                                DateExpireText = itemA.DateExpireText,
                                PackFormat = itemA.PackFormat,
                                QualityStatus = itemA.QualityStatus,
                                BatchNum = itemA.BatchNum,
                                BatchAttr07 = itemA.BatchAttr07,
                                BatchAttr08 = itemA.BatchAttr08,
                                BatchAttr09 = itemA.BatchAttr09,
                                BatchAttr10 = itemA.BatchAttr10,
                                BatchAttr11 = itemA.BatchAttr11,
                                BatchAttr12 = itemA.BatchAttr12,
                                BatchAttr13 = itemA.BatchAttr13,
                                BatchAttr14 = itemA.BatchAttr14,
                                BatchAttr15 = itemA.BatchAttr15,
                                OrderStr1 = itemA.IntoOrderStr1,
                                OrderStr2 = itemA.IntoOrderStr2,
                                OrderStr3 = itemA.IntoOrderStr3,
                                OrderStr4 = itemA.IntoOrderStr4,
                                OrderStr5 = itemA.IntoOrderStr5,
                            };
                            planLists.Add(planListDto);
                        }
                        await _planManager.CreateInOrderAsync(item.Key.OrderType, item.Key.OrderNum, item.Key.DateCrtText, item.Key.UserCrt, item.Key.Priority, 0, null, planLists);
                        //请求设置为已处理
                        receiveRestApi.RcptStatus = "9";
                        await _receiveRestApiRepository.UpdateAsync(receiveRestApi);
                    }
                    //关闭入库单
                    else if (item.Key.OperType == "C")
                    {

                    }
                    //删除入库单
                    else if (item.Key.OperType == "D")
                    {

                    }

                }
                return new RestApiResultDto("1", "0", "0");
            }
            catch (Exception)
            {
                if (receiveRestApi != null)
                {
                    //请求设置为已处理
                    receiveRestApi.RcptStatus = "9";
                    await _receiveRestApiRepository.UpdateAsync(receiveRestApi);
                }
                return new RestApiResultDto("0", "0", "0");
            }
   

        }

        public async Task<RestApiResultDto> PushOutOrder(RestApiReqDto<List<OutOrderDto>> input)
        {
            ReceiveRestApi receiveRestApi = null;
            try
            {
                string ip = _contextAccessor.HttpContext.Connection.RemoteIpAddress.MapToIPv4().ToString();
                string reqTye = "pushOutOrder";
                string reqMsg = "";
                string rcptStatus = "1";
                string data = JsonConvert.SerializeObject(input);
                //Guid guid =  Guid.Parse(input.ReqCode);
                receiveRestApi = await _receiveRestApiManager.CreateAsync(input.ReqCode, ip, reqTye, reqMsg, rcptStatus, data);
                var intoOrderGroup = input.Data.GroupBy(g => new { g.OperType, g.OrderType, g.OrderNum, g.Priority, g.DateCrtText, g.UserCrt });
                foreach (var item in intoOrderGroup)
                {
                    //创建、修改入库单
                    if (item.Key.OperType == "A")
                    {
                        List<PlanListDto> planLists = new List<PlanListDto>();
                        foreach (var itemA in item.ToList())
                        {
                            PlanListDto planListDto = new PlanListDto()
                            {
                                GoodsCode = itemA.MatCode,
                                GoodsBatchNo = itemA.BatchNum,
                                PlanListQty = Convert.ToDecimal(itemA.MatQty),
                                WarehouseCode = itemA.WhCode,
                                OrderItem = itemA.OrderItem,
                                OrderKeyThird = itemA.OrderKeyThird,
                                WaveCode = itemA.WaveCode,
                                CarrierCode = itemA.CarrierCode,
                                ConsigneeCode = itemA.ConsigneeCode,
                                OwnerCode = itemA.OwnerCode,
                                TraceCode = itemA.TraceCode,
                                OrderSubType = itemA.OrderSubType,
                                Priority = itemA.Priority,
                                DateExpectIntoText = itemA.DateExpectOutText,
                                DateGenText = itemA.DateGenText,
                                DateExpireText = itemA.DateExpireText,
                                PackFormat = itemA.PackFormat,
                                QualityStatus = itemA.QualityStatus,
                                BatchNum = itemA.BatchNum,
                                BatchAttr07 = itemA.BatchAttr07,
                                BatchAttr08 = itemA.BatchAttr08,
                                BatchAttr09 = itemA.BatchAttr09,
                                BatchAttr10 = itemA.BatchAttr10,
                                BatchAttr11 = itemA.BatchAttr11,
                                BatchAttr12 = itemA.BatchAttr12,
                                BatchAttr13 = itemA.BatchAttr13,
                                BatchAttr14 = itemA.BatchAttr14,
                                BatchAttr15 = itemA.BatchAttr15,
                                BoxCode = itemA.BoxCode,
                                OrderStr1 = itemA.OutOrderStr1,
                                OrderStr2 = itemA.OutOrderStr2,
                                OrderStr3 = itemA.OutOrderStr3,
                                OrderStr4 = itemA.OutOrderStr4,
                                OrderStr5 = itemA.OutOrderStr5,
                                OrderStr6 = itemA.OutOrderStr6,
                                OrderStr7 = itemA.OutOrderStr7,
                                OrderStr8 = itemA.OutOrderStr8,
                                OrderStr9 = itemA.OutOrderStr9,
                                OrderStr10 = itemA.OutOrderStr10,
                            };
                            planLists.Add(planListDto);
                        }
                        await _planManager.CreateOutOrderAsync(item.Key.OrderType, item.Key.OrderNum, item.Key.DateCrtText, item.Key.UserCrt, item.Key.Priority, 0, null, planLists);
                        //请求设置为已处理
                        receiveRestApi.RcptStatus = "9";
                        await _receiveRestApiRepository.UpdateAsync(receiveRestApi);
                    }
                    //关闭入库单
                    else if (item.Key.OperType == "C")
                    {

                    }
                    //删除入库单
                    else if (item.Key.OperType == "D")
                    {

                    }

                }
                return new RestApiResultDto("1", "0", "0");
            }
            catch (Exception)
            {
                if (receiveRestApi != null)
                {
                    //请求设置为已处理
                    receiveRestApi.RcptStatus = "9";
                    await _receiveRestApiRepository.UpdateAsync(receiveRestApi);
                }
                return new RestApiResultDto("0", "0", "0");
            }


        }

    }
}
