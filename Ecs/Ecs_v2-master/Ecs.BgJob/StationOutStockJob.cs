using Ecs.Domain.Alloting.Models;
using Ecs.Domain.Alloting;
using Ecs.Domain.Plcs;
using Ecs.Domain.Stations;
using Ecs.EfCore.Repositories;
using Microsoft.Extensions.Hosting;
using Shared.Logger.ILogger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Ecs.Domain.Plcs.Tags;
using System.Runtime.InteropServices.JavaScript;
using Shared.Config;
using Shared.Redis.IRedisCli;
using Ecs.Service.Alloting;
using Ecs.Domain.Scanners;
using Ecs.Service.Plcs;
using System.Reflection.Metadata.Ecma335;
using System.Text.Json;
using System.Runtime.CompilerServices;
using System.Net.Sockets;
using System.Net;
using Ecs.Domain.DaerSsx;
using Ecs.Service.DaerSsx;
using Ecs.Domain.DaerSsx.Models;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.DependencyInjection;
using Shared.HttpHelp;

namespace Ecs.BgJob
{
    /// <summary>
    ///上层供应商取料位的后台任务
    /// </summary>
    public class StationOutStockJob : IHostedService, IDisposable
    {
        private readonly IStationService _stationService;

        private readonly ILog _logger;

        private readonly IPlcService _plcService;



        private readonly IRedisClient _redisClient;

        private readonly IDaerSsxService _daerSsxService;

        private readonly IServiceScopeFactory _serviceScopeFactory;

        private static string OutStockRcsTaskTyp => Settings.ConfigData.RCSOutStockSingleDirectionTaskType ?? "F017";

        public CancellationTokenSource JobCancelSource { get; set; }
        public CancellationToken JobCancelToken { get; set; }
        public CancellationTokenSource StepCancelSource { get; set; }
        public CancellationToken StepCancelToken { get; set; }
        private readonly IScannerService _scannerService;

