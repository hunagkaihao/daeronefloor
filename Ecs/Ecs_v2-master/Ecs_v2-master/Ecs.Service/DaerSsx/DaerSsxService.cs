using Ecs.Domain.Alloting;
using Ecs.Domain.Alloting.Models;
using Ecs.Domain.DaerSsx;
using Ecs.Domain.DaerSsx.Models;
using Ecs.Domain.Mjjs;
using Ecs.Domain.Models;
using Ecs.Domain.Plcs;
using Ecs.Domain.Plcs.Tags;
using Ecs.EfCore.Repositories;

using Microsoft.EntityFrameworkCore;

using Newtonsoft.Json.Linq;

using Shared.Config;
using Shared.HttpHelp;
using Shared.Logger.ILogger;
using Shared.Logger.ILogger.Enumeration;
using Shared.Redis.IRedisCli;

using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Http.Headers;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;


namespace Ecs.Service.DaerSsx
{
    public class DaerSsxService : IDaerSsxService
    {
        private readonly IRedisClient _redisClient;

        private readonly ILog _Logger;

        public DaerSsxService(ILog logger, IRedisClient redisClient)
        {

            _Logger = logger;
            _redisClient = redisClient;

            _redisClient.Build(Settings.ConfigData.RedisConnString, Settings.ConfigData.RedisDBNumForEcs);
        }
        public async Task<OutBoxTask?> GetOutBoxTaskByIdAsync(int? id)
        {
            using (var _dbContext = new EcsDbContext())
            {
                // 通过 Id 查询 OutBoxTask，包含 BoxRecords  
                var outBoxTask = await _dbContext.OutBoxTasks
                    .FirstOrDefaultAsync(task => task.Id == id);

                return outBoxTask;
            }
        }
        public async Task<string> AddOutBoxTaskAsync(string supplierCode, int boxCount)
        {
            using (var _dbContext = new EcsDbContext())
            {

                //先查询是否还有供应商取空箱的任务 ，如果有的话 就不让下发
                //读取出箱任务表中 还未完成的任务
                var outTaskList = await GetPendingOutBoxTasksAsync();
                if (outTaskList.Count != 0)
                {
                    return "还有供应商的取箱任务未完成";
                }




                // 保存任务  
                var outBoxTask = new OutBoxTask
                {
                    SupplierCode = supplierCode,
                    BoxCount = boxCount,
                    Status = "creat"
                };

                _dbContext.OutBoxTasks.Add(outBoxTask);
                await _dbContext.SaveChangesAsync();

                // 根据 BoxCount 创建对应的 BoxRecord 数据，BoxNumber 字段先为空  
                var boxRecords = new List<BoxRecord>();
                for (int i = 0; i < boxCount; i++)
                {
                    var boxRecord = new BoxRecord
                    {
                        TaskId = outBoxTask.Id, // 关联 TaskId  
                        SupplierCode = supplierCode,
                        BoxNumber = null, // 初始为空  
                        Timestamp = DateTime.Now
                    };
                    boxRecords.Add(boxRecord);
                }

                _dbContext.BoxRecords.AddRange(boxRecords); // 批量添加 BoxRecord  
                await _dbContext.SaveChangesAsync(); // 保存 BoxRecord  

                return "success";
            }

        }

        public async Task<List<OutBoxTask>> GetPendingOutBoxTasksAsync()
        {
            using (var _dbContext = new EcsDbContext())
            {
                // **重要：使用依赖注入的 _dbContext**  
                return await _dbContext.OutBoxTasks
                .Where(a => a.Status != "completed")
                .ToListAsync();
            }

        }

        public async Task<List<BoxRecord>?> GetPendingBoxRecordsAsync()
        {
            using (var _dbContext = new EcsDbContext())
            {

                var outTaskList = await GetPendingOutBoxTasksAsync();
                if (outTaskList == null || outTaskList.Count == 0)
                {
                    return null;
                }
                else
                {
                    var firstTask = outTaskList.FirstOrDefault(); // 使用 FirstOrDefault，避免空列表异常 
                    if (firstTask != null)
                    {
                        var recBoxList = await GetBoxRecordsByTaskIdAsync(firstTask.Id);

                        return recBoxList;
                    }

                }


                return null;

            }

        }

        public async Task<List<BoxRecord>> GetBoxRecordsByTaskIdAsync(int taskId)
        {
            using (var _dbContext = new EcsDbContext())
            {

                // **重要：使用依赖注入的 _dbContext**  
                return await _dbContext.BoxRecords
                .Where(record => record.TaskId == taskId)
                .ToListAsync();
            }
        }

