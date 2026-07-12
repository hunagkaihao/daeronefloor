using Ecs.Domain.Alloting;
using Ecs.Domain.Alloting.Models;
using Ecs.Domain.Plcs;
using Ecs.Domain.Plcs.Tags;
using Ecs.Domain.Scanners;
using Ecs.Domain.Stations;
using Ecs.Domain.DaerSsx.Models;
using Ecs.EfCore.Repositories;
using Ecs.Service.Alloting;
using Ecs.Service.Plcs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Shared.Config;
using Shared.HttpHelp;
using Shared.Logger.ILogger;
using Shared.Redis.IRedisCli;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Ecs.BgJob
{
    /// <summary>
    ///2号滑道的后台
    /// </summary>
    public class StationHdTwoStockJob : IHostedService, IDisposable
    {
        private readonly IStationService _stationService;

        private readonly ILog _logger;

        private readonly IPlcService _plcService;

        private readonly IServiceScopeFactory _serviceScopeFactory;

        private readonly IRedisClient _redisClient;


        public CancellationTokenSource JobCancelSource { get; set; }
        public CancellationToken JobCancelToken { get; set; }
        public CancellationTokenSource StepCancelSource { get; set; }
        public CancellationToken StepCancelToken { get; set; }
        private readonly IScannerService _scannerService;

        private const int mDelayTime = 200;

        private const int allotPosition = 1;
        private const string plcName = "Plc1";


        #region 站点代码及名称
        public string StationCode { get; set; } = string.Empty;
        public string StationName { get; set; } = string.Empty;
        private void InitStationCodeAndName()
        {
            StationCode = GetType().Name;
            StationName = StationCode;
        }
        #endregion

        #region 站点步骤
        private enum EnumStep
        {
            ResetStep = 100,
            NoStep = 101,
            WaitGotoBranchDone = 1, //注意：从1开始
            WaitCreateTask

        }
        private readonly Dictionary<EnumStep, string> StepName = new()
        {
            { EnumStep.ResetStep, "步骤复位" },
            { EnumStep.NoStep, "无步骤" },
            { EnumStep.WaitGotoBranchDone, "等待容器到达1号滑道入库位置" },
            { EnumStep.WaitCreateTask, "创建叉车空满交换任务" },

        };
        private EnumStep mStep;
        private EnumStep Step
        {
            get => mStep;
            set
            {
                mStep = value;
                _stationService.UpdateStationInfo(StationCode, "Step", value.ToString());
                _stationService.UpdateStationInfo(StationCode, "StepName", StepName[value]);
            }
        }
        private void InitStep()
        {
            string? step = _stationService.GetStationInfo(StationCode, "Step");
            if (!Enum.TryParse<EnumStep>(step, out EnumStep enumStep)) //还没有步骤信息
            {
                mStep = (EnumStep)1;
                _stationService.UpdateStationInfo(StationCode, "Step", mStep.ToString());
                _stationService.UpdateStationInfo(StationCode, "StepName", StepName[mStep]);
            }
            else
            {
                mStep = enumStep;
                _stationService.UpdateStationInfo(StationCode, "StepName", StepName[mStep]);
            }
        }

        private EnumStep mJumpStep;
        private EnumStep JumpStep
        {
            get { return mJumpStep; }
            set { mJumpStep = value; }
        }
        #endregion

        #region 站点信息
        private string mStationInfo = string.Empty;
        private string StationInfo
        {
            get => mStationInfo;
            set
            {
                value = $"{value}, {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
                mStationInfo = value;
                _stationService.UpdateStationInfo(StationCode, "StepInfo", value);
            }
        }
        private void InitStationInfo()
        {
            string? info = _stationService.GetStationInfo(StationCode, "StepInfo");
            if (info == null)
            {
                mStationInfo = "";
                _stationService.UpdateStationInfo(StationCode, "StepInfo", "");
                return;
            }
            mStationInfo = info;
        }
        #endregion

        #region 站点当前订单号
        private string mOrderCode = string.Empty;
        private string OrderCode
        {
            get => mOrderCode;
            set
            {
                mOrderCode = value;
                _stationService.UpdateStationInfo(StationCode, "OrderCode", value);
            }
        }
        private void InitOrderCode()
        {
            string? odCode = _stationService.GetStationInfo(StationCode, "OrderCode");
            if (odCode == null)
            {
                mOrderCode = "";
                _stationService.UpdateStationInfo(StationCode, "OrderCode", "");
                return;
            }
            mOrderCode = odCode;
        }
        #endregion

        public Task StartAsync(CancellationToken cancellationToken)
        {

            _ = Task.Run(async () =>
            {
                await Task.Delay(3000).ConfigureAwait(false);
                await WorkAsync().ConfigureAwait(false);
            });

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        public void Dispose()
        {

        }


        public StationHdTwoStockJob(ILog logger,
            IStationService stationSvc,
            IPlcService plcSvc,
            IScannerService scannerService,
            IRedisClient redisClient,
            IServiceScopeFactory serviceScopeFactory)
        {
            _logger = logger;
            _stationService = stationSvc;
            _plcService = plcSvc;
            _scannerService = scannerService;
            _serviceScopeFactory = serviceScopeFactory;

            _redisClient = redisClient;

            _redisClient.Build(Settings.ConfigData.RedisConnString, Settings.ConfigData.RedisDBNumForEcs);


            JumpStep = EnumStep.NoStep;
            InitStationCodeAndName();
            InitStep();
            InitStationInfo();
            InitOrderCode();

            JobCancelSource = new CancellationTokenSource();
            JobCancelToken = JobCancelSource.Token;

            StepCancelSource = new CancellationTokenSource();
            StepCancelToken = StepCancelSource.Token;
        }

        /// <summary>
        /// 实现步骤复位的对外接口
        /// </summary>
        public void StepReset()
        {
            JumpStep = EnumStep.ResetStep;
            StepCancelSource.Cancel();
        }

        /// <summary>
        /// 步骤跳转
        /// 若JumpStep属性不是EnumStep.NoStep，则跳转到JumpStep，否则跳转到指定的nextStep
        /// </summary>
        /// <param name="nextStep"></param>
        private void Jumpto(EnumStep nextStep)
        {
            if (JumpStep == EnumStep.NoStep)
                Step = nextStep;
            else
                Step = JumpStep;
        }


        public async Task WorkAsync()
        {
            await Task.Run(async () =>
            {
                while (true)
                {
                    if (JobCancelToken.IsCancellationRequested)
                    {
                        break;
                    }

                    await Task.Delay(mDelayTime).ConfigureAwait(false);

                    if (Step == EnumStep.ResetStep)
                    {
                        Step_ResetStep();
                    }


                    if (Step == EnumStep.WaitGotoBranchDone)
                    {
                        await Step_WaitGotoBranchDone().ConfigureAwait(false);
                        Jumpto(EnumStep.WaitCreateTask);
                    }

                    if (Step == EnumStep.WaitCreateTask)
                    {
                        await Step_WaitCreateTask().ConfigureAwait(false);
                        Jumpto(EnumStep.WaitGotoBranchDone);
                    }

                    //Do something
                }
            });
        }

        /// <summary>
        /// 完成步骤复位，步骤回到第一个步骤
        /// 如果有其它数据需要更改，也在此函数内完成更改
        /// 注意：JumpStep属性必须赋值为EnumStep.NoStep
        /// </summary>
        private void Step_ResetStep()
        {
            Step = (EnumStep)1;

            mStationInfo = "";
            _stationService.UpdateStationInfo(StationCode, "StepInfo", "");

            OrderCode = "";

            JumpStep = EnumStep.NoStep;


            _redisClient.SetHashValue($"{StationCode}.RealTime", "LLPosPalletCode", "");



            StepCancelSource = new CancellationTokenSource();
            StepCancelToken = StepCancelSource.Token;
        }

        private async Task Step_WaitGotoBranchDone()
        {
            await Task.Run(async () =>
            {


                while (true)
                {
                    if (StepCancelToken.IsCancellationRequested)
                    {
                        break;
                    }

                    await Task.Delay(mDelayTime).ConfigureAwait(false);

                    /*if (_stationService.IsNotifierValChanged($"StepResetBanding") == true)
                    {
                        StepReset();
                        StationInfo = $"料箱位已复位";
                        _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                        continue;
                    }*/



                    if (_plcService.IsPlcTagValueChange(plcName, "HdTwoPosition"))
                    {



                        var plcva = await _plcService.ReadPlcTagAsync(plcName, "HdTwoPosition").ConfigureAwait(false);

                        StationInfo = $"收到Plc的到达入库位的信号";
                        _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);

                        if (plcva != null)
                        {
                            Console.WriteLine($"\n时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},收到Plc的滑道入库位的到位信号,当前到位信号的值为{plcva.Value}");
                        }
                        break;
                    }
                    StationInfo = $"等待新容器到达滑道入库位";
                }
            });
        }



        private async Task Step_WaitCreateTask()
        {
            await Task.Run(async () =>
            {

                while (true)
                {
                    if (StepCancelToken.IsCancellationRequested)
                    {
                        break;
                    }

                    await Task.Delay(mDelayTime).ConfigureAwait(false);

                    /*if (_stationService.IsNotifierValChanged($"StepResetBanding") == true)
                    {
                        StepReset();
                        StationInfo = $"料箱位已复位";
                        _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                        continue;
                    }*/


                    StationInfo = $"等待创建滑道的空满交换任务";
                    _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);

                    string Acode= Settings.ConfigData.HdTwoCode; 
                    string Dcode;

                    // 判断当前点（HdTwo）的库位状态是否为enable
                    bool hdTwoCodeEnabled = false;
                    using (var scope = _serviceScopeFactory.CreateScope())
                    {
                        var dbContext = scope.ServiceProvider.GetRequiredService<EcsDbContext>();
                        hdTwoCodeEnabled = await dbContext.StockLocations
                            .AnyAsync(l => l.LocationCode == Settings.ConfigData.HdTwoCode && l.RunStatus == "enable");
                    }

                    // 如果HdTwo点位不是enable状态，等待并跳过本次循环
                    if (!hdTwoCodeEnabled)
                    {
                        StationInfo = $"HdTwo库位状态不是enable，等待中...";
                        _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                        await Task.Delay(2000);
                        continue;
                    }

                    //第一步 判断3，4滑道哪个为空箱接口点
                    while (true)
                    {
                        //判断滑道3，4是否有货
                        var hdThreeHave = await _plcService.ReadPlcTagAsync(plcName, "HdThreeHave").ConfigureAwait(false);
                        var hdFourHave = await _plcService.ReadPlcTagAsync(plcName, "HdFourHave").ConfigureAwait(false);

                        //调用数据库表stocklocation表中 查看locationcode HdThreeCode ，HdFourCode 的值的runstatu  是否为enable 
                        bool hd3codeNoTask = false;
                        bool hd4codeNoTask = false;
                        
                        using (var scope = _serviceScopeFactory.CreateScope())
                        {
                            var dbContext = scope.ServiceProvider.GetRequiredService<EcsDbContext>();
                            hd3codeNoTask = await dbContext.StockLocations
                                .AnyAsync(l => l.LocationCode == Settings.ConfigData.HdThreeCode && l.RunStatus == "enable");
                            
                            hd4codeNoTask = await dbContext.StockLocations
                                .AnyAsync(l => l.LocationCode == Settings.ConfigData.HdFourCode && l.RunStatus == "enable");
                        }




                        //hdThreeHave 1 表示有货
                        if (hdThreeHave!=null && hdThreeHave.Value != "1" && hd3codeNoTask==true)   
                        {
                            Dcode = Settings.ConfigData.HdThreeCode;
                            break;
                        }
                        else if (hdFourHave!=null && hdFourHave.Value != "1" && hd4codeNoTask == true)
                        {
                            Dcode = Settings.ConfigData.HdFourCode;
                            break;

                        }
                        else
                        {
                            StationInfo = $"空箱滑道均满载，等待空位中。";
                            _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                            await Task.Delay(2000);
                        }

                    }

                    //第二步开始 创建ABCD空满交换任务 
                    
                    // 先对A点和C点进行绑定操作
                    bool bindSuc = await BindAcAndCcPoints(Acode, Settings.ConfigData.SSXSCode);
                    
                    if (!bindSuc)
                    {
                        StationInfo = $"绑定A点和C点失败";
                        _logger.Error($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                        await Task.Delay(1000);
                        continue;
                    }

                    while (true)
                    {

                        // 调用rcs接口 创建abcd四个点位的空满交换任务

                        bool createSuc = await CreateRcsCTUTaskAsync(Acode, Settings.ConfigData.SSXXCode, Settings.ConfigData.SSXSCode, Dcode);

                        if (createSuc)
                        {

                            StationInfo = $"滑道任务创建成功。";
                            _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);

                            // 通知空箱子出来
                            _stationService.NotifyStation("HDTask");
                            _logger.Info($"已通知HDTask：空箱子出来", GetType().FullName);

                            await Task.Delay(200);
                            break;
                        }
                        else
                        {
                            StationInfo = $"等待生成空满交换搬运任务";
                            _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                            await Task.Delay(500);
                        }
                    }
                    break;

                }
            });
        }

        /// <summary>
        /// 创建RCS CTU空满交换任务
        /// </summary>
        /// <param name="startCode">起始位置</param>
        /// <param name="endCode">目标位置</param>
        /// <param name="ssxXCode">双层输送线下层入口编码</param>
        /// <param name="ssxSCode">双层输送线上层出口编码</param>
        /// <returns></returns>
        private async Task<bool> CreateRcsCTUTaskAsync(string startCode, string ssxXCode, string ssxSCode, string endCode)
        {
            try
            {
                // 生成请求编号（任务编号与请求编号共用）
                string reqCode = Guid.NewGuid().ToString("N");
                string taskCode = reqCode;

                // 构造站点集合（包含起始、终点和双层输送线的起始、终点）
                string[] userCallCodePath = { startCode + "${05}", ssxXCode + "${05}", ssxSCode + "${05}", endCode + "${05}" };

                // 容器编码使用null
                string ctnrCode = null;

                // 任务类型从配置文件读取
                string taskTyp = Settings.ConfigData.RCSTaskType;
                
                // 容器类型从配置文件读取
                string ctnrTyp = Settings.ConfigData.RCSContainerType;
                
                _logger.Info($"开始创建RCS CTU空满交换任务: 从 {startCode} 通过双层输送线到 {endCode}", GetType().FullName);
                
                // 调用本地RCS接口创建任务
                var result = await CreateRcsTaskLocalAsync(reqCode, taskTyp, ctnrTyp, userCallCodePath, taskCode, ctnrCode);
                
                if (result.Code == "0")
                {
                    _logger.Info($"RCS CTU任务创建成功: {result.Message}", GetType().FullName);
                    Console.WriteLine($"\n========== 任务创建成功 ==========");
                    Console.WriteLine($"时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                    Console.WriteLine($"任务编号: {taskCode}");
                    Console.WriteLine($"起点: {startCode}");
                    Console.WriteLine($"终点: {endCode}");
                    Console.WriteLine($"双层输送线下层: {ssxXCode}");
                    Console.WriteLine($"双层输送线上层: {ssxSCode}");
                    Console.WriteLine($"路径: {string.Join(" -> ", userCallCodePath)}");
                    Console.WriteLine($"=====================================\n");
                    
                    // 任务创建成功，保存到数据库并更新库位状态
                    using (var scope = _serviceScopeFactory.CreateScope())
                    {
                        var dbContext = scope.ServiceProvider.GetRequiredService<EcsDbContext>();
                        
                        // 保存任务
                        var locationTask = new LocationTask
                        {
                            TaskCode = taskCode,
                            PointA = startCode,
                            PointD = endCode,
                            TaskStatus = "执行中",
                            CreatedAt = DateTime.UtcNow
                        };
                        dbContext.LocationTasks.Add(locationTask);
                        Console.WriteLine($"任务已保存到数据库: {taskCode}");
                        
                        // 更新A点（起点）库位状态为 selected
                        var startLocation = await dbContext.StockLocations
                            .FirstOrDefaultAsync(l => l.LocationCode == startCode);
                        if (startLocation != null)
                        {
                            startLocation.RunStatus = "select";
                            startLocation.UpdatedAt = DateTime.UtcNow;
                            _logger.Info($"更新A点库位状态为 selected: {startCode}");
                            Console.WriteLine($"✓ A点库位状态更新为selected: {startCode}");
                        }
                        
                        // 更新B点（双层输送线下层入口）库位状态为 selected
                        var ssxXLocation = await dbContext.StockLocations
                            .FirstOrDefaultAsync(l => l.LocationCode == ssxXCode);
                        if (ssxXLocation != null)
                        {
                            ssxXLocation.RunStatus = "select";
                            ssxXLocation.UpdatedAt = DateTime.UtcNow;
                            _logger.Info($"更新B点库位状态为 selected: {ssxXCode}");
                            Console.WriteLine($"✓ B点库位状态更新为selected: {ssxXCode}");
                        }
                        
                        // 更新C点（双层输送线上层出口）库位状态为 selected
                        var ssxSLocation = await dbContext.StockLocations
                            .FirstOrDefaultAsync(l => l.LocationCode == ssxSCode);
                        if (ssxSLocation != null)
                        {
                            ssxSLocation.RunStatus = "select";
                            ssxSLocation.UpdatedAt = DateTime.UtcNow;
                            _logger.Info($"更新C点库位状态为 selected: {ssxSCode}");
                            Console.WriteLine($"✓ C点库位状态更新为selected: {ssxSCode}");
                        }
                        
                        // 更新D点（终点）库位状态为 selected
                        var endLocation = await dbContext.StockLocations
                            .FirstOrDefaultAsync(l => l.LocationCode == endCode);
                        if (endLocation != null)
                        {
                            endLocation.RunStatus = "select";
                            endLocation.UpdatedAt = DateTime.UtcNow;
                            _logger.Info($"更新D点库位状态为 selected: {endCode}");
                            Console.WriteLine($"✓ D点库位状态更新为selected: {endCode}");
                        }
                        
                        await dbContext.SaveChangesAsync();
                    }
                    
                    Console.WriteLine($"✓ 数据库保存完成！\n");
                    _logger.Info($"任务已保存到数据库: {taskCode}");
                    
                 
                    
                    return true;
                }
                else
                {
                    _logger.Error($"RCS CTU任务创建失败: Code={result.Code}, Message={result.Message}", GetType().FullName);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"创建RCS CTU任务时发生异常: {ex.Message}", GetType().FullName);
                return false;
            }
        }

        /// <summary>
        /// 本地调用RCS接口创建任务
        /// </summary>
        private async Task<ResultAgvTaskDto> CreateRcsTaskLocalAsync(string reqCode, string taskTyp, string ctnrTyp, string[] userCallCodePath, string taskCode, string boxCode)
        {
            // 创建DTO对象
            GenAgvTaskDto dto = new GenAgvTaskDto
            {
                ReqCode = reqCode,
                ReqTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                ClientCode = "TTECS",
                TaskTyp = taskTyp,
                UserCallCodePath = userCallCodePath,
                TaskCode = taskCode,
                CtnrTyp = ctnrTyp,
                CtnrCode = boxCode
            };

            string cmsserver = Settings.ConfigData.CMSServer ?? "http://localhost:8080";
            string agvEnable = Settings.ConfigData.AGVEnable ?? "false";

            if (agvEnable.Equals("true"))
            {
                try
                {
                    _logger.Info($"调用RCS接口创建任务，任务编号: {taskCode}");

                  
                    // 使用RestApi发送请求
                    var response = await Shared.HttpHelp.RestApi.PostAsync<ResultAgvTaskDto>("http://192.168.20.93:8182",
                             "/rcms/services/rest/hikRpcService/genAgvSchedulingTask", dto);

                    _logger.Info($"RCS任务执行结果: {response.Message}");
                    return response;
                }
                catch (Exception ex)
                {
                    _logger.Error($"调用RCS接口失败: {ex.Message}");
                    return new ResultAgvTaskDto("1", $"调用RCS接口失败: {ex.Message}", reqCode, "");
                }
            }
            else
            {
                _logger.Info($"AGV功能未启用，模拟返回成功");
                return new ResultAgvTaskDto("0", "成功", reqCode, "");
            }
        }

        /// <summary>
        /// AGV任务DTO
        /// </summary>
        public class GenAgvTaskDto
        {
            public string ReqCode { get; set; } = string.Empty;
            public string ReqTime { get; set; } = string.Empty;
            public string ClientCode { get; set; } = string.Empty;
            public string TaskTyp { get; set; } = string.Empty;
            public string[] UserCallCodePath { get; set; } = Array.Empty<string>();
            public string TaskCode { get; set; } = string.Empty;
            public string CtnrTyp { get; set; } = string.Empty;
            public string CtnrCode { get; set; } = string.Empty;
        }

        /// <summary>
        /// AGV任务返回DTO
        /// </summary>
        public class ResultAgvTaskDto
        {
            public ResultAgvTaskDto()
            {
            }

            public ResultAgvTaskDto(string code, string message, string reqCode, string data)
            {
                Code = code;
                Message = message;
                ReqCode = reqCode;
                Data = data;
            }

            public string Code { get; set; } = string.Empty;
            public string Message { get; set; } = string.Empty;
            public string ReqCode { get; set; } = string.Empty;
            public string Data { get; set; } = string.Empty;
        }

        /// <summary>
        /// 绑定A点和C点（容器与仓位绑定）
        /// </summary>
        /// <param name="aCode">A点仓位编码</param>
        /// <param name="cCode">C点仓位编码</param>
        /// <returns></returns>
        private async Task<bool> BindAcAndCcPoints(string aCode, string cCode)
        {
            try
            {
                string reqCode = Guid.NewGuid().ToString("N");
                string containerType = "3"; // 容器类型
                string containerNum = null; 
                
                _logger.Info($"开始绑定A点和C点: A={aCode}, C={cCode}", GetType().FullName);
                
                // 绑定A点
                var resultA = await BindRcsTaskAsync(reqCode, aCode, containerType, aCode, containerNum, "1");
                if (resultA.Code != "0")
                {
                    _logger.Error($"绑定A点失败: {resultA.Message}");
                    return false;
                }
                
                // A点绑定成功，更新库位状态为有货
                using (var scopeA = _serviceScopeFactory.CreateScope())
                {
                    var dbContextA = scopeA.ServiceProvider.GetRequiredService<EcsDbContext>();
                    var aLocation = await dbContextA.StockLocations
                        .FirstOrDefaultAsync(l => l.LocationCode == aCode);
                    if (aLocation != null)
                    {
                        aLocation.LocationStatus = "Have";
                        aLocation.UpdatedAt = DateTime.UtcNow;
                        await dbContextA.SaveChangesAsync();
                        _logger.Info($"更新A点库位状态为有货: {aCode}");
                    }
                }
                
                // 绑定C点
                string reqCodeC = Guid.NewGuid().ToString("N");
                var resultC = await BindRcsTaskAsync(reqCodeC, cCode, containerType, cCode, containerNum, "1");
                if (resultC.Code != "0")
                {
                    _logger.Error($"绑定C点失败: {resultC.Message}");
                    return false;
                }
                
                // C点绑定成功，更新库位状态为有货
                using (var scopeC = _serviceScopeFactory.CreateScope())
                {
                    var dbContextC = scopeC.ServiceProvider.GetRequiredService<EcsDbContext>();
                    var cLocation = await dbContextC.StockLocations
                        .FirstOrDefaultAsync(l => l.LocationCode == cCode);
                    if (cLocation != null)
                    {
                        cLocation.LocationStatus = "Have";
                        cLocation.UpdatedAt = DateTime.UtcNow;
                        await dbContextC.SaveChangesAsync();
                        _logger.Info($"更新C点库位状态为有货: {cCode}");
                    }
                }
                
                _logger.Info($"A点和C点绑定成功", GetType().FullName);
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error($"绑定A点和C点时发生异常: {ex.Message}", GetType().FullName);
                return false;
            }
        }

        /// <summary>
        /// 调用RCS绑定/解绑接口
        /// </summary>
        private async Task<ResultAgvTaskDto> BindRcsTaskAsync(string reqCode, string stgBinCode, string ctnrTyp, string ctnrCode, string ctnrNum, string indBind)
        {
            // 创建DTO对象
            BindCtnrAndBinDto dto = new BindCtnrAndBinDto
            {
                ReqCode = reqCode,
                ReqTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                ClientCode = "TTECS",
                StgBinCode = stgBinCode,
                CtnrTyp = ctnrTyp,
                CtnrCode = ctnrCode,
                CtnrNum = ctnrNum,
                IndBind = indBind
            };

            string cmsserver = Settings.ConfigData.CMSServer ?? "http://localhost:8080";
            string agvEnable = Settings.ConfigData.AGVEnable ?? "false";

            if (agvEnable.Equals("true"))
            {
                try
                {
                    _logger.Info($"调用RCS绑定/解绑接口，仓位: {stgBinCode}, 操作: {(indBind == "1" ? "绑定" : "解绑")}");

                    var response = await RestApi.PostAsync<ResultAgvTaskDto>("http://192.168.20.93:8182",
"/rcms/services/rest/hikRpcService/bindCtnrAndBin", dto);

                    _logger.Info($"RCS绑定/解绑结果: {response.Message}");
                    return response;
                }
                catch (Exception ex)
                {
                    _logger.Error($"调用RCS绑定/解绑接口失败: {ex.Message}");
                    return new ResultAgvTaskDto("1", $"调用RCS接口失败: {ex.Message}", reqCode, "");
                }
            }
            else
            {
                _logger.Info($"AGV功能未启用，模拟返回成功");
                return new ResultAgvTaskDto("0", "成功", reqCode, "");
            }
        }

        /// <summary>
        /// AGV绑定/解绑DTO
        /// </summary>
        public class BindCtnrAndBinDto
        {
            public string ReqCode { get; set; } = string.Empty;
            public string ReqTime { get; set; } = string.Empty;
            public string ClientCode { get; set; } = string.Empty;
            public string StgBinCode { get; set; } = string.Empty;
            public string CtnrCode { get; set; } = string.Empty;
            public string CtnrTyp { get; set; } = string.Empty;
            public string CtnrNum { get; set; } = string.Empty;
            public string IndBind { get; set; } = string.Empty;
        }

    }
}
