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

        /// <inheritdoc />
        public async Task<(bool Success, int RowCount, string? Message)> SyncPuAsnListDetailsAsync(string ccode)
        {
            if (string.IsNullOrWhiteSpace(ccode))
                return (false, 0, "ASN码不能为空");

            var loginUrl = Settings.ConfigData.ErpLoginUrl?.Trim();
            var listUrl = Settings.ConfigData.ErpPuAsnListUrl?.Trim();
            if (string.IsNullOrWhiteSpace(loginUrl) || string.IsNullOrWhiteSpace(listUrl))
            {
                _Logger.Error("ErpLoginUrl 或 ErpPuAsnListUrl 未在 ConfigFiles/globalsettings.json 中配置");
                return (false, 0, "未配置 ErpLoginUrl 或 ErpPuAsnListUrl");
            }

            try
            {
                string token;
                using (var loginClient = new HttpClient())
                {
                    var loginData = new
                    {
                        appKey = "opab55625a8ba4a7db9",
                        appSecret = "09576b0090f04bba9ac83a00cc38f161"
                    };

                    var loginContent = new StringContent(
                        JsonSerializer.Serialize(loginData),
                        Encoding.UTF8,
                        "application/json");

                    var loginResponse = await loginClient.PostAsync(loginUrl, loginContent);
                    loginResponse.EnsureSuccessStatusCode();

                    var loginResult = await loginResponse.Content.ReadAsStringAsync();
                    var loginObj = JsonSerializer.Deserialize<ErpLoginResponse>(loginResult);

                    if (loginObj == null || !loginObj.success || string.IsNullOrEmpty(loginObj.data?.token))
                    {
                        _Logger.Error($"登录ERP失败: {loginResult}");
                        return (false, 0, "登录 ERP 失败");
                    }

                    token = loginObj.data.token;
                }

                using var getInfoClient = new HttpClient();
                getInfoClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                getInfoClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var requestData = new { ccode };
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                    PropertyNameCaseInsensitive = true
                };

                var pushDataJson = JsonSerializer.Serialize(requestData, options);
                _Logger.Info($"同步ASN明细, ASN：{pushDataJson}", GetType().FullName);

                var getContent = new StringContent(pushDataJson, Encoding.UTF8, "application/json");
                var httpRequest = new HttpRequestMessage
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri(listUrl),
                    Content = getContent
                };

                var response = await getInfoClient.SendAsync(httpRequest);
                response.EnsureSuccessStatusCode();

                var responseBody = await response.Content.ReadAsStringAsync();
                var jObject = JObject.Parse(responseBody);
                return await PersistPuAsnListDetailsFromJObjectAsync(jObject, ccode);
            }
            catch (Exception ex)
            {
                _Logger.Error($"同步ASN明细异常: {ex.Message}");
                return (false, 0, $"同步异常：{ex.Message}");
            }
        }

        /// <inheritdoc />
        public async Task<(bool Success, int RowCount, string? Message)> SavePuAsnListDetailsFromErpResponseJsonAsync(string responseJson)
        {
            if (string.IsNullOrWhiteSpace(responseJson))
                return (false, 0, "请求 JSON 为空");

            try
            {
                var jObject = JObject.Parse(responseJson);
                return await PersistPuAsnListDetailsFromJObjectAsync(jObject, ccodeOverride: null);
            }
            catch (Exception ex)
            {
                _Logger.Error($"解析入库单 JSON 失败: {ex.Message}");
                return (false, 0, $"解析 JSON 失败：{ex.Message}");
            }
        }

        /// <inheritdoc />
        public async Task<PuAsnListDetailPageResult> GetPuAsnListDetailsPageAsync(PuAsnListDetailsPageQuery query)
        {
            query ??= new PuAsnListDetailsPageQuery();

            var pageIndex = query.PageIndex;
            var pageSize = query.PageSize;
            if (pageIndex < 1)
                pageIndex = 1;
            if (pageSize < 1)
                pageSize = 10;
            if (pageSize > 200)
                pageSize = 200;

            using var db = new EcsDbContext();
            var q = db.PuAsnListDetails.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(query.Ccode))
            {
                var t = query.Ccode.Trim();
                q = q.Where(x => x.Ccode.Contains(t));
            }

            if (!string.IsNullOrWhiteSpace(query.COrderCode))
            {
                var t = query.COrderCode.Trim();
                q = q.Where(x => x.COrderCode != null && x.COrderCode.Contains(t));
            }

            if (!string.IsNullOrWhiteSpace(query.CInvCode))
            {
                var t = query.CInvCode.Trim();
                q = q.Where(x => x.CInvCode != null && x.CInvCode.Contains(t));
            }

            if (!string.IsNullOrWhiteSpace(query.CInvName))
            {
                var t = query.CInvName.Trim();
                q = q.Where(x => x.CInvName != null && x.CInvName.Contains(t));
            }

            if (!string.IsNullOrWhiteSpace(query.CBatch))
            {
                var t = query.CBatch.Trim();
                q = q.Where(x => x.CBatch != null && x.CBatch.Contains(t));
            }

            if (!string.IsNullOrWhiteSpace(query.Status))
            {
                var t = query.Status.Trim();
                q = q.Where(x => x.Status.Contains(t));
            }

            if (query.StartTime.HasValue)
                q = q.Where(x => x.CreatedAt >= query.StartTime.Value);

            if (query.EndTime.HasValue)
                q = q.Where(x => x.CreatedAt <= query.EndTime.Value);

            var total = await q.CountAsync();
            var items = await q
                .OrderByDescending(x => x.Id)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PuAsnListDetailPageResult
            {
                Items = items,
                TotalCount = total,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
        }

        /// <inheritdoc />
        public async Task<(PuAsnListDetail? UpdatedDetail, bool CompletedNow, string? ErrorMessage)> AccumulatePuAsnListDetailAsync(
            string cInvCode,
            string? cBatch,
            decimal boxQuantity,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(cInvCode))
                return (null, false, "存货编码为空，无法匹配 ASN 明细");
            if (boxQuantity <= 0)
                return (null, false, "本框数量须大于 0");

            cInvCode = cInvCode.Trim();
            var batchNorm = string.IsNullOrWhiteSpace(cBatch) ? null : cBatch.Trim();

            using var db = new EcsDbContext();

            var row = await db.PuAsnListDetails
                .Where(x => x.Status != PuAsnListDetailStatus.Completed
                    && x.CInvCode != null
                    && x.CInvCode == cInvCode
                    && (
                        (batchNorm == null && (x.CBatch == null || x.CBatch == ""))
                        || (batchNorm != null && x.CBatch == batchNorm)))
                .OrderBy(x => x.Id)
                .FirstOrDefaultAsync(cancellationToken)
                .ConfigureAwait(false);

            if (row == null)
                return (null, false, null);

            if (!row.IpoQuantity.HasValue)
                return (null, false, $"ASN 明细 Id={row.Id} 未设置 IpoQuantity，无法累计");

            var prev = row.OverQuantity ?? 0;
            var newOver = prev + boxQuantity;
            if (newOver > row.IpoQuantity.Value)
                return (null, false, $"累计数量 {newOver} 超过计划数量 {row.IpoQuantity.Value}（存货 {cInvCode}，批次 {batchNorm ?? "(空)"}）");

            row.OverQuantity = newOver;
            row.Status = newOver == row.IpoQuantity.Value
                ? PuAsnListDetailStatus.Completed
                : PuAsnListDetailStatus.InStock;

            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            var completedNow = row.Status == PuAsnListDetailStatus.Completed;
            return (row, completedNow, null);
        }

        /// <param name="ccodeOverride">非空时用于删单与映射兜底；为空时从 data[0].ccode 读取。</param>
        private async Task<(bool Success, int RowCount, string? Message)> PersistPuAsnListDetailsFromJObjectAsync(JObject jObject, string? ccodeOverride)
        {
            if (jObject["success"]?.Value<bool>() != true)
            {
                _Logger.Error("PuAsnList 响应 success 不为 true");
                return (false, 0, "响应 success 不为 true");
            }

            var data = jObject["data"] as JArray;
            if (data == null || data.Count == 0)
                return (false, 0, "data 为空或不是数组");

            string ccode;
            if (!string.IsNullOrWhiteSpace(ccodeOverride))
                ccode = ccodeOverride.Trim();
            else
            {
                ccode = JStr(data[0]?["ccode"]) ?? string.Empty;
                if (string.IsNullOrWhiteSpace(ccode))
                {
                    _Logger.Error("入库单 data[0] 中缺少 ccode");
                    return (false, 0, "data[0] 中缺少入库单号 ccode");
                }
            }

            var rows = new List<PuAsnListDetail>(data.Count);
            foreach (var item in data)
            {
                var row = MapPuAsnLine(item, ccode);
                if (row != null)
                    rows.Add(row);
            }

            if (rows.Count == 0)
                return (false, 0, "未能解析出任何明细行");

            var selfDupMsg = FindDuplicateWithinIncomingRows(rows);
            if (selfDupMsg != null)
            {
                _Logger.Error(selfDupMsg);
                return (false, 0, selfDupMsg);
            }

            using (var db = new EcsDbContext())
            {
                var existingRows = await db.PuAsnListDetails.AsNoTracking()
                    .Where(x => x.Ccode == ccode)
                    .ToListAsync();

                foreach (var row in rows)
                {
                    if (existingRows.Any(e => IsSamePuAsnDetailLine(e, row)))
                    {
                        var msg =
                            $"该明细已存在于库中，不允许重复插入。入库单号：{NormKeyPart(row.Ccode)}，订单号：{NormKeyPart(row.COrderCode)}，存货编码：{NormKeyPart(row.CInvCode)}，批次：{NormKeyPart(row.CBatch)}";
                        _Logger.Error(msg);
                        return (false, 0, msg);
                    }
                }

                // 只追加本次明细，不按入库单号整单删除，避免不同批号时冲掉已有批次数据
                db.PuAsnListDetails.AddRange(rows);
                await db.SaveChangesAsync();
            }

            return (true, rows.Count, null);
        }

        private static string NormKeyPart(string? s) => (s ?? string.Empty).Trim();

        private static bool IsSamePuAsnDetailLine(PuAsnListDetail a, PuAsnListDetail b) =>
            string.Equals(NormKeyPart(a.Ccode), NormKeyPart(b.Ccode), StringComparison.Ordinal)
            && string.Equals(NormKeyPart(a.COrderCode), NormKeyPart(b.COrderCode), StringComparison.Ordinal)
            && string.Equals(NormKeyPart(a.CInvCode), NormKeyPart(b.CInvCode), StringComparison.Ordinal)
            && string.Equals(NormKeyPart(a.CBatch), NormKeyPart(b.CBatch), StringComparison.Ordinal);

        /// <summary>若本次待插入列表中存在四键相同的多行，返回错误文案。</summary>
        private static string? FindDuplicateWithinIncomingRows(List<PuAsnListDetail> rows)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var row in rows)
            {
                var key =
                    $"{NormKeyPart(row.Ccode)}\u001f{NormKeyPart(row.COrderCode)}\u001f{NormKeyPart(row.CInvCode)}\u001f{NormKeyPart(row.CBatch)}";
                if (!seen.Add(key))
                {
                    return $"待插入数据中存在重复明细（入库单号、订单号、存货编码、批次均相同）：入库单={NormKeyPart(row.Ccode)}，订单={NormKeyPart(row.COrderCode)}，存货={NormKeyPart(row.CInvCode)}，批次={NormKeyPart(row.CBatch)}";
                }
            }

            return null;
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

        private static PuAsnListDetail? MapPuAsnLine(JToken line, string requestedCcode)
        {
            if (line == null || line.Type == JTokenType.Null)
                return null;

            var ccode = JStr(line["ccode"]) ?? requestedCcode;
            if (string.IsNullOrWhiteSpace(ccode))
                return null;

            return new PuAsnListDetail
            {
                Ccode = ccode,
                COrderCode = JStr(line["cordercode"]),
                CInvName = JStr(line["cinvname"]),
                CInvCode = JStr(line["cinvcode"]),
                CBatch = JStr(line["cbatch"]),
                IpoQuantity = JDec(line["ipoquantity"]),
                OverQuantity = null,
                Status = PuAsnListDetailStatus.Created,
                CreatedAt = DateTime.UtcNow,
            };
        }

        private static string? JStr(JToken? t)
        {
            if (t == null || t.Type == JTokenType.Null)
                return null;
            var s = t.ToString();
            return string.IsNullOrWhiteSpace(s) ? null : s;
        }

        private static decimal? JDec(JToken? t)
        {
            if (t == null || t.Type == JTokenType.Null)
                return null;
            try
            {
                return t.Value<decimal>();
            }
            catch
            {
                return null;
            }
        }

    }

}