        public async Task<List<BoxRecord>> GetAllBoxRecordsByTaskIdAsync()
        {
            using (var _dbContext = new EcsDbContext())
            {

                // **重要：使用依赖注入的 _dbContext**  
                return await _dbContext.BoxRecords

                .ToListAsync();
            }
        }
        public async Task<bool> UpdateBoxRecordAsync(int boxRecordId, string? boxNumber)
        {
            using (var _dbContext = new EcsDbContext())
            {
                var boxRecord = await _dbContext.BoxRecords.FindAsync(boxRecordId);

                if (boxRecord == null)
                {
                    _Logger.Info($"BoxRecord with ID {boxRecordId} not found.");
                    return false; // Or throw an exception, depending on your error handling strategy  
                }

                boxRecord.BoxNumber = boxNumber;
                boxRecord.Timestamp = DateTime.Now;

                await _dbContext.SaveChangesAsync();

                //  获取关联的 OutBoxTask  
                var outBoxTask = await GetOutBoxTaskByIdAsync(boxRecord.TaskId);
                if (outBoxTask == null)
                {
                    return false;
                }

                // 4. 检查是否所有 BoxRecord 都已填写 BoxNumber  
                bool allBoxesFilled = await _dbContext.BoxRecords
                    .Where(br => br.TaskId == outBoxTask.Id)
                    .AllAsync(br => !string.IsNullOrEmpty(br.BoxNumber)); // 检查所有 BoxNumber 是否非空 
                                                                          // 5. 如果所有 BoxRecord 都已填写，更新 OutBoxTask 的状态  
                if (allBoxesFilled)
                {
                    await SetcompletedByIdAsync(outBoxTask.Id);
                    //await _daerSsxService.UpdateTaskStatusAsync(outBoxTask.Id, "completed"); // 使用服务更新任务状态  
                }

                try
                {
                    await _dbContext.SaveChangesAsync();
                    return true;
                }
                catch (DbUpdateException ex)
                {
                    // Handle database update errors (e.g., concurrency issues)  
                    _Logger.Info($"Error updating BoxRecord with ID {boxRecordId}: {ex.Message}");
                    return false;
                }
            }
        }

