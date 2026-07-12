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
using System.Reflection.Metadata;
using Shared.HttpHelp;

namespace Ecs.BgJob
{
    /// <summary>
    ///缓存输送线的后台
    /// </summary>
    public class StationHCStockJob : IHostedService, IDisposable
    {
        private readonly IStationService _stationService;

        private readonly ILog _logger;

        private readonly IPlcService _plcService;



        private readonly IRedisClient _redisClient;


        public CancellationTokenSource JobCancelSource { get; set; }
        public CancellationToken JobCancelToken { get; set; }
        public CancellationTokenSource StepCancelSource { get; set; }
        public CancellationToken StepCancelToken { get; set; }
        private readonly IScannerService _scannerService;

        private const int mDelayTime = 200;

        private const int allotPosition = 1;
        private const string plcName = "Plc2";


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
            { EnumStep.WaitGotoBranchDone, "等待托盘到达入库位置" },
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


        public StationHCStockJob(ILog logger,
            IStationService stationSvc,
            IPlcService plcSvc,
            IScannerService scannerService,
            IRedisClient redisClient)
        {
            _logger = logger;
            _stationService = stationSvc;
            _plcService = plcSvc;
            _scannerService = scannerService;
          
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

                   

                    if (_plcService.IsPlcTagValueChange(plcName, "HcPosition"))
                    {
                       


                        var plcva =await  _plcService.ReadPlcTagAsync(plcName, "HcPosition").ConfigureAwait(false);

                        StationInfo = $"收到Plc的到达入库位的信号";
                        _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);

                        if (plcva != null)
                        {
                            Console.WriteLine($"\n时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},收到Plc的到到位信号,当前到位信号的值为{plcva.Value}");
                        }
                        break;
                    }
                    StationInfo = $"等待新容器到达输送线缓存位";
                }
            });
        }


        //正式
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


                    StationInfo = $"等待缓存线扫码完成完成";
                    _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                    string zscanRslt = string.Empty;
                    string yscanRslt = string.Empty;


                    //第一步开始 左右扫码
                    int leftCount = 0; //下层线尾左扫码次数
                    int rightCount = 0; //下层线尾右扫码次数
                    bool leftScanSuc= false; 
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

                    //调用WMS容器绑定的接口 将容器绑定在缓存线出口位置
                    try
                    {
                        var rebindRequest = new
                        {
                            storageBoxBarcode = lxcode,
                            newCellName = "92-4-1",
                            ctnrTyp = "1"
                        };

                        _logger.Info($"调用WMS容器绑定接口：容器编号={lxcode}, 新仓位=91-4-1", GetType().FullName);

                        var response = await RestApi.PostAsync<object>("http://192.168.20.93:5000", "/StorageBoxs/rebindCell", rebindRequest);
                        //var response = await RestApi.PostAsync<object>("http://localhost:5000", "/StorageBoxs/rebindCell", rebindRequest);
                        if (response != null)
                        {
                            StationInfo = $"WMS容器绑定成功：容器编号={lxcode}";
                            _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                            Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}, WMS容器绑定成功：{lxcode}");
                        }
                        else
                        {
                            StationInfo = $"WMS容器绑定失败：返回结果为空";
                            _logger.Error($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                        }
                    }
                    catch (Exception ex)
                    {
                        StationInfo = $"调用WMS容器绑定接口失败：{ex.Message}";
                        _logger.Error($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                        Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}, WMS容器绑定接口调用失败：{ex.Message}");
                    }





                    break;


                }
            });
        }

        //测试
        private async Task Step_WaitWorkbinScanComplete_cs()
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


                    StationInfo = $"等待缓存线扫码完成完成";
                    _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                    string zscanRslt ="213123123123123123";
                    string yscanRslt = "1349";


                   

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

                    //调用WMS容器绑定的接口 将容器绑定在缓存线出口位置
                    try
                    {
                        var rebindRequest = new
                        {
                            storageBoxBarcode = lxcode,
                            newCellName = "92-4-1",
                            ctnrTyp = "1"
                        };

                        _logger.Info($"调用WMS容器绑定接口：容器编号={lxcode}, 新仓位=91-4-1", GetType().FullName);

                        //var response = await RestApi.PostAsync<object>("http://192.168.20.93:5000", "/StorageBoxs/rebindCell", rebindRequest);
                        var response = await RestApi.PostAsync<object>("http://localhost:5000", "/StorageBoxs/rebindCell", rebindRequest);
                        if (response != null)
                        {
                            StationInfo = $"WMS容器绑定成功：容器编号={lxcode}";
                            _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                            Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}, WMS容器绑定成功：{lxcode}");
                        }
                        else
                        {
                            StationInfo = $"WMS容器绑定失败：返回结果为空";
                            _logger.Error($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                        }
                    }
                    catch (Exception ex)
                    {
                        StationInfo = $"调用WMS容器绑定接口失败：{ex.Message}";
                        _logger.Error($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                        Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}, WMS容器绑定接口调用失败：{ex.Message}");
                    }





                    break;


                }
            });
        }


        public string GetLeftScanCode()
        {
            string scanRslt;
            //向scan服务发送检查命令  再接收回检测结果
            Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},向缓存左扫码枪服务送扫码指令");
            string retChannel = Guid.NewGuid().ToString();
            bool r = _scannerService.SendScannerCmdAsync(Settings.ConfigData.hczScannerSvrName, retChannel).Result;
            if (!r)
            {
                Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},向缓存左扫码枪服务送扫码指令失败");

                StationInfo = $"向扫码枪服务{Settings.ConfigData.hczScannerSvrName}发送扫码指令失败";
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
                        Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},下后左码为" + scanRslt);
                        _redisClient.SetHashValue($"{StationCode}.RealTime", "ZTempCode", $"{scanRslt}");
                        break;
                    }

                }

                long thisPoint = DateTime.Now.Ticks;
                TimeSpan span = new TimeSpan(thisPoint - firstPoint);
                if (span.TotalMilliseconds > 10000)
                {
                    scanRslt = "Error: Timeover";
                    Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},下后左扫码超时失败，" + scanRslt);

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
            Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},缓存后右扫码枪服务送扫码指令");
            string retChannel = Guid.NewGuid().ToString();
            bool r = _scannerService.SendScannerCmdAsync(Settings.ConfigData.hcyScannerSvrName, retChannel).Result;
            if (!r)
            {
                Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},缓存后右扫码枪服务送扫码指令失败");

                StationInfo = $"向扫码枪服务{Settings.ConfigData.hcyScannerSvrName}发送扫码指令失败";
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
                        Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},下后右码为" + scanRslt);
                        _redisClient.SetHashValue($"{StationCode}.RealTime", "YTempCode", $"{scanRslt}");
                        break;
                    }

                }

                long thisPoint = DateTime.Now.Ticks;
                TimeSpan span = new TimeSpan(thisPoint - firstPoint);
                if (span.TotalMilliseconds > 10000)
                {
                    scanRslt = "Error: Timeover";
                    Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},下后右扫码超时失败，" + scanRslt);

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
