using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Autofac;
using Lion.AbpPro.ConfigurationOptions;
using Lion.AbpPro.Extension.Customs.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Serilog;
using Volo.Abp.Domain.Repositories;
using WarehouseManagement.AgvTasks.Dto;
using WarehouseManagement.SendRestApis;
using WarehouseManagement.StockTasks;
using WarehouseManagement.StockTasks.Aggregates;
using WarehouseManagement.StockTasks.Dto;
using WarehouseManagement.StorageBoxs.Aggregates;
using WarehouseManagement.Warehouses.Aggregates;
using static WarehouseManagement.AgvTasks.Dto.Resultfree4free6serialDto;

namespace WarehouseManagement.AgvTasks
{
    public class YongYouApiManager : AgvTaskDomainService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IYyPushRepository _yyPushRepository;
        private readonly IServiceProvider _serviceProvider;
        private readonly IDefaultLocationRepository defaultLocationRepository;

        /// <summary>本地 U8 网关根地址（API/Login、Storage/Get 等）</summary>
        private const string U8LocalGatewayBaseUrl = "http://192.168.1.9:7066";

        //保存token
        //private string Token;

        public YongYouApiManager(IHttpClientFactory httpClientFactory, IOptionsSnapshot<AGVOptions> aGVOptions, 
            IYyPushRepository yyPushRepository, IServiceProvider serviceProvider, IDefaultLocationRepository defaultLocationRepository)
        {
            _httpClientFactory = httpClientFactory;
                _yyPushRepository = yyPushRepository;
            _serviceProvider = serviceProvider;
            this.defaultLocationRepository = defaultLocationRepository;
        }
        ///登录
        public async Task<YongYouLoginResDto> LoginAsync_aban()
        {
            Log.Information("开始登录YongYongUp");

            var response =
            //await _httpClientFactory.GetAsync<YongYouLoginResDto>("TTWMS",
            //$"https://api.yonyouup.com/system/token?from_account=Albert_Yu&app_key=opa68cc495197132aeb&app_secret=ed9dce4f1dec465b82bb6e6db8b02d80");
            //测试
            await _httpClientFactory.GetAsync<YongYouLoginResDto>("TTWMS",
            $"https://api.yonyouup.com/system/token?from_account=WtooU8&app_key=opa99ff0e84f641045f&app_secret=050156005c854d698c3384164d16364c");
            if (response.Errcode != "0")
            {
                Log.Information("登录失败原因:"+response.Errmsg);
                throw new Exception("添加调拨单失败");
            }

            return response;
        }

        public async Task<YongYouLoginResDto> LoginAsync()
        {



            Log.Information("开始登录YongYongUp");

            string u8key = "";
            // 查询数据库中DefaultLocation表中LocationName等于name的数据
            var defaultu8key = await defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "U8KEY");

            if (defaultu8key != null)
            {
                // 如果找到匹配的数据，则返回LocationCode
                u8key= defaultu8key.LocationCode;
            }