        private const int mDelayTime = 1000;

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
            WaitGotoBranchDone= 1, //注意：从1开始
            WaitWorkbinScanComplete

        }
        private readonly Dictionary<EnumStep, string> StepName = new()
        {
            { EnumStep.ResetStep, "步骤复位" },
            { EnumStep.NoStep, "无步骤" },
            { EnumStep.WaitGotoBranchDone, "等待托盘到达出库位置" },
            { EnumStep.WaitWorkbinScanComplete, "等待托盘扫码完成" },
   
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


        public StationOutStockJob(ILog logger,
            IStationService stationSvc,
            IPlcService plcSvc,
            IScannerService scannerService,
            IDaerSsxService daerSsxService,
            IRedisClient redisClient,
            IServiceScopeFactory serviceScopeFactory)
        {
            _logger = logger;
            _stationService = stationSvc;
            _plcService = plcSvc;
            _scannerService = scannerService;
          
            _redisClient = redisClient;
            _daerSsxService= daerSsxService;
            _serviceScopeFactory = serviceScopeFactory;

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
                        Jumpto(EnumStep.WaitWorkbinScanComplete);
                    }

                    if (Step == EnumStep.WaitWorkbinScanComplete)
                    {
                        await Step_WaitWorkbinScanComplete().ConfigureAwait(false);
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

                    if (_stationService.IsNotifierValChanged($"StepResetBanding") == true)
                    {
                        StepReset();
                        StationInfo = $"料箱位已复位";
                        _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                        continue;
                    }

                    StationInfo = $"等待供应商下发出空料箱任务";

                    //读取出箱任务表中 还未完成的任务
                    var outTaskList= await _daerSsxService.GetPendingOutBoxTasksAsync();

                    if (outTaskList == null || outTaskList.Count == 0)
                    {
                        continue;
                    }

                    // 列表非空，取出第一条数据  
                    var firstTask = outTaskList.FirstOrDefault(); // 使用 FirstOrDefault，避免空列表异常 
                    if (firstTask != null)
                    {

                      

                        
                        var recBoxList = await _daerSsxService.GetBoxRecordsByTaskIdAsync(firstTask.Id);

                        // 寻找 BoxNumber 为空的记录  
                        var emptyBoxRecords = recBoxList.Where(record => string.IsNullOrEmpty(record.BoxNumber)).ToList();
                        int emptyBoxCount = emptyBoxRecords.Count;

                        StationInfo = $"收到有供应商代码为{firstTask.SupplierCode},还有{emptyBoxCount}个取空箱任务还没完成";
                        _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);

                        // 寻找 BoxNumber 为空的记录  
                        var emptyBoxRecord = recBoxList.FirstOrDefault(record => string.IsNullOrEmpty(record.BoxNumber));
                        if (emptyBoxRecord != null)
                        {


                            //等待plc到达 开始下面的任务流程
                            while (true)
                            {
                                var spnode = _plcService.ReadPlcTag(plcName, "SPosition");
                              //if (_plcService.IsPlcTagValueChange(plcName, "SPosition"))
                                if (spnode!=null &&spnode.Value=="1")
                                {
                                    var plcva = await _plcService.ReadPlcTagAsync(plcName, "SPosition").ConfigureAwait(false);

                                    StationInfo = $"收到Plc的到达供应商取空箱位的信号";
                                    _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);

                                    if (plcva != null)
                                    {
                                        Console.WriteLine($"\n时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},收到Plc的到达料箱出库位的信号,当前到位信号的值为{plcva.Value}");
                                    }
                                    break;
                                }
                                await Task.Delay(500).ConfigureAwait(false);
                            }

                            //设置信号为0
                            while (true)
                            {
                                if (!await _plcService.WritePlcTagAsync(plcName, "SPosition", "0"))
                                {
                                    StationInfo = $"通知plc1.SScanOver失败";
                                    _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                                    await Task.Delay(1000).ConfigureAwait(false);
                                    continue;
                                }
                                else
                                {
                                    StationInfo = $"通知plc1.SScanOver成功";
                                    _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);

                                   
                                    break;
                                }
                            }

                            break;




                        }
                        
                    }

                    StationInfo = $"等待供应商下发出空料箱任务";
                }
            });
        }

        private async Task Step_WaitWorkbinScanComplete()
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

                    if (_stationService.IsNotifierValChanged($"StepResetBanding") == true)
                    {
                        StepReset();
                        StationInfo = $"料箱位已复位";
                        _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                        continue;
                    }


                    StationInfo = $"等待上层扫码完成完成";
                    _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                    string zscanRslt = "";
                    string yscanRslt = "";


                    //第一步开始 左右扫码
                    int leftCount = 0; //下层线头左扫码次数
                    int rightCount = 0; //下层线头右扫码次数
                    bool leftScanSuc = false;
                    bool rightScanSuc = false;
                    while (true)
                    {

                        if (!leftScanSuc)
                        {
                            zscanRslt = GetLeftScanCode();
                            if (zscanRslt.StartsWith("Error"))
                            {
                                Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},上层左扫码失败{leftCount + 1}次");
                                StationInfo = $"上层左扫码失败{leftCount + 1}次";
                                _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);

                                await Task.Delay(2000);
                                leftCount++;

                            }
                            else
                            {
                                leftScanSuc = true;
                                if (zscanRslt.Length < 10) break;  //俩边只要读到一边是料箱码就行
                            }
                        }


                        if (!rightScanSuc)
                        {
                            yscanRslt = GetRightScanCode();
                            if (yscanRslt.StartsWith("Error"))
                            {
                                Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},上层右扫码失败{rightCount + 1}次");
                                StationInfo = $"上层右扫码失败{rightCount + 1}次";
                                _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);

                                await Task.Delay(2000);
                                rightCount++;

                            }
                            else
                            {
                                rightScanSuc = true;
                                if (yscanRslt.Length < 10) break;  //俩边只要读到一边是料箱码就行
                            }
                        }

                        if (leftScanSuc == true && rightScanSuc == true)
                        {

                            StationInfo = $"上层扫码完成";
                            _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                            break;
                        }

                    }

                    //***判断哪个是料箱码  
                    string mcode = "";
                    string lxcode = "";
                    if (zscanRslt.Length < 10 && !zscanRslt.StartsWith("Error"))
                    {
                        mcode = yscanRslt;
                        lxcode = zscanRslt;
                    }
                    else if (yscanRslt.Length < 10 && !yscanRslt.StartsWith("Error"))
                    {
                       
                        mcode = zscanRslt;
                        lxcode = yscanRslt;
                    }
                    else
                    {
                        StationInfo = $"未获取到有效的料箱码";
                        _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                        await Task.Delay(1000).ConfigureAwait(false);
                        continue;
                    }

                    while (true)
                    {
                        if (!await _plcService.WritePlcTagAsync(plcName, "SScanOver", "1"))
                        {
                            StationInfo = $"通知plc1.SScanOver失败";
                            _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                            await Task.Delay(1000);
                            continue;
                        }
                        else
                        {
                            StationInfo = $"通知plc1.SScanOver成功";
                            _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                            break;
                        }
                    }


                    //更新表供应商表的信息
                    //读取出箱任务表中 还未完成的任务
                    var outTaskList = await _daerSsxService.GetPendingOutBoxTasksAsync();

                    if (outTaskList == null || outTaskList.Count == 0)
                    {
                        continue;
                    }

                    // 列表非空，取出第一条数据  
                    var firstTask = outTaskList.FirstOrDefault(); // 使用 FirstOrDefault，避免空列表异常 
                    if (firstTask != null)
                    {

                        var recBoxList = await _daerSsxService.GetBoxRecordsByTaskIdAsync(firstTask.Id);

                        // 寻找 BoxNumber 为空的记录  
                        var emptyBoxRecord = recBoxList.FirstOrDefault(record => string.IsNullOrEmpty(record.BoxNumber));
                        if (emptyBoxRecord != null)
                        {
                            var updateOk = await _daerSsxService.UpdateBoxRecordAsync(emptyBoxRecord.Id, lxcode);
                            if (updateOk)
                            {
                                StationInfo = $"供应商{firstTask.SupplierCode},已取出一个料箱{lxcode}，还剩{recBoxList.Count - 1}个料箱未取";
                                _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);

                                await DispatchOutStockF017RcsTaskAsync().ConfigureAwait(false);
                            }
                        }
                    }

                    break;


                }
            });
        }

        private async Task Step_WaitWorkbinScanComplete_CS()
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

                    if (_stationService.IsNotifierValChanged($"StepResetBanding") == true)
                    {
                        StepReset();
                        StationInfo = $"料箱位已复位";
                        _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                        continue;
                    }


                   
                    string zscanRslt = "sadasdasdasdas";
                    string yscanRslt = "1188";

                    //***判断哪个是料箱码  哪个是物料码
                    string mcode = "";
                    string lxcode = "";
                    if (zscanRslt.Length > 10)
                    {
                        mcode = zscanRslt;
                        lxcode = yscanRslt;
                    }
                    else if (yscanRslt.Length > 10)
                    {
                        mcode = yscanRslt;
                        lxcode = zscanRslt;
                    }
                    else
                    {
                        StationInfo = $"未获取到有效的物料码";
                        _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                        await Task.Delay(1000).ConfigureAwait(false);
                        continue;
                    }

                    //更新表供应商表的信息
                    //读取出箱任务表中 还未完成的任务
                    var outTaskList = await _daerSsxService.GetPendingOutBoxTasksAsync();

                    if (outTaskList == null || outTaskList.Count == 0)
                    {
                        continue;
                    }

                    // 列表非空，取出第一条数据  
                    var firstTask = outTaskList.FirstOrDefault(); // 使用 FirstOrDefault，避免空列表异常 
                    if (firstTask != null)
                    {
                        //获取该供应商任务的取箱项
                        var recBoxList = await _daerSsxService.GetBoxRecordsByTaskIdAsync(firstTask.Id);

                     
                        // 寻找 BoxNumber 为空的记录  
                        var emptyBoxRecord = recBoxList.FirstOrDefault(record => string.IsNullOrEmpty(record.BoxNumber));

                        // 寻找 BoxNumber 为空的记录  
                        var emptyBoxRecords = recBoxList.Where(record => string.IsNullOrEmpty(record.BoxNumber)).ToList();
                        int emptyBoxCount = emptyBoxRecords.Count;

                        if (emptyBoxRecord != null)
                        {
                           await  _daerSsxService.UpdateBoxRecordAsync(emptyBoxRecord.Id, lxcode);

                          
                            StationInfo = $"供应商{firstTask.SupplierCode},已取出一个料箱{lxcode}，还剩{emptyBoxCount - 1}个料箱未取";
                            _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                            Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},{StationInfo}");

                        }
                    }

                    break;


                }
            });
        }

        /// <summary>
        /// 扫码更新 BoxRecord 成功后：从 SSXS（上层出口）搬运空箱至滑道3或4；RCS 任务模板见配置 RCSOutStockSingleDirectionTaskType。
        /// 终点选择与 StationHdOneStockJob 一致：PLC HdThreeHave/HdFourHave 为 1 表示有货，仅非1 且对应库位 RunStatus=enable 可选；优先滑道3。
        /// </summary>
        private async Task DispatchOutStockF017RcsTaskAsync()
        {
            string startCode = Settings.ConfigData.SSXSCode;
            string typ = OutStockRcsTaskTyp;

            while (true)
            {
                if (StepCancelToken.IsCancellationRequested)
                {
                    return;
                }

                bool startEnable = false;
                using (var scopeStart = _serviceScopeFactory.CreateScope())
                {
                    var dbContext = scopeStart.ServiceProvider.GetRequiredService<EcsDbContext>();
                    startEnable = await dbContext.StockLocations
                        .AnyAsync(l => l.LocationCode == startCode && l.RunStatus == "enable")
                        .ConfigureAwait(false);
                }

                if (!startEnable)
                {
                    StationInfo = $"出库{typ}：起点{startCode}不可用(enable)，等待...";
                    _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                    await Task.Delay(2000).ConfigureAwait(false);
                    continue;
                }

                string? endCode = null;
                while (endCode == null)
                {
                    if (StepCancelToken.IsCancellationRequested)
                    {
                        return;
                    }

                    var hdThreeHave = await _plcService.ReadPlcTagAsync(plcName, "HdThreeHave").ConfigureAwait(false);
                    var hdFourHave = await _plcService.ReadPlcTagAsync(plcName, "HdFourHave").ConfigureAwait(false);

                    bool hd3codeNoTask = false;
                    bool hd4codeNoTask = false;
                    using (var scope = _serviceScopeFactory.CreateScope())
                    {
                        var dbContext = scope.ServiceProvider.GetRequiredService<EcsDbContext>();
                        hd3codeNoTask = await dbContext.StockLocations
                            .AnyAsync(l => l.LocationCode == Settings.ConfigData.HdThreeCode && l.RunStatus == "enable")
                            .ConfigureAwait(false);
                        hd4codeNoTask = await dbContext.StockLocations
                            .AnyAsync(l => l.LocationCode == Settings.ConfigData.HdFourCode && l.RunStatus == "enable")
                            .ConfigureAwait(false);
                    }

                    // HdThreeHave / HdFourHave 为 1 表示有货（满载），仅无货且库位 enable 可作为终点
                    if (hdThreeHave != null && hdThreeHave.Value != "1" && hd3codeNoTask)
                    {
                        endCode = Settings.ConfigData.HdThreeCode;
                    }
                    else if (hdFourHave != null && hdFourHave.Value != "1" && hd4codeNoTask)
                    {
                        endCode = Settings.ConfigData.HdFourCode;
                    }
                    else
                    {
                        StationInfo = $"出库{typ}：空箱滑道均满载或库位不可用，等待空位中。";
                        _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                        await Task.Delay(2000).ConfigureAwait(false);
                    }
                }

                if (!await BindOutStockStartPointAsync(startCode).ConfigureAwait(false))
                {
                    StationInfo = $"出库{typ}：绑定起点失败，重试...";
                    _logger.Error($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                    await Task.Delay(1000).ConfigureAwait(false);
                    continue;
                }

                while (true)
                {
                    if (StepCancelToken.IsCancellationRequested)
                    {
                        return;
                    }

                    if (await CreateRcsF017SingleDirectionTaskAsync(startCode, endCode).ConfigureAwait(false))
                    {
                        StationInfo = $"出库{typ}搬运任务已创建: {startCode}->{endCode}";
                        _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                        return;
                    }

                    StationInfo = $"等待生成出库{typ}搬运任务";
                    _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                    await Task.Delay(500).ConfigureAwait(false);
                }
            }
        }

        private async Task<bool> BindOutStockStartPointAsync(string startCode)
        {
            try
            {
                string typ = OutStockRcsTaskTyp;
                string reqCode = Guid.NewGuid().ToString("N");
                string containerType = Settings.ConfigData.RCSContainerType ?? "3";
                string? containerNum = null;

                _logger.Info($"出库{typ}：绑定起点 {startCode}", GetType().FullName);
                var resultA = await BindRcsTaskAsync(reqCode, startCode, containerType, startCode, containerNum, "1");
                if (resultA.Code != "0")
                {
                    _logger.Error($"出库{typ}：绑定起点失败: {resultA.Message}");
                    return false;
                }

                using (var scopeA = _serviceScopeFactory.CreateScope())
                {
                    var dbContextA = scopeA.ServiceProvider.GetRequiredService<EcsDbContext>();
                    var loc = await dbContextA.StockLocations
                        .FirstOrDefaultAsync(l => l.LocationCode == startCode)
                        .ConfigureAwait(false);
                    if (loc != null)
                    {
                        loc.LocationStatus = "Have";
                        loc.UpdatedAt = DateTime.UtcNow;
                        await dbContextA.SaveChangesAsync().ConfigureAwait(false);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.Error($"出库{OutStockRcsTaskTyp}：绑定起点异常: {ex.Message}", GetType().FullName);
                return false;
            }
        }

        private async Task<bool> CreateRcsF017SingleDirectionTaskAsync(string startCode, string endCode)
        {
            try
            {
                string taskTyp = OutStockRcsTaskTyp;
                string reqCode = Guid.NewGuid().ToString("N");
                string taskCode = reqCode;
                string[] userCallCodePath = { startCode + "${05}", endCode + "${05}" };
                string? ctnrCode = null;
                string ctnrTyp = Settings.ConfigData.RCSContainerType ?? "3";

                _logger.Info($"出库{taskTyp}：创建 {startCode}->{endCode}", GetType().FullName);
                var result = await CreateRcsTaskLocalAsync(reqCode, taskTyp, ctnrTyp, userCallCodePath, taskCode, ctnrCode);

                if (result.Code != "0")
                {
                    _logger.Error($"出库{taskTyp}：RCS返回失败 Code={result.Code}, {result.Message}", GetType().FullName);
                    return false;
                }

                using (var scope = _serviceScopeFactory.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<EcsDbContext>();

                    var locationTask = new LocationTask
                    {
                        TaskCode = taskCode,
                        PointA = startCode,
                        PointD = endCode,
                        TaskStatus = "执行中",
                        CreatedAt = DateTime.UtcNow
                    };
                    dbContext.LocationTasks.Add(locationTask);

                    var startLocation = await dbContext.StockLocations
                        .FirstOrDefaultAsync(l => l.LocationCode == startCode)
                        .ConfigureAwait(false);
                    if (startLocation != null)
                    {
                        startLocation.RunStatus = "select";
                        startLocation.UpdatedAt = DateTime.UtcNow;
                    }

                    var endLocation = await dbContext.StockLocations
                        .FirstOrDefaultAsync(l => l.LocationCode == endCode)
                        .ConfigureAwait(false);
                    if (endLocation != null)
                    {
                        endLocation.RunStatus = "select";
                        endLocation.UpdatedAt = DateTime.UtcNow;
                    }

                    await dbContext.SaveChangesAsync().ConfigureAwait(false);
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.Error($"出库{OutStockRcsTaskTyp}：创建任务异常: {ex.Message}", GetType().FullName);
                return false;
            }
        }

        private async Task<ResultAgvTaskDto> CreateRcsTaskLocalAsync(string reqCode, string taskTyp, string ctnrTyp, string[] userCallCodePath, string taskCode, string? boxCode)
        {
            var dto = new GenAgvTaskDto
            {
                ReqCode = reqCode,
                ReqTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                ClientCode = "TTECS",
                TaskTyp = taskTyp,
                UserCallCodePath = userCallCodePath,
                TaskCode = taskCode,
                CtnrTyp = ctnrTyp,
                CtnrCode = boxCode ?? string.Empty
            };

            string agvEnable = Settings.ConfigData.AGVEnable ?? "false";

            if (agvEnable.Equals("true"))
            {
                try
                {
                    var response = await RestApi.PostAsync<ResultAgvTaskDto>("http://192.168.20.93:8182",
                        "/rcms/services/rest/hikRpcService/genAgvSchedulingTask", dto);
                    return response;
                }
                catch (Exception ex)
                {
                    _logger.Error($"出库{taskTyp}：调用RCS失败: {ex.Message}", GetType().FullName);
                    return new ResultAgvTaskDto("1", $"调用RCS接口失败: {ex.Message}", reqCode, "");
                }
            }

            _logger.Info($"AGV功能未启用，出库{taskTyp}模拟RCS成功", GetType().FullName);
            return new ResultAgvTaskDto("0", "成功", reqCode, "");
        }

        private async Task<ResultAgvTaskDto> BindRcsTaskAsync(string reqCode, string stgBinCode, string ctnrTyp, string ctnrCode, string? ctnrNum, string indBind)
        {
            var dto = new BindCtnrAndBinDto
            {
                ReqCode = reqCode,
                ReqTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                ClientCode = "TTECS",
                StgBinCode = stgBinCode,
                CtnrTyp = ctnrTyp,
                CtnrCode = ctnrCode,
                CtnrNum = ctnrNum ?? string.Empty,
                IndBind = indBind
            };

            string agvEnable = Settings.ConfigData.AGVEnable ?? "false";

            if (agvEnable.Equals("true"))
            {
                try
                {
                    var response = await RestApi.PostAsync<ResultAgvTaskDto>("http://192.168.20.93:8182",
                        "/rcms/services/rest/hikRpcService/bindCtnrAndBin", dto);
                    return response;
                }
                catch (Exception ex)
                {
                    return new ResultAgvTaskDto("1", $"调用RCS接口失败: {ex.Message}", reqCode, "");
                }
            }

            return new ResultAgvTaskDto("0", "成功", reqCode, "");
        }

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

        public string GetLeftScanCode()
        {
            string scanRslt;
            //向scan服务发送检查命令  再接收回检测结果
            Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},向上左扫码枪服务送扫码指令");
            string retChannel = Guid.NewGuid().ToString();
            bool r = _scannerService.SendScannerCmdAsync(Settings.ConfigData.szScannerSvrName, retChannel).Result;
            if (!r)
            {
                Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},向上左扫码枪服务送扫码指令失败");

                StationInfo = $"向扫码枪服务{Settings.ConfigData.xhzScannerSvrName}发送扫码指令失败";
                _redisClient.RemoveKey(retChannel);
                return "Error:发送扫码指令失败";
            }
            long firstPoint = DateTime.Now.Ticks;

            while (true)
            {
                Thread.Sleep(50);

               
                string? scanDate = _scannerService.GetScanResultAsync(retChannel).Result;
                if (scanDate != null)
                {

                    scanRslt = RemoveNewlines(scanDate);  //去掉\n\r
                    if (scanRslt != null && scanRslt != string.Empty && scanRslt != "")
                    {
                        Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},上左码为" + scanRslt);
                        _redisClient.SetHashValue($"{StationCode}.RealTime", "ZTempCode", $"{scanRslt}");
                        break;
                    }

                }

                long thisPoint = DateTime.Now.Ticks;
                TimeSpan span = new TimeSpan(thisPoint - firstPoint);
                if (span.TotalMilliseconds > 10000)
                {
                    scanRslt = "Error: Timeover";
                    Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},上左扫码超时失败，" + scanRslt);

                    _redisClient.SetHashValue($"{StationCode}.RealTime", "ZTempCode", $"");
                    break;
                }
            }

            _redisClient.RemoveKey(retChannel);

            //如果扫码失败或超时做处理-回到第一步 等待托盘到达

            if (scanRslt.StartsWith("Error"))
            {
                return "Error";
            }

            return scanRslt;

        }

        public string GetRightScanCode()
        {
            string scanRslt;
            //向scan服务发送检查命令  再接收回检测结果
            Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},向上右扫码枪服务送扫码指令");
            string retChannel = Guid.NewGuid().ToString();
            bool r = _scannerService.SendScannerCmdAsync(Settings.ConfigData.syScannerSvrName, retChannel).Result;
            if (!r)
            {
                Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},向上右扫码枪服务送扫码指令失败");

                StationInfo = $"向扫码枪服务{Settings.ConfigData.xhyScannerSvrName}发送扫码指令失败";
                _redisClient.RemoveKey(retChannel);
                return "Error:发送扫码指令失败";
            }
            long firstPoint = DateTime.Now.Ticks;

            while (true)
            {
                Thread.Sleep(50);


                string? scanDate = _scannerService.GetScanResultAsync(retChannel).Result;
                if (scanDate != null)
                {

                    scanRslt = RemoveNewlines(scanDate);  //去掉\n\r
                    if (scanRslt != null && scanRslt != string.Empty && scanRslt != "")
                    {
                        Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},上右码为" + scanRslt);
                        _redisClient.SetHashValue($"{StationCode}.RealTime", "YTempCode", $"{scanRslt}");
                        break;
                    }

                }

                long thisPoint = DateTime.Now.Ticks;
                TimeSpan span = new TimeSpan(thisPoint - firstPoint);
                if (span.TotalMilliseconds > 10000)
                {
                    scanRslt = "Error: Timeover";
                    Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},上右扫码超时失败，" + scanRslt);

                    _redisClient.SetHashValue($"{StationCode}.RealTime", "YTempCode", $"");
                    break;
                }
            }

            _redisClient.RemoveKey(retChannel);

            //如果扫码失败或超时做处理-回到第一步 等待托盘到达

            if (scanRslt.StartsWith("Error"))
            {
                return "Error";
            }

            return scanRslt;

        }

        public string RemoveNewlines(string s)
        {
            // 使用 TrimEnd 去除字符串末尾的 \n 和 \r  
            return s.TrimEnd('\r', '\n');
        }
     

        

 


     
    }
}
