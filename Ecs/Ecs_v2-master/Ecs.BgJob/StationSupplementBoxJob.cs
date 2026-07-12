using Ecs.Domain.Plcs;
using Ecs.Domain.Plcs.Tags;
using Ecs.Service.Plcs;
using Shared.Logger.ILogger;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Shared.Config;
using Shared.Redis.IRedisCli;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Ecs.BgJob
{
    //自动补充空箱的后台
    public class StationSupplementBoxJob : IHostedService
    {
        private readonly ILog _logger;
        private readonly IPlcService _plcService;
        private IRedisClient _redisClient;


        public StationSupplementBoxJob(ILog logger, IPlcService plcService, IRedisClient redisClient)
        {
            _logger = logger;
            _plcService = plcService;
            _redisClient = redisClient;
            _redisClient.Build(Settings.ConfigData.RedisConnString, Settings.ConfigData.RedisDBNumForPlcCache);
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            Task t = DoWork();
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }


        //private readonly SemaphoreSlim _updateSemaphore = new SemaphoreSlim(2); // 限制同时最多2个更新操作并发执行
        private async Task DoWork()
        {
            await Task.Run(async () =>
            {

                while (true)
                {
                    //SSXAllow 点位如果是一就代表允许放料



                    PlcTagValue? ssxvvalue = _plcService.ReadPlcTag("Plc1", "SSXAllow");
                    if (ssxvvalue != null)
                    {
                        if (ssxvvalue.Value == "1")
                        {
                            //下发空箱补充的任务 

      

                            // 构造请求参数  
                            CTUOutData data = new CTUOutData
                            {
                                manageTypeCode = "SSXCTUNpFullStockOut",
                                endCellCode = "92-1-2"
                            };

                            // 调用接口  
                            CTUOutResponse? response = await CreateCTUOutAsync(data);

                            // 处理返回结果  
                            if (response != null)
                            {
                                Console.WriteLine($"创建输送线空箱补充任任务成功,起点: {response.startCellCode}->终点：{response.endCellCode}");
                                Console.WriteLine($"空箱子码为: {response.stockBarcode}");
                                // ... 其他属性  
                            }
                            else
                            {
                                Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},调用接口失败,当前点位可能已经存在任务");
                                _logger.Info("调用接口失败,当前点位可能已经存在任务");

                              
                            }




                        }
                    }

                   // bool writeSuccess = await _plcService.WritePlcTagAsync("Plc2", "TraySsxHeart", "1").ConfigureAwait(false);

                    await Task.Delay(30000).ConfigureAwait(false); //30秒判断一次
                    //await Task.Delay(1000).ConfigureAwait(false); //30秒判断一次


                }


            });
        }


        public async Task<CTUOutResponse?> CreateCTUOutAsync(CTUOutData data)
        {
            using (HttpClient client = new HttpClient())
            {
                // 1. 序列化对象为 JSON 字符串  
                string jsonString = JsonSerializer.Serialize(data);

                // 2. 创建 StringContent 对象  
                var content = new StringContent(jsonString, Encoding.UTF8, "application/json");

                // 3. 调用 PostAsync 方法  
                HttpResponseMessage response = await client.PostAsync("http://192.168.20.93:5000/StockTasks/createCTUOut", content);
               // HttpResponseMessage response = await client.PostAsync("http://localhost:5000/StockTasks/createCTUOut", content);

                // 4. 确保请求成功  
                if (response.IsSuccessStatusCode)
                {
                    // 5. 反序列化 JSON 响应为 CTUOutResponse 对象  
                    string responseContent = await response.Content.ReadAsStringAsync();
                    CTUOutResponse? result = JsonSerializer.Deserialize<CTUOutResponse>(responseContent);
                    return result;
                }
                else
                {
                    // 处理错误情况，例如记录日志或抛出异常  
                    Console.WriteLine($"请求失败: {response.StatusCode}");
                    return null;
                }
            }
        }


        // 定义输入参数模型  
        public class CTUOutData
        {
            public string? manageTypeCode { get; set; }
            public string? endCellCode { get; set; }
        }

        // 定义返回参数模型  
        public class CTUOutResponse
        {
            public int manageTypeCode { get; set; }
            public string? stockBarcode { get; set; }
            public int startCellId { get; set; }
            public string? startCellCode { get; set; }
            public int endCellId { get; set; }
            public string? endCellCode { get; set; }
            public int manageStatus { get; set; }
            public int planId { get; set; }
            public object? manageLaneWay { get; set; } // 可能是 null  
            public DateTime lastModificationTime { get; set; }
            public object? lastModifierId { get; set; } // 可能是 null  
            public DateTime creationTime { get; set; }
            public object? creatorId { get; set; } // 可能是 null  
            public int id { get; set; }
        }

    }
}