            string u8secret = "";
            // 查询数据库中DefaultLocation表中LocationName等于name的数据
            var defaultu8secret = await defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "U8SECRET");

            if (defaultu8secret != null)
            {
                // 如果找到匹配的数据，则返回LocationCode
                u8secret = defaultu8secret.LocationCode;
            }

            var response = 
            await _httpClientFactory.GetAsync<YongYouLoginResDto>("TTWMS",
            $"https://api.yonyouup.com/system/token?from_account=WtooU8&app_key={u8key}&app_secret={u8secret}");
            if (response.Errcode != "0")
            {
                Log.Information("登录失败原因:" + response.Errmsg);
                throw new Exception("添加调拨单失败");
            }

            return response;
        }

        /// <summary>
        /// 添加调拨单1  出库的时候 自己根据参数 创建类来调用
        /// https://open.yonyouup.com/apiCenter/transvouch_add 
        /// </summary>api/transvouch/add 
        /// <param name="reqCode"></param>
        /// <returns></returns>
        public async Task<ResultYongYouDto> AddAsync(YongYouReqDto youReq)
        {
            Log.Information("开始通知YongYongUp添加调拨单");
            YongYouLoginResDto resDto = await LoginAsync();
            YongYouGetTradeIdDto tradeIdDto = await GetTradeidAsync();
            //YongYouReqDto youReqDto = new();

            var response =
            await _httpClientFactory.PostAsync<YongYouReqDto, ResultYongYouDto>("TTWMS",
            $"https://api.yonyouup.com/api/transvouch/add?from_account=WtooU8&to_account=WtooU8&app_key={resDto.Token.AppKey}&token={resDto.Token.Id}&tradeid={tradeIdDto.Trade.Id}&ds_sequence=1", youReq);
            //三秒后查询结果
            await Task.Delay(3000); // 等待三秒




            /* 在上一面一步的后面 已经做了
            if (response.Errcode == null)
            {
                var result = await _httpClientFactory.GetAsync<ResultYongYouDto>("TTWMS",
                $"{response.Url}");
                if (result.Errcode != "0" && result.Errcode != null)
                {
                    Log.Information("添加调拨单失败原因:" + result.Errmsg);
                   // throw new Exception("添加调拨单失败");
                }
            }
            else
            {
                Log.Information("添加调拨单失败原因:" + response.Errmsg);
                //throw new Exception("添加调拨单失败");
            }
            */


            return response;
        }


        /// <summary>
        /// 出入库添加调拨单2  pda入库的时候 直接调用
        /// https://open.yonyouup.com/apiCenter/transvouch_add 
        /// </summary>api/transvouch/add 
        /// <param name="reqCode"></param>
        /// <returns></returns>
        ///
        /*
        public async Task<ResultYongYouDto> AddAsync(StockTask task, List<StorageBoxDetail> Details)
        {
            Log.Information("开始通知YongYongUp添加调拨单");
            YongYouLoginResDto resDto = await LoginAsync();
            YongYouGetTradeIdDto tradeIdDto = await GetTradeidAsync();
            YongYouReqDto youReqDto = new();

            youReqDto.transvouch.odepcode = task.StartCellCode;
            youReqDto.transvouch.owhcode = task.StartCellCode;
            youReqDto.transvouch.ordcode = task.StartCellCode;
            youReqDto.transvouch.irdcode = task.EndCellCode;
            youReqDto.transvouch.idepcode = task.EndCellCode;
            youReqDto.transvouch.iwhcode = task.EndCellCode;
            youReqDto.transvouch.date = DateTime.Now.ToString();

            foreach (StorageBoxDetail detail in Details)
            {
                EntryDto entryDto = new();
                entryDto.quantity = detail.Quantity.ToString();
                entryDto.inventorycode = detail.GoodsCode;
                entryDto.inventoryname = detail.GoodsName;
                entryDto.free4 = detail.GoodsProperty2;
                entryDto.irowno = detail.GoodsProperty1 + "W" + detail.GoodsProperty2;
                youReqDto.transvouch.entry.Add(entryDto);
            }







            var response =
            await _httpClientFactory.PostAsync<YongYouReqDto, ResultYongYouDto>("TTWMS",
            $"https://api.yonyouup.com/api/transvouch/add?from_account=WtooU8&to_account=WtooU8&app_key={resDto.Token.AppKey}&token={resDto.Token.Id}&tradeid={tradeIdDto.Trade.Id}&ds_sequence=1", youReqDto);
            //三秒后查询结果
            await Task.Delay(3000); // 等待三秒
            if (response.Errcode != null)
            {
                var result = await _httpClientFactory.GetAsync<ResultYongYouDto>("TTWMS",
                $"{response.Url}");
                if (result.Errcode != null)
                {
                    Log.Information("添加调拨单失败原因:" + result.Errmsg);
                    throw new Exception("添加调拨单失败");
                }
            }
            else
            {
                Log.Information("添加调拨单失败原因:" + response.Errmsg);
                throw new Exception("添加调拨单失败");
            }

            return response;
        }

        */




        /// <summary>
        /// 获取调拨单
        /// </summary>api/transvouch/add 
        /// <param name="reqCode"></param>
        /// <returns></returns>
        public async Task<YongYouGetTaskDto> GetAsync(string TradeId)
        {
            Log.Information("开始YongYongUp获取调拨单");
            YongYouLoginResDto resDto = await LoginAsync();
            //YongYouGetTradeIdDto tradeIdDto = await GetTradeidAsync();
            YongYouReqDto youReqDto = new();
            //youReqDto.Transvouch.Idepcode = reqCode;
            var response =
  await _httpClientFactory.GetAsync<YongYouGetTaskDto>("TTWMS",
  $"https://api.yonyouup.com/api/transvouch/get?from_account=WtooU8&to_account=WtooU8&app_key={resDto.Token.AppKey}&token={resDto.Token.Id}&id={TradeId}&ds_sequence=1");
            if(response.Errcode != "0" && response.Errcode != null)
            {
                Log.Information("获取调拨单失败原因:" + response.Errmsg);
                throw new Exception("获取调拨单失败");
            }

            return response;
        }

        /// <summary>
        /// 获取交易识别码tradeid
        /// </summary>api/transvouch/add 
        /// <param name="reqCode"></param>
        /// <returns></returns>
        public async Task<YongYouGetTradeIdDto> GetTradeidAsync()
        {
            YongYouLoginResDto resDto = await LoginAsync();
            Log.Information("开始获取YongYongUp交易识别码");
            var response =
  await _httpClientFactory.GetAsync<YongYouGetTradeIdDto>("TTWMS",
  $"https://api.yonyouup.com/system/tradeid?from_account=WtooU8&app_key={resDto.Token.AppKey}&token={resDto.Token.Id}");
            if (response.Errcode != "0")
            {
                Log.Information("获取交易识别码失败原因:" + response.Errmsg);
                throw new Exception("获取交易识别码失败");
            }
            return response;
        }

        private async Task<(string AppKey, string AppSecret)> GetU8AppKeySecretAsync()
        {
            string u8key = "";
            var defaultu8key = await defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "U8KEY");
            if (defaultu8key != null)
                u8key = defaultu8key.LocationCode;

            string u8secret = "";
            var defaultu8secret = await defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "U8SECRET");
            if (defaultu8secret != null)
                u8secret = defaultu8secret.LocationCode;

            return (u8key, u8secret);
        }

        private static string ParseU8LocalLoginToken(string responseBody)
        {
            if (string.IsNullOrWhiteSpace(responseBody)) return null;
            try
            {
                var jo = JObject.Parse(responseBody);
                var success = jo["success"];
                if (success != null && success.Type == JTokenType.Boolean && !(bool)success)
                    return null;
                // 本地网关成功时可能为 code:1、msg:"Ok"，不能要求 code==0

                var data = jo["data"];
                if (data != null && data.Type == JTokenType.String)
                    return data.ToString();
                if (data != null && data.Type == JTokenType.Object)
                {
                    var t = data["token"] ?? data["Token"] ?? data["accessToken"] ?? data["AccessToken"];
                    if (t != null && t.Type != JTokenType.Null) return t.ToString();
                }

                var root = jo["token"] ?? jo["Token"] ?? jo["accessToken"] ?? jo["AccessToken"];
                if (root != null && root.Type != JTokenType.Null) return root.ToString();
            }
            catch
            {
            }
            return null;
        }

        //通过 仓库编码、物料编码、批号、供应商 获取 free4、free6、serial（调用 Storage/Get）
        public async Task<DataItem> Gefree4free6serialAsync(string owhcode, string goodsCode, string batchcode, string supplier)
        {
            try
            {
                Log.Information("U8推送过程：通过 仓库编码、物料编码、批号、供应商 获取 free4、free6、serial");

                var (appKey, appSecret) = await GetU8AppKeySecretAsync();
                if (string.IsNullOrWhiteSpace(appKey) || string.IsNullOrWhiteSpace(appSecret))
                {
                    Log.Information("U8KEY/U8SECRET 未配置，无法登录本地 U8 网关");
                    return new DataItem() { serial = "请求失败，未查询到", cFree6 = "未查询到", cFree4 = "未查询到" };
                }

                using var client = new HttpClient();
                client.Timeout = TimeSpan.FromSeconds(15);

                var loginReq = new U8LocalLoginRequestDto { AppKey = appKey, AppSecret = appSecret };
                var loginJson = JsonConvert.SerializeObject(loginReq);
                var loginContent = new StringContent(loginJson, Encoding.UTF8, "application/json");
                var loginResp = await client.PostAsync($"{U8LocalGatewayBaseUrl}/API/Login", loginContent);
                var loginBody = await loginResp.Content.ReadAsStringAsync();
                if (!loginResp.IsSuccessStatusCode)
                {
                    Log.Information($"本地 U8 登录 HTTP 失败 {(int)loginResp.StatusCode}: {loginBody}");
                    return new DataItem() { serial = "请求失败，未查询到", cFree6 = "未查询到", cFree4 = "未查询到" };
                }

                var bearerToken = ParseU8LocalLoginToken(loginBody);
                if (string.IsNullOrWhiteSpace(bearerToken))
                {
                    Log.Information($"本地 U8 登录未解析到 token，响应: {loginBody}");
                    return new DataItem() { serial = "请求失败，未查询到", cFree6 = "未查询到", cFree4 = "未查询到" };
                }

                var request = new HttpRequestMessage(HttpMethod.Get, $"{U8LocalGatewayBaseUrl}/Storage/Get");
                request.Headers.TryAddWithoutValidation("cWhCode", owhcode);
                request.Headers.TryAddWithoutValidation("cinvCode", goodsCode);
                request.Headers.TryAddWithoutValidation("cBatch", batchcode);
                request.Headers.TryAddWithoutValidation("suppliers", supplier);
                request.Headers.TryAddWithoutValidation("Authorization", $"Bearer {bearerToken}");

                var response = await client.SendAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    var responseDto = JsonConvert.DeserializeObject<StorageGetFree4Free6SerialResponseDto>(responseBody);
                    if (responseDto != null && responseDto.success && responseDto.data != null)
                    {
                        var item = responseDto.data;
                        Log.Information($"通过 仓库、物料、批号、供应商 获取：Serial: {item.serial}, cFree6: {item.cFree6}, cFree4: {item.cFree4}");
                        return new DataItem() { serial = item.serial, cFree6 = item.cFree6, cFree4 = item.cFree4 };
                    }
                    return new DataItem() { serial = "", cFree6 = "", cFree4 = "" };
                }
                else
                {
                    Console.WriteLine("请求失败: " + response.ReasonPhrase);
                    return new DataItem() { serial = "异常，未查询到", cFree6 = "异常，未查询到", cFree4 = "异常，未查询到" };
                }
            }
            catch (Exception ex)
            {
                
                Log.Information("请求失败:: " + ex.Message);
                return new DataItem() { serial = "请求失败，未查询到", cFree6 = "未查询到", cFree4 = "未查询到" };
            }
          

        }


        //pc端出库
        /*
        public async Task PcOut_PushToTransferOrderAsync_aban(GoodsOutDto storageBoxDetails, string ProcessStatusCode, string MaterialStatusCode)
        {
            // 将推送到调拨单的代码放在这里，并将其改为异步操作
            // 包括调用U8推送接口和处理返回值的逻辑
            // 最后将结果插入推送表中

            //添加调拨单1
            YongYouReqDto youReqDto = new();


            //热处理agv入库   转出部门21 热处理   转入部门21 热处理      ；   热处理线边110——>待基准面-线边仓120

            //基准面调用料    转出部门21 热处理   转入部门22 基准面车间  ；   待基准面-线边仓120——基准面-线边仓111

            //出入库类别编码 ： 306入库   206出库


            //目前就俩种情况  使用热处理的 入库 ；使用 基准面的  出库 

            //①使用热处理的 入库  == 当调出仓库等于 ”热处理线边库 “     调入仓库等于 ”热处理完工库“  

            //②使用 基准面的  出库  ==  当调出仓库等于 ”热处理完工库 “     调入仓库等于 ”基准面线边库“  


            if (storageBoxDetails.OutWarehouse == "热处理完工库" && storageBoxDetails.InWarehouse == "基准面线边库")
            {
                youReqDto.transvouch.odepcode = "21";   //转出部门
                youReqDto.transvouch.owhcode = "120";    //转出仓库编号
                youReqDto.transvouch.ordcode = "206";    //出库类别编码

                youReqDto.transvouch.idepcode = "22";    //转入部门
                youReqDto.transvouch.iwhcode = "111";    //转入仓库编码
                youReqDto.transvouch.irdcode = "306";    //入库类别编码

                youReqDto.transvouch.date = DateTime.Now.ToString();
                youReqDto.transvouch.memory = $"AGV(调用料)-{ProcessStatusCode}-{MaterialStatusCode}";
                youReqDto.transvouch.csource = "1";


                var ffs = await Gefree4free6serialAsync("120", storageBoxDetails.GoodsCode, storageBoxDetails.GoodsProperty1, storageBoxDetails.GoodsProperty1);


                EntryDto entryDto = new();
                entryDto.inventorycode = storageBoxDetails.GoodsCode; //物料编码
                entryDto.free4 = ffs.cFree4;
                entryDto.free6 = ffs.cFree6;
                entryDto.serial = ffs.serial;
                //entryDto.serial = storageBoxDetails.GoodsProperty1 + "W" + storageBoxDetails.GoodsProperty2;   //批号w供应商
                entryDto.quantity = storageBoxDetails.Quantity.ToString();
                entryDto.cmassunitname = "只";
                entryDto.irowno = "1";

                youReqDto.transvouch.entry.Add(entryDto);



                var res = await AddAsync(youReqDto);
                Log.Information("调用U8推送接口参数：" + JsonConvert.SerializeObject(youReqDto));
                //查看有没有调用成功
                Log.Information($"U8推送返回值：Errcode:{res.Errcode},Errmsg:{res.Errmsg},url:{res.Url}");




                string suc;
                if (res.Errcode == null)
                {
                    var result = await _httpClientFactory.GetAsync<ResultYongYouDto>("TTWMS",
                    $"{res.Url}");
                    if (result.Errcode != "0" && result.Errcode != null)
                    {
                        suc = "false,②PC基准面叫料出库，添加调拨单失败原因:" + result.Errmsg;
                        Log.Information("添加调拨单失败原因:" + result.Errmsg);
                        // throw new Exception("添加调拨单失败");
                    }
                    else
                    {
                        suc = "true,PC基准面叫料出库，添加调拨单成功,Errmsg:" + result.Errmsg + ",查询调拨单Id:" + result.Id;
                        Log.Information("添加调拨单成功,Errmsg:" + result.Errmsg + ",查询调拨单Id:" + result.Id);
                    }
                }
                else
                {
                    suc = "false,①PC基准面叫料出库，添加调拨单失败原因:" + res.Errmsg;
                    Log.Information("添加调拨单失败原因:" + res.Errmsg);
                    //throw new Exception("添加调拨单失败");
                }


                //添加到推送表
                var newPush = new YyPush
                {
                    Parameters = JsonConvert.SerializeObject(youReqDto),
                    ReturnValue = $"U8推送返回值：Errcode:{res.Errcode},Errmsg:{res.Errmsg},url:{res.Url}",
                    Succeed = suc,
                    PushTime = DateTime.Now.ToString(),
                };

                try
                {
                    // 调用异步插入方法
                    await _yyPushRepository.InsertAsync(newPush, true);
                    


                }
                catch (Exception ex)
                {
                    // 处理异常，可以记录日志或者进行其他操作
                    Log.Error($"An error occurred while inserting data: {ex.Message}");
                    // 可以选择抛出异常或者进行其他处理
                }



            }


            //pc端热处理叫料出库




        }
        */
        
        public async Task PcOut_PushToTransferOrderAsync(GoodsOutDto storageBoxDetails, string ProcessStatusCode, string MaterialStatusCode)
        {
            // 将推送到调拨单的代码放在这里，并将其改为异步操作
            // 包括调用U8推送接口和处理返回值的逻辑
            // 最后将结果插入推送表中

            //添加调拨单1
            YongYouReqDto youReqDto = new();


            //热处理agv入库   ；   热处理线边110——>待基准面-线边仓120

            //基准面调用料    ；   待基准面-线边仓120——>基准面-线边仓111

            //出入库类别编码 ： 306入库   206出库


            //目前就俩种情况  使用热处理的 入库 ；使用 基准面的  出库 

            //①使用热处理的 入库  == 当调出仓库等于 ”热处理线边库 “     调入仓库等于 ”热处理完工库“  

            //②使用 基准面的  出库  ==  当调出仓库等于 ”热处理完工库 “     调入仓库等于 ”基准面线边库“  


            //获取部门编号
            string u8dep = "";
            // 查询数据库中DefaultLocation表中LocationName等于name的数据
            var defaultu8dep = await defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "部门编号");

            if (defaultu8dep != null)
            {
                // 如果找到匹配的数据，则返回LocationCode
                u8dep = defaultu8dep.LocationCode;
            }


            //获取热处理线边仓编码
            string u8rcl= "";
            // 查询数据库中DefaultLocation表中LocationName等于name的数据
            var defaultu8rcl = await defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "热处理线边仓编码");

            if (defaultu8rcl != null)
            {
                // 如果找到匹配的数据，则返回LocationCode
                u8rcl = defaultu8rcl.LocationCode;
            }


            //获取待基准面线边仓编码
            string u8djzm = "";
            // 查询数据库中DefaultLocation表中LocationName等于name的数据
            var defaultu8djzm = await defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "待基准面线边仓编码");

            if (defaultu8djzm != null)
            {
                // 如果找到匹配的数据，则返回LocationCode
                u8djzm = defaultu8djzm.LocationCode;
            }

            //获取基准面线边仓编码
            string u8jzm = "";
            // 查询数据库中DefaultLocation表中LocationName等于name的数据
            var defaultu8jzm = await defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "基准面线边仓编码");

            if (defaultu8jzm != null)
            {
                // 如果找到匹配的数据，则返回LocationCode
                u8jzm = defaultu8jzm.LocationCode;
            }


            //获取入库类别编码
            string u8rk = "";
            // 查询数据库中DefaultLocation表中LocationName等于name的数据
            var defaultu8rk = await defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "入库类别编码");

            if (defaultu8rk != null)
            {
                // 如果找到匹配的数据，则返回LocationCode
                u8rk = defaultu8rk.LocationCode;
            }


            //获取出库类别编码
            string u8ck = "";
            // 查询数据库中DefaultLocation表中LocationName等于name的数据
            var defaultu8ck = await defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "出库类别编码");

            if (defaultu8ck != null)
            {
                // 如果找到匹配的数据，则返回LocationCode
                u8ck = defaultu8ck.LocationCode;
            }




            if (storageBoxDetails.OutWarehouse == "热处理完工库" && storageBoxDetails.InWarehouse == "基准面线边库")
            {
                youReqDto.transvouch.odepcode = u8dep;   //转出部门
                youReqDto.transvouch.owhcode = u8djzm;    //转出仓库编号
                youReqDto.transvouch.ordcode = u8ck;    //出库类别编码

                youReqDto.transvouch.idepcode = u8dep;    //转入部门
                youReqDto.transvouch.iwhcode = u8jzm;    //转入仓库编码
                youReqDto.transvouch.irdcode = u8rk;    //入库类别编码

                youReqDto.transvouch.date = DateTime.Now.ToString();
                youReqDto.transvouch.memory = $"AGV(调用料)-{ProcessStatusCode}-{MaterialStatusCode}";
     


                var ffs = await Gefree4free6serialAsync("120", storageBoxDetails.GoodsCode, storageBoxDetails.GoodsProperty1, storageBoxDetails.GoodsProperty1);
                if (ffs.cFree4==null || ffs.cFree6 == null)
                {
                    EntryDto entryDto = new();
                    entryDto.inventorycode = storageBoxDetails.GoodsCode; //物料编码
                    entryDto.serial = ffs.serial;
                    entryDto.quantity = storageBoxDetails.Quantity.ToString();

                    youReqDto.transvouch.entry.Add(entryDto);
                }
                else
                {
                    EntryDto entryDto = new();
                    entryDto.inventorycode = storageBoxDetails.GoodsCode; //物料编码
                    entryDto.free4 = ffs.cFree4;
                    entryDto.free6 = ffs.cFree6;
                    entryDto.serial = ffs.serial;
                    entryDto.quantity = storageBoxDetails.Quantity.ToString();

                    youReqDto.transvouch.entry.Add(entryDto);
                }

               



                var res = await AddAsync(youReqDto);
                Log.Information("调用U8推送接口参数：" + JsonConvert.SerializeObject(youReqDto));
                //查看有没有调用成功
                Log.Information($"U8推送返回值：Errcode:{res.Errcode},Errmsg:{res.Errmsg},url:{res.Url}");




                string suc;
                if (res.Errcode == null)
                {
                    var result = await _httpClientFactory.GetAsync<ResultYongYouDto>("TTWMS",
                    $"{res.Url}");
                    if (result.Errcode != "0" && result.Errcode != null)
                    {
                        suc = "false,②PC基准面叫料出库，添加调拨单失败原因:" + result.Errmsg;
                        Log.Information("添加调拨单失败原因:" + result.Errmsg);
                        // throw new Exception("添加调拨单失败");
                    }
                    else
                    {
                        suc = "true,PC基准面叫料出库，添加调拨单成功,Errmsg:" + result.Errmsg + ",查询调拨单Id:" + result.Id;
                        Log.Information("添加调拨单成功,Errmsg:" + result.Errmsg + ",查询调拨单Id:" + result.Id);
                    }
                }
                else
                {
                    suc = "false,①PC基准面叫料出库，添加调拨单失败原因:" + res.Errmsg;
                    Log.Information("添加调拨单失败原因:" + res.Errmsg);
                    //throw new Exception("添加调拨单失败");
                }


                //添加到推送表
                var newPush = new YyPush
                {
                    Parameters = JsonConvert.SerializeObject(youReqDto),
                    ReturnValue = $"U8推送返回值：Errcode:{res.Errcode},Errmsg:{res.Errmsg},url:{res.Url}",
                    Succeed = suc,
                    PushTime = DateTime.Now.ToString(),
                };

                try
                {
                    // 调用异步插入方法
                    await _yyPushRepository.InsertAsync(newPush, true);



                }
                catch (Exception ex)
                {
                    // 处理异常，可以记录日志或者进行其他操作
                    Log.Error($"An error occurred while inserting data: {ex.Message}");
                    // 可以选择抛出异常或者进行其他处理
                }



            }


        }


        //pda端出库
        public async Task PdaOut_PushToTransferOrderAsync(StorageBoxDetail storageboxdetailss, GoodsOutDto storageBoxDetails)
        {
            
            YongYouReqDto youReqDto = new();


            //获取部门编号
            string u8dep = "";
            // 查询数据库中DefaultLocation表中LocationName等于name的数据
            var defaultu8dep = await defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "部门编号");

            if (defaultu8dep != null)
            {
                // 如果找到匹配的数据，则返回LocationCode
                u8dep = defaultu8dep.LocationCode;
            }


            //获取热处理线边仓编码
            string u8rcl = "";
            // 查询数据库中DefaultLocation表中LocationName等于name的数据
            var defaultu8rcl = await defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "热处理线边仓编码");

            if (defaultu8rcl != null)
            {
                // 如果找到匹配的数据，则返回LocationCode
                u8rcl = defaultu8rcl.LocationCode;
            }


            //获取待基准面线边仓编码
            string u8djzm = "";
            // 查询数据库中DefaultLocation表中LocationName等于name的数据
            var defaultu8djzm = await defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "待基准面线边仓编码");

            if (defaultu8djzm != null)
            {
                // 如果找到匹配的数据，则返回LocationCode
                u8djzm = defaultu8djzm.LocationCode;
            }

            //获取基准面线边仓编码
            string u8jzm = "";
            // 查询数据库中DefaultLocation表中LocationName等于name的数据
            var defaultu8jzm = await defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "基准面线边仓编码");

            if (defaultu8jzm != null)
            {
                // 如果找到匹配的数据，则返回LocationCode
                u8jzm = defaultu8jzm.LocationCode;
            }


            //获取入库类别编码
            string u8rk = "";
            // 查询数据库中DefaultLocation表中LocationName等于name的数据
            var defaultu8rk = await defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "入库类别编码");

            if (defaultu8rk != null)
            {
                // 如果找到匹配的数据，则返回LocationCode
                u8rk = defaultu8rk.LocationCode;
            }


            //获取出库类别编码
            string u8ck = "";
            // 查询数据库中DefaultLocation表中LocationName等于name的数据
            var defaultu8ck = await defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "出库类别编码");

            if (defaultu8ck != null)
            {
                // 如果找到匹配的数据，则返回LocationCode
                u8ck = defaultu8ck.LocationCode;
            }

            //pda出库
            if (storageBoxDetails.OutWarehouse == "热处理完工库" && storageBoxDetails.InWarehouse == "基准面线边库")
            {
                youReqDto.transvouch.odepcode = u8dep;   //转出部门
                youReqDto.transvouch.owhcode = u8djzm;    //转出仓库编号
                youReqDto.transvouch.ordcode = u8ck;    //出库类别编码

                youReqDto.transvouch.idepcode = u8dep;    //转入部门
                youReqDto.transvouch.iwhcode = u8jzm;    //转入仓库编码
                youReqDto.transvouch.irdcode = u8rk;    //入库类别编码

                youReqDto.transvouch.date = DateTime.Now.ToString();
                youReqDto.transvouch.memory = $"AGV(调用料)-{storageboxdetailss.ProcessStatusCode}-{storageboxdetailss.MaterialStatusCode}";
  


                //通过 转出仓库编号、物料编码、批号、供应商  获取到 free4 、free6 、serial 三个参数
                var ffs = await Gefree4free6serialAsync("120", storageboxdetailss.GoodsCode.ToString(), storageboxdetailss.GoodsProperty1, storageboxdetailss.GoodsProperty2);


                if (ffs.cFree4 == null || ffs.cFree6 == null)
                {
                    EntryDto entryDto = new();
                    entryDto.inventorycode = storageBoxDetails.GoodsCode; //物料编码
                    entryDto.serial = ffs.serial;
                    entryDto.quantity = storageBoxDetails.Quantity.ToString();
                    youReqDto.transvouch.entry.Add(entryDto);
                }
                else
                {
                    EntryDto entryDto = new();
                    entryDto.inventorycode = storageBoxDetails.GoodsCode; //物料编码
                    entryDto.free4 = ffs.cFree4;
                    entryDto.free6 = ffs.cFree6;
                    entryDto.serial = ffs.serial;
                    entryDto.quantity = storageBoxDetails.Quantity.ToString();
                    youReqDto.transvouch.entry.Add(entryDto);
                }

                var res = await AddAsync(youReqDto);
                Log.Information("调用U8推送接口参数：" + JsonConvert.SerializeObject(youReqDto));
                //查看有没有调用成功
                Log.Information($"U8推送返回值：Errcode:{res.Errcode},Errmsg:{res.Errmsg},url:{res.Url}");




                string suc;
                if (res.Errcode == null)
                {
                    var result = await _httpClientFactory.GetAsync<ResultYongYouDto>("TTWMS",
                    $"{res.Url}");
                    if (result.Errcode != "0" && result.Errcode != null)
                    {
                        suc = "false,②Pda基准面叫料出库，添加调拨单失败原因:" + result.Errmsg;
                        Log.Information("添加调拨单失败原因:" + result.Errmsg);
                        // throw new Exception("添加调拨单失败");
                    }
                    else
                    {
                        suc = "true,Pda基准面叫料出库，添加调拨单成功,Errmsg:" + result.Errmsg + ",查询调拨单Id:" + result.Id;
                        Log.Information("添加调拨单成功,Errmsg:" + result.Errmsg + ",查询调拨单Id:" + result.Id);
                    }
                }
                else
                {
                    suc = "false,①Pda基准面叫料出库，添加调拨单失败原因:" + res.Errmsg;
                    Log.Information("添加调拨单失败原因:" + res.Errmsg);
                    //throw new Exception("添加调拨单失败");
                }


                //添加到推送表
                var newPush = new YyPush
                {
                    Parameters = JsonConvert.SerializeObject(youReqDto),
                    ReturnValue = $"U8推送返回值：Errcode:{res.Errcode},Errmsg:{res.Errmsg},url:{res.Url}",
                    Succeed = suc,
                    PushTime = DateTime.Now.ToString(),
                };

                await _yyPushRepository.InsertAsync(newPush, true);



            }


        }


        //pda端入库
        public async Task PdaIn_PushToTransferOrderAsync_aban(StorageBoxDetail storageboxdetailss,string outWarehouse,string inWarehouse)
        {

            //添加调拨单1
            YongYouReqDto youReqDto = new();


            //pda创建入库

            if (outWarehouse == "热处理线边库" && inWarehouse == "热处理完工库")
            {
                youReqDto.transvouch.odepcode = "21";   //转出部门
                youReqDto.transvouch.owhcode = "110";    //转出仓库编号
                youReqDto.transvouch.ordcode = "206";    //出库类别编码

                youReqDto.transvouch.idepcode = "21";    //转入部门
                youReqDto.transvouch.iwhcode = "120";    //转入仓库编码
                youReqDto.transvouch.irdcode = "306";    //入库类别编码

                youReqDto.transvouch.date = DateTime.Now.ToString();
                youReqDto.transvouch.memory = $"AGV(调用料)-{storageboxdetailss.ProcessStatusCode}-{storageboxdetailss.MaterialStatusCode}";
                youReqDto.transvouch.csource = "1";

                //通过 《转出仓库编号、物料编码、批号、供应商》  获取到 《free4 、free6 、serial》 三个参数
                var ffs = await Gefree4free6serialAsync("110", storageboxdetailss.GoodsCode.ToString(), storageboxdetailss.GoodsProperty1, storageboxdetailss.GoodsProperty2);


                EntryDto entryDto = new();
                entryDto.inventorycode = storageboxdetailss.GoodsCode.ToString();  //物料编码
                entryDto.free4 = ffs.cFree4;
                entryDto.free6 = ffs.cFree6;
                entryDto.serial = ffs.serial;
                // entryDto.serial = storageboxdetailss.GoodsProperty1 + "W" + storageboxdetailss.GoodsProperty2;   //批号w供应商
                entryDto.quantity = storageboxdetailss.Quantity.ToString();
                
      

                youReqDto.transvouch.entry.Add(entryDto);

                var res = await AddAsync(youReqDto);
                Log.Information("调用U8推送接口参数：" + JsonConvert.SerializeObject(youReqDto));
                //查看有没有调用成功
                Log.Information($"U8推送返回值：Errcode:{res.Errcode},Errmsg:{res.Errmsg},url:{res.Url}");




                string suc;
                if (res.Errcode == null)
                {
                    var result = await _httpClientFactory.GetAsync<ResultYongYouDto>("TTWMS",
                    $"{res.Url}");
                    if (result.Errcode != "0" && result.Errcode != null)
                    {
                        suc = "false,②Pda热处理组盘入库，添加调拨单失败原因:" + result.Errmsg;
                        Log.Information("添加调拨单失败原因:" + result.Errmsg);
                        // throw new Exception("添加调拨单失败");
                    }
                    else
                    {
                        suc = "true,Pda热处理组盘入库，添加调拨单成功,Errmsg:" + result.Errmsg + ",查询调拨单Id:" + result.Id;
                        Log.Information("添加调拨单成功,Errmsg:" + result.Errmsg + ",查询调拨单Id:" + result.Id);
                    }
                }
                else
                {
                    suc = "false,①Pda热处理组盘入库，添加调拨单失败原因:" + res.Errmsg;
                    Log.Information("添加调拨单失败原因:" + res.Errmsg);
                    //throw new Exception("添加调拨单失败");
                }


                //添加到推送表
                var newPush = new YyPush
                {
                    Parameters = JsonConvert.SerializeObject(youReqDto),
                    ReturnValue = $"U8推送返回值：Errcode:{res.Errcode},Errmsg:{res.Errmsg},url:{res.Url}",
                    Succeed = suc,
                    PushTime = DateTime.Now.ToString(),
                };

                await _yyPushRepository.InsertAsync(newPush, true);




            }


        }

        public async Task PdaIn_PushToTransferOrderAsync(StorageBoxDetail storageboxdetailss, string outWarehouse, string inWarehouse)
        {

            //添加调拨单1
            YongYouReqDto youReqDto = new();

            //获取部门编号
            string u8dep = "";
            // 查询数据库中DefaultLocation表中LocationName等于name的数据
            var defaultu8dep = await defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "部门编号");

            if (defaultu8dep != null)
            {
                // 如果找到匹配的数据，则返回LocationCode
                u8dep = defaultu8dep.LocationCode;
            }


            //获取热处理线边仓编码
            string u8rcl = "";
            // 查询数据库中DefaultLocation表中LocationName等于name的数据
            var defaultu8rcl = await defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "热处理线边仓编码");

            if (defaultu8rcl != null)
            {
                // 如果找到匹配的数据，则返回LocationCode
                u8rcl = defaultu8rcl.LocationCode;
            }


            //获取待基准面线边仓编码
            string u8djzm = "";
            // 查询数据库中DefaultLocation表中LocationName等于name的数据
            var defaultu8djzm = await defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "待基准面线边仓编码");

            if (defaultu8djzm != null)
            {
                // 如果找到匹配的数据，则返回LocationCode
                u8djzm = defaultu8djzm.LocationCode;
            }

            //获取基准面线边仓编码
            string u8jzm = "";
            // 查询数据库中DefaultLocation表中LocationName等于name的数据
            var defaultu8jzm = await defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "基准面线边仓编码");

            if (defaultu8jzm != null)
            {
                // 如果找到匹配的数据，则返回LocationCode
                u8jzm = defaultu8jzm.LocationCode;
            }


            //获取入库类别编码
            string u8rk = "";
            // 查询数据库中DefaultLocation表中LocationName等于name的数据
            var defaultu8rk = await defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "入库类别编码");

            if (defaultu8rk != null)
            {
                // 如果找到匹配的数据，则返回LocationCode
                u8rk = defaultu8rk.LocationCode;
            }


            //获取出库类别编码
            string u8ck = "";
            // 查询数据库中DefaultLocation表中LocationName等于name的数据
            var defaultu8ck = await defaultLocationRepository.FirstOrDefaultAsync(x => x.LocationName == "出库类别编码");

            if (defaultu8ck != null)
            {
                // 如果找到匹配的数据，则返回LocationCode
                u8ck = defaultu8ck.LocationCode;
            }

            //pda创建入库

            if (outWarehouse == "热处理线边库" && inWarehouse == "热处理完工库")
            {
                youReqDto.transvouch.odepcode = u8dep;   //转出部门
                youReqDto.transvouch.owhcode = u8rcl;    //转出仓库编号
                youReqDto.transvouch.ordcode = u8ck;    //出库类别编码

                youReqDto.transvouch.idepcode = u8dep;    //转入部门
                youReqDto.transvouch.iwhcode = u8djzm;    //转入仓库编码
                youReqDto.transvouch.irdcode = u8rk;    //入库类别编码

                youReqDto.transvouch.date = DateTime.Now.ToString();
                youReqDto.transvouch.memory = $"AGV(调用料)-{storageboxdetailss.ProcessStatusCode}-{storageboxdetailss.MaterialStatusCode}";


                //通过 《转出仓库编号、物料编码、批号、供应商》  获取到 《free4 、free6 、serial》 三个参数
                var ffs = await Gefree4free6serialAsync("110", storageboxdetailss.GoodsCode.ToString(), storageboxdetailss.GoodsProperty1, storageboxdetailss.GoodsProperty2);


                if (ffs.cFree4 == null || ffs.cFree6 == null)
                {
                    EntryDto entryDto = new();
                    entryDto.inventorycode = storageboxdetailss.GoodsCode; //物料编码
                    entryDto.serial = ffs.serial;
                    entryDto.quantity = storageboxdetailss.Quantity.ToString();

                    youReqDto.transvouch.entry.Add(entryDto);
                }
                else
                {
                    EntryDto entryDto = new();
                    entryDto.inventorycode = storageboxdetailss.GoodsCode; //物料编码
                    entryDto.free4 = ffs.cFree4;
                    entryDto.free6 = ffs.cFree6;
                    entryDto.serial = ffs.serial;
                    entryDto.quantity = storageboxdetailss.Quantity.ToString();

                    youReqDto.transvouch.entry.Add(entryDto);
                }

                var res = await AddAsync(youReqDto);
                Log.Information("调用U8推送接口参数：" + JsonConvert.SerializeObject(youReqDto));
                //查看有没有调用成功
                Log.Information($"U8推送返回值：Errcode:{res.Errcode},Errmsg:{res.Errmsg},url:{res.Url}");




                string suc;
                if (res.Errcode == null)
                {
                    var result = await _httpClientFactory.GetAsync<ResultYongYouDto>("TTWMS",
                    $"{res.Url}");
                    if (result.Errcode != "0" && result.Errcode != null)
                    {
                        suc = "false,②Pda热处理组盘入库，添加调拨单失败原因:" + result.Errmsg;
                        Log.Information("添加调拨单失败原因:" + result.Errmsg);
                        // throw new Exception("添加调拨单失败");
                    }
                    else
                    {
                        suc = "true,Pda热处理组盘入库，添加调拨单成功,Errmsg:" + result.Errmsg + ",查询调拨单Id:" + result.Id;
                        Log.Information("添加调拨单成功,Errmsg:" + result.Errmsg + ",查询调拨单Id:" + result.Id);
                    }
                }
                else
                {
                    suc = "false,①Pda热处理组盘入库，添加调拨单失败原因:" + res.Errmsg;
                    Log.Information("添加调拨单失败原因:" + res.Errmsg);
                    //throw new Exception("添加调拨单失败");
                }


                //添加到推送表
                var newPush = new YyPush
                {
                    Parameters = JsonConvert.SerializeObject(youReqDto),
                    ReturnValue = $"U8推送返回值：Errcode:{res.Errcode},Errmsg:{res.Errmsg},url:{res.Url}",
                    Succeed = suc,
                    PushTime = DateTime.Now.ToString(),
                };

                await _yyPushRepository.InsertAsync(newPush, true);




            }


        }

        // 新增方法：接受配置值作为参数
        public async Task PdaOut_PushToTransferOrderAsyncWithConfig(StorageBoxDetail storageboxdetailss, GoodsOutDto storageBoxDetails, Dictionary<string, string> configValues)
        {
            YongYouReqDto youReqDto = new();

            // 使用传入的配置值，而不是从数据库查询
            string u8dep = configValues.GetValueOrDefault("U8DEP", "");
            string u8rcl = configValues.GetValueOrDefault("U8RCL", "");
            string u8djzm = configValues.GetValueOrDefault("U8DJZM", "");
            string u8jzm = configValues.GetValueOrDefault("U8JZM", "");
            string u8rk = configValues.GetValueOrDefault("U8RK", "");
            string u8ck = configValues.GetValueOrDefault("U8CK", "");

            //pda出库
            if (storageBoxDetails.OutWarehouse == "热处理完工库" && storageBoxDetails.InWarehouse == "基准面线边库")
            {
                youReqDto.transvouch.odepcode = u8dep;   //转出部门
                youReqDto.transvouch.owhcode = u8djzm;    //转出仓库编号
                youReqDto.transvouch.ordcode = u8ck;    //出库类别编码

                youReqDto.transvouch.idepcode = u8dep;    //转入部门
                youReqDto.transvouch.iwhcode = u8jzm;    //转入仓库编码
                youReqDto.transvouch.irdcode = u8rk;    //入库类别编码

                youReqDto.transvouch.date = DateTime.Now.ToString();
                youReqDto.transvouch.memory = $"AGV(调用料)-{storageboxdetailss.ProcessStatusCode}-{storageboxdetailss.MaterialStatusCode}";

                //通过 转出仓库编号、物料编码、批号、供应商  获取到 free4 、free6 、serial 三个参数
                var ffs = await Gefree4free6serialAsync(u8djzm, storageboxdetailss.GoodsCode.ToString(), storageboxdetailss.GoodsProperty1, storageboxdetailss.GoodsProperty2);

                if (ffs.cFree4 == null || ffs.cFree6 == null)
                {
                    EntryDto entryDto = new();
                    entryDto.inventorycode = storageBoxDetails.GoodsCode; //物料编码
                    entryDto.serial = ffs.serial;
                    entryDto.quantity = storageBoxDetails.Quantity.ToString();
                    youReqDto.transvouch.entry.Add(entryDto);
                }
                else
                {
                    EntryDto entryDto = new();
                    entryDto.inventorycode = storageBoxDetails.GoodsCode; //物料编码
                    entryDto.free4 = ffs.cFree4;
                    entryDto.free6 = ffs.cFree6;
                    entryDto.serial = ffs.serial;
                    entryDto.quantity = storageBoxDetails.Quantity.ToString();
                    youReqDto.transvouch.entry.Add(entryDto);
                }

                var res = await AddAsyncWithConfig(youReqDto, configValues);
                Log.Information("调用U8推送接口参数：" + JsonConvert.SerializeObject(youReqDto));
                //查看有没有调用成功
                Log.Information($"U8推送返回值：Errcode:{res.Errcode},Errmsg:{res.Errmsg},url:{res.Url}");

                string suc;
                if (res.Errcode == null)
                {
                    var result = await _httpClientFactory.GetAsync<ResultYongYouDto>("TTWMS",
                    $"{res.Url}");
                    if (result.Errcode != "0" && result.Errcode != null)
                    {
                        suc = "false,②Pda基准面叫料出库，添加调拨单失败原因:" + result.Errmsg;
                        Log.Information("添加调拨单失败原因:" + result.Errmsg);
                    }
                    else
                    {
                        suc = "true,Pda基准面叫料出库，添加调拨单成功,Errmsg:" + result.Errmsg + ",查询调拨单Id:" + result.Id;
                        Log.Information("添加调拨单成功,Errmsg:" + result.Errmsg + ",查询调拨单Id:" + result.Id);
                    }
                }
                else
                {
                    suc = "false,①Pda基准面叫料出库，添加调拨单失败原因:" + res.Errmsg;
                    Log.Information("添加调拨单失败原因:" + res.Errmsg);
                }

                //添加到推送表
                var newPush = new YyPush
                {
                    Parameters = JsonConvert.SerializeObject(youReqDto),
                    ReturnValue = $"U8推送返回值：Errcode:{res.Errcode},Errmsg:{res.Errmsg},url:{res.Url}",
                    Succeed = suc,
                    PushTime = DateTime.Now.ToString(),
                };

                await _yyPushRepository.InsertAsync(newPush, true);
            }
        }

        // 添加不需要 defaultLocationRepository 的 AddAsync 方法
        public async Task<ResultYongYouDto> AddAsyncWithConfig(YongYouReqDto youReq, Dictionary<string, string> configValues)
        {
            Log.Information("开始通知YongYongUp添加调拨单");
            
            // 使用传入的配置值进行登录
            var resDto = await LoginAsyncWithConfig(configValues);
            var tradeIdDto = await GetTradeidAsyncWithConfig(configValues);

            var response = await _httpClientFactory.PostAsync<YongYouReqDto, ResultYongYouDto>("TTWMS",
                $"https://api.yonyouup.com/api/transvouch/add?from_account=WtooU8&to_account=WtooU8&app_key={resDto.Token.AppKey}&token={resDto.Token.Id}&tradeid={tradeIdDto.Trade.Id}&ds_sequence=1", youReq);
            
            await Task.Delay(3000);
            return response;
        }

        // 添加不需要 defaultLocationRepository 的登录方法
        public async Task<YongYouLoginResDto> LoginAsyncWithConfig(Dictionary<string, string> configValues)
        {
            Log.Information("开始登录YongYongUp");

            string u8key = configValues.GetValueOrDefault("U8KEY", "");
            string u8secret = configValues.GetValueOrDefault("U8SECRET", "");

            var response = await _httpClientFactory.GetAsync<YongYouLoginResDto>("TTWMS",
                $"https://api.yonyouup.com/system/token?from_account=WtooU8&app_key={u8key}&app_secret={u8secret}");
            
            if (response.Errcode != "0")
            {
                Log.Information("登录失败原因:" + response.Errmsg);
                throw new Exception("添加调拨单失败");
            }

            return response;
        }

        // 添加不需要 defaultLocationRepository 的获取交易ID方法
        public async Task<YongYouGetTradeIdDto> GetTradeidAsyncWithConfig(Dictionary<string, string> configValues)
        {
            var resDto = await LoginAsyncWithConfig(configValues);
            Log.Information("开始获取YongYongUp交易识别码");
            
            var response = await _httpClientFactory.GetAsync<YongYouGetTradeIdDto>("TTWMS",
                $"https://api.yonyouup.com/system/tradeid?from_account=WtooU8&app_key={resDto.Token.AppKey}&token={resDto.Token.Id}");
            
            if (response.Errcode != "0")
            {
                Log.Information("获取交易识别码失败原因:" + response.Errmsg);
                throw new Exception("获取交易识别码失败");
            }
            
            return response;
        }

        // 新增PC端方法：接受配置值作为参数
        public async Task PcOut_PushToTransferOrderAsyncWithConfig(GoodsOutDto storageBoxDetails, string ProcessStatusCode, string MaterialStatusCode, Dictionary<string, string> configValues)
        {
            // 将推送到调拨单的代码放在这里，并将其改为异步操作
            // 包括调用U8推送接口和处理返回值的逻辑
            // 最后将结果插入推送表中

            //添加调拨单1
            YongYouReqDto youReqDto = new();

            //获取部门编号
            string u8dep = configValues.GetValueOrDefault("U8DEP", "");
            //获取热处理线边仓编码
            string u8rcl = configValues.GetValueOrDefault("U8RCL", "");
            //获取待基准面线边仓编码
            string u8djzm = configValues.GetValueOrDefault("U8DJZM", "");
            //获取基准面线边仓编码
            string u8jzm = configValues.GetValueOrDefault("U8JZM", "");
            //获取入库类别编码
            string u8rk = configValues.GetValueOrDefault("U8RK", "");
            //获取出库类别编码
            string u8ck = configValues.GetValueOrDefault("U8CK", "");

            //热处理agv入库   转出部门21 热处理   转入部门21 热处理      ；   热处理线边110——>待基准面-线边仓120

            //基准面调用料    转出部门21 热处理   转入部门22 基准面车间  ；   待基准面-线边仓120——基准面-线边仓111

            //出入库类别编码 ： 306入库   206出库

            //目前就俩种情况  使用热处理的 入库 ；使用 基准面的  出库 

            //①使用热处理的 入库  == 当调出仓库等于 "热处理线边库 "     调入仓库等于 "热处理完工库"  

            //②使用 基准面的  出库  ==  当调出仓库等于 "热处理完工库 "     调入仓库等于 "基准面线边库"  

            if (storageBoxDetails.OutWarehouse == "热处理完工库" && storageBoxDetails.InWarehouse == "基准面线边库")
            {
                youReqDto.transvouch.odepcode = u8dep;   //转出部门
                youReqDto.transvouch.owhcode = u8djzm;    //转出仓库编号
                youReqDto.transvouch.ordcode = u8ck;    //出库类别编码

                youReqDto.transvouch.idepcode = u8dep;    //转入部门
                youReqDto.transvouch.iwhcode = u8jzm;    //转入仓库编码
                youReqDto.transvouch.irdcode = u8rk;    //入库类别编码

                youReqDto.transvouch.date = DateTime.Now.ToString();
                youReqDto.transvouch.memory = $"AGV(调用料)-{ProcessStatusCode}-{MaterialStatusCode}";
                youReqDto.transvouch.csource = "1";

                var ffs = await Gefree4free6serialAsync("120", storageBoxDetails.GoodsCode, storageBoxDetails.GoodsProperty1, storageBoxDetails.GoodsProperty1);

                EntryDto entryDto = new();
                entryDto.inventorycode = storageBoxDetails.GoodsCode; //物料编码
                entryDto.free4 = ffs.cFree4;
                entryDto.free6 = ffs.cFree6;
                entryDto.serial = ffs.serial;
                //entryDto.serial = storageBoxDetails.GoodsProperty1 + "W" + storageBoxDetails.GoodsProperty2;   //批号w供应商
                entryDto.quantity = storageBoxDetails.Quantity.ToString();
        

                youReqDto.transvouch.entry.Add(entryDto);

                var res = await AddAsyncWithConfig(youReqDto, configValues);
                Log.Information("调用U8推送接口参数：" + JsonConvert.SerializeObject(youReqDto));
                //查看有没有调用成功
                Log.Information($"U8推送返回值：Errcode:{res.Errcode},Errmsg:{res.Errmsg},url:{res.Url}");

                string suc;
                if (res.Errcode == null)
                {
                    var result = await _httpClientFactory.GetAsync<ResultYongYouDto>("TTWMS",
                    $"{res.Url}");
                    if (result.Errcode != "0" && result.Errcode != null)
                    {
                        suc = "false,②PC基准面叫料出库，添加调拨单失败原因:" + result.Errmsg;
                        Log.Information("添加调拨单失败原因:" + result.Errmsg);
                    }
                    else
                    {
                        suc = "true,PC基准面叫料出库，添加调拨单成功,Errmsg:" + result.Errmsg + ",查询调拨单Id:" + result.Id;
                        Log.Information("添加调拨单成功,Errmsg:" + result.Errmsg + ",查询调拨单Id:" + result.Id);
                    }
                }
                else
                {
                    suc = "false,①PC基准面叫料出库，添加调拨单失败原因:" + res.Errmsg;
                    Log.Information("添加调拨单失败原因:" + res.Errmsg);
                }

                //添加到推送表
                var newPush = new YyPush
                {
                    Parameters = JsonConvert.SerializeObject(youReqDto),
                    ReturnValue = $"U8推送返回值：Errcode:{res.Errcode},Errmsg:{res.Errmsg},url:{res.Url}",
                    Succeed = suc,
                    PushTime = DateTime.Now.ToString(),
                };

                try
                {
                    // 调用异步插入方法
                    await _yyPushRepository.InsertAsync(newPush, true);
                }
                catch (Exception ex)
                {
                    // 处理异常，可以记录日志或者进行其他操作
                    Log.Error($"An error occurred while inserting data: {ex.Message}");
                }
            }
        }

        // 新增PDA入库方法：接受配置值作为参数
        public async Task PdaIn_PushToTransferOrderAsyncWithConfig(StorageBoxDetail storageboxdetailss, string outWarehouse, string inWarehouse, Dictionary<string, string> configValues)
        {
            //添加调拨单1
            YongYouReqDto youReqDto = new();

            // 使用传入的配置值，而不是从数据库查询
            string u8dep = configValues.GetValueOrDefault("U8DEP", "");
            string u8rcl = configValues.GetValueOrDefault("U8RCL", "");
            string u8djzm = configValues.GetValueOrDefault("U8DJZM", "");
            string u8jzm = configValues.GetValueOrDefault("U8JZM", "");
            string u8rk = configValues.GetValueOrDefault("U8RK", "");
            string u8ck = configValues.GetValueOrDefault("U8CK", "");

            //pda创建入库
            if (outWarehouse == "热处理线边库" && inWarehouse == "热处理完工库")
            {
                youReqDto.transvouch.odepcode = u8dep;   //转出部门
                youReqDto.transvouch.owhcode = u8rcl;    //转出仓库编号
                youReqDto.transvouch.ordcode = u8ck;    //出库类别编码

                youReqDto.transvouch.idepcode = u8dep;    //转入部门
                youReqDto.transvouch.iwhcode = u8djzm;    //转入仓库编码
                youReqDto.transvouch.irdcode = u8rk;    //入库类别编码

                youReqDto.transvouch.date = DateTime.Now.ToString();
                youReqDto.transvouch.memory = $"AGV(调用料)-{storageboxdetailss.ProcessStatusCode}-{storageboxdetailss.MaterialStatusCode}";

                //通过 《转出仓库编号、物料编码、批号、供应商》  获取到 《free4 、free6 、serial》 三个参数
                var ffs = await Gefree4free6serialAsync("110", storageboxdetailss.GoodsCode.ToString(), storageboxdetailss.GoodsProperty1, storageboxdetailss.GoodsProperty2);

                if (ffs.cFree4 == null || ffs.cFree6 == null)
                {
                    EntryDto entryDto = new();
                    entryDto.inventorycode = storageboxdetailss.GoodsCode; //物料编码
                    entryDto.serial = ffs.serial;
                    entryDto.quantity = storageboxdetailss.Quantity.ToString();
                    youReqDto.transvouch.entry.Add(entryDto);
                }
                else
                {
                    EntryDto entryDto = new();
                    entryDto.inventorycode = storageboxdetailss.GoodsCode; //物料编码
                    entryDto.free4 = ffs.cFree4;
                    entryDto.free6 = ffs.cFree6;
                    entryDto.serial = ffs.serial;
                    entryDto.quantity = storageboxdetailss.Quantity.ToString();
                    youReqDto.transvouch.entry.Add(entryDto);
                }

                var res = await AddAsyncWithConfig(youReqDto, configValues);
                Log.Information("调用U8推送接口参数：" + JsonConvert.SerializeObject(youReqDto));
                //查看有没有调用成功
                Log.Information($"U8推送返回值：Errcode:{res.Errcode},Errmsg:{res.Errmsg},url:{res.Url}");

                string suc;
                if (res.Errcode == null)
                {
                    var result = await _httpClientFactory.GetAsync<ResultYongYouDto>("TTWMS",
                    $"{res.Url}");
                    if (result.Errcode != "0" && result.Errcode != null)
                    {
                        suc = "false,②Pda热处理组盘入库，添加调拨单失败原因:" + result.Errmsg;
                        Log.Information("添加调拨单失败原因:" + result.Errmsg);
                    }
                    else
                    {
                        suc = "true,Pda热处理组盘入库，添加调拨单成功,Errmsg:" + result.Errmsg + ",查询调拨单Id:" + result.Id;
                        Log.Information("添加调拨单成功,Errmsg:" + result.Errmsg + ",查询调拨单Id:" + result.Id);
                    }
                }
                else
                {
                    suc = "false,①Pda热处理组盘入库，添加调拨单失败原因:" + res.Errmsg;
                    Log.Information("添加调拨单失败原因:" + res.Errmsg);
                }

                //添加到推送表
                var newPush = new YyPush
                {
                    Parameters = JsonConvert.SerializeObject(youReqDto),
                    ReturnValue = $"U8推送返回值：Errcode:{res.Errcode},Errmsg:{res.Errmsg},url:{res.Url}",
                    Succeed = suc,
                    PushTime = DateTime.Now.ToString(),
                };

                await _yyPushRepository.InsertAsync(newPush, true);
            }
        }
    }
}