        public async Task<bool> SetcompletedByIdAsync(int id)
        {
            using (var _dbContext = new EcsDbContext())
            {
                var outBoxtasks = await _dbContext.OutBoxTasks.FindAsync(id);
                if (outBoxtasks == null)
                {
                    return false;
                }
                else
                {
                    outBoxtasks.Status = "completed";
                    await _dbContext.SaveChangesAsync(); // 保存 BoxRecord  
                    return true;

                }
            }
        }
        /// <summary>
        /// 设置ASN码到缓存中
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<bool> SetASNCodeAsync(string code)
        {
            //查询redis中ASN码是否存在
            //string? value = await _redisClient.GetStringValueAsync("ASNCode");

            bool flag = await GetASNInfoAsync(code);
            if (flag)
            {
                Console.WriteLine($"redis添加erp响应数据成功！");

                return true;
            }
            else
            {
                Console.WriteLine($"redis添加响应数据失败！");
                return false;
            }

        }
        /// <summary>
        /// 通过ASN获取信息
        /// </summary>
        /// <returns></returns>
        private async Task<bool> GetASNInfoAsync(string AsnCode)
        {
            try
            {
                /*#region 测试反序列化
                string test = "{\"success\":true,\"code\":1,\"msg\":\"Ok\",\"data\":[{\"headcmemo\":null,\"cvenabbname\":\"爱克斯尔-Y\",\"cwhcode\":500,\"ccode\":\"ASN2504090001\",\"darridate\":\"2025-04-09\",\"iasnflag\":\"已生单\",\"cordercode\":\"CGPO2504090001\",\"cinvcode\":\"100510002\",\"cinvname\":\"保持架-40600保持架\",\"cinvstd\":null,\"cinvm_unit\":\"付\",\"ipoquantity\":10000,\"cbatch\":\"250409F5048\",\"farrqty\":0,\"wdhsl\":10000,\"foutquantity\":10000,\"iquantity\":1000,\"frealquantity\":1,\"darridateb\":\"2025-04-09\",\"cmemo\":null,\"cmaker\":\"demo\",\"ddate\":\"2025-04-09\",\"cwhname\":\"销售寄售代管库\",\"cbustype\":\"普通采购\",\"cptcode\":11,\"cptname\":\"套圈零星采购\",\"dshipdate\":\"2025-04-09\",\"cvencode\":\"5048\",\"cdepcode\":\"11\",\"cdepname\":\"采购\",\"cpersoncode\":\"509120063\",\"cpersonname\":\"胡宗林\",\"cexch_name\":\"人民币\",\"cinvaddcode\":null,\"id\":1000000020,\"autoid\":\"1000000044\",\"cmaketime\":null,\"itaxrateb\":13,\"iexchrate\":1,\"iposid\":1000104265,\"bgsp\":0,\"ccloser\":null,\"cfree2\":null,\"cfree3\":null,\"cfree5\":null}]}";

                var firstDataItem = JObject.Parse(test);

                var firstDataItem1 = firstDataItem["data"]?[0];

                if (firstDataItem != null)
                {
                    string cordercode = firstDataItem1["cordercode"]?.ToString();
                    string ccode = firstDataItem1["ccode"]?.ToString();
                    string ipoquantity = firstDataItem1["ipoquantity"]?.ToString();

                    

                    ErpDataAche erpDataAche = new ErpDataAche()
                    {
                        ccode = ccode,
                        cordercode = cordercode,
                        ipoquantity = int.Parse( ipoquantity ),
                    };
                }
                #endregion*/

                string token;
                // 1. 登录获取token
                using (HttpClient loginClient = new HttpClient())
                {
                    var loginUrl = "http://192.168.30.67:7066/Login";
                    var loginData = new
                    {
                        appKey = "opab55625a8ba4a7db9",
                        appSecret = "09576b0090f04bba9ac83a00cc38f161"
                    };

                    var loginContent = new StringContent(
                        JsonSerializer.Serialize(loginData),
                        Encoding.UTF8,
                        "application/json"
                    );

                    var loginResponse = await loginClient.PostAsync(loginUrl, loginContent);
                    loginResponse.EnsureSuccessStatusCode();

                    var loginResult = await loginResponse.Content.ReadAsStringAsync();
                    var loginObj = JsonSerializer.Deserialize<ErpLoginResponse>(loginResult);

                    if (!loginObj.success || string.IsNullOrEmpty(loginObj.data?.token))
                    {
                        _Logger.Error($"登录ERP失败: {loginResult}");
                        return false;
                    }
                    Console.WriteLine($"登录ERP获取token成功");
                    token = loginObj.data.token;
                }

                //2、获取redis中的ASN码，来发送请求
                //string? value = await _redisClient.GetStringValueAsync("ASNCode");
                //if (value != null)
                //{
                var getASNUrl = "http://192.168.30.67:7066/PuAsnList/Get";
                using (HttpClient getInfoClient = new HttpClient())
                {
                    // 修改 Authorization 头的设置方式
                    getInfoClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    getInfoClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    //请求数据
                    var requestData = new { ccode = AsnCode };

                    // 修改序列化选项，确保不使用 Unicode 转义
                    var options = new JsonSerializerOptions
                    {
                        WriteIndented = true,
                        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                        PropertyNameCaseInsensitive = true // 允许属性名不区分大小写
                    };

                    // 记录推送参数到日志
                    var pushDataJson = JsonSerializer.Serialize(requestData, options);
                    Console.WriteLine($"\n时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},ASN码为：\n{pushDataJson}");
                    _Logger.Info($"通过ASN获取信息,ASN号：{pushDataJson}", GetType().FullName);

                    var getContent = new StringContent(
                        pushDataJson,
                        Encoding.UTF8,
                        "application/json"
                        );

                    //创建httprequstmessage
                    var request = new HttpRequestMessage
                    {
                        Method = HttpMethod.Get,
                        RequestUri = new Uri(getASNUrl),
                        Content = getContent
                    };

                    HttpResponseMessage response = await getInfoClient.SendAsync(request);

                    // 确保请求成功
                    response.EnsureSuccessStatusCode();

                    // 读取响应内容
                    string responseBody = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"响应内容:    {responseBody}");


                    #region 获取用到的数据

                    var jObject = JObject.Parse(responseBody);

                    var firstDataItem = jObject["data"]?[0];

                    if (firstDataItem != null)
                    {
                        string cordercode = firstDataItem["cordercode"]?.ToString();
                        string ccode = firstDataItem["ccode"]?.ToString();
                        string ipoquantity = firstDataItem["ipoquantity"]?.ToString();

                        ErpDataAche erpDataAche = new ErpDataAche()
                        {
                            ccode = ccode,
                            cordercode = cordercode,
                            ipoquantity = int.Parse(ipoquantity),
                        };
                        //序列化
                        string jsonString = JsonSerializer.Serialize(erpDataAche);

                        Console.WriteLine($"对象的json格式/n{jsonString}");
                        //存到缓存中
                        bool flag = await _redisClient.SetStringValueAsync("ErpResponseData", jsonString);

                        return true;
                    }

                    #endregion

                    return false;

                }

            }
            catch (Exception e)
            {

                return false;

            }
        }

        public async Task<IntoStrogeDto> GetIntoStrogeInfoAsync()
        {
            IntoStrogeDto intoStrogeDto = new IntoStrogeDto();
            var quantity = await _redisClient.GetStringValueAsync("Quantity");
            var erpResponse = await _redisClient.GetStringValueAsync("ErpResponseData");

            if (erpResponse != null)
            {
                if (quantity != null)
                {
                    intoStrogeDto.Inquantity = quantity;
                }
                else
                {
                    intoStrogeDto.Inquantity = "0";
                }
                //反序列化
                var erpData = JsonSerializer.Deserialize<ErpDataAche>(erpResponse);
                intoStrogeDto.Cpocode = erpData.cordercode;
                intoStrogeDto.Ipoquantity=erpData.ipoquantity.ToString();

                return intoStrogeDto;
            }


            return null;
        }
    }

}
