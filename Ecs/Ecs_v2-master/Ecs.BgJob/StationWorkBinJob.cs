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
using System.Net.Http.Headers;
using Ecs.Domain.Models;
using System.Text.Json.Nodes;
using Microsoft.VisualBasic;
using Ecs.Domain.DaerSsx;
using System.Globalization;

namespace Ecs.BgJob
{
    /// <summary>
    ///下层称重信息获取位置的后台任务
    /// </summary>
    public class StationWorkBinJob : IHostedService, IDisposable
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

        private readonly IDaerSsxService _daerSsxService;

        private const int mDelayTime = 200;

        private const int allotPosition = 1;
        private const string plcName = "Plc1";

        //private string? jsonData;//通过查询ASN获得的相关信息 

        // private int quantity = 0;  //数量缓存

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


        public StationWorkBinJob(ILog logger,
            IStationService stationSvc,
            IPlcService plcSvc,
            IScannerService scannerService,
            IRedisClient redisClient,
            IDaerSsxService daerSsxService)
        {
            _logger = logger;
            _stationService = stationSvc;
            _plcService = plcSvc;
            _scannerService = scannerService;

            _redisClient = redisClient;
            _daerSsxService = daerSsxService;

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

        /// <summary>组盘成功后：按扫码更新 PuAsnListDetails，满量时异步推送 ERP（正式/测试共用）。</summary>
        private async Task AfterBindGoodsSucceededAsync(string lxcode, string mcode, double weight, List<Goods> material)
        {
            string[] mcodes = mcode.Split(',');
            if (mcodes.Length < 5
                || string.IsNullOrWhiteSpace(mcodes[0])
                || !decimal.TryParse(mcodes[4].Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var boxQtyFromScan))
            {
                StationInfo = $"物料码缺少第5段数量或格式错误，无法更新 ASN 明细，{mcode}";
                _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                return;
            }

            string cInv = mcodes[0].Trim();
            string? cBatch = mcodes.Length > 1 ? mcodes[1].Trim() : null;
            if (string.IsNullOrEmpty(cBatch))
                cBatch = null;

            var (asnDetail, completedNow, accumulateErr) = await _daerSsxService
                .AccumulatePuAsnListDetailAsync(cInv, cBatch, boxQtyFromScan)
                .ConfigureAwait(false);

            if (!string.IsNullOrEmpty(accumulateErr))
            {
                StationInfo = accumulateErr;
                _logger.Error($"{StepName[Step]}: {accumulateErr}", GetType().FullName);
                return;
            }

            if (asnDetail == null)
            {
                StationInfo = $"未找到未完成的 ASN 明细(存货 {cInv}，批次 {cBatch ?? "(空)"})，跳过累计与 ERP";
                _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                return;
            }

            StationInfo = $"料箱{lxcode}组盘成功，ASN 累计 {asnDetail.OverQuantity}/{asnDetail.IpoQuantity}，{asnDetail.Status}";
            _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);

            if (!completedNow || !asnDetail.IpoQuantity.HasValue)
                return;

            var erpDataAche = new ErpDataAche
            {
                ccode = asnDetail.Ccode,
                cordercode = asnDetail.COrderCode ?? "",
                ipoquantity = (int)decimal.Truncate(asnDetail.IpoQuantity.Value)
            };
            var inumForErp = (int)decimal.Truncate(asnDetail.IpoQuantity.Value); //这里不能使用入库数量 得改成 入库了多少箱的数量

            _ = Task.Run(async () =>
            {
                StationInfo = $"ERP推送已启动";
                _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                Console.WriteLine($"ERP推送已启动,等待下一次订单入库。\n");

                try
                {
                    bool erpPushResult = await PushToErp(lxcode, weight, material, mcode, erpDataAche, inumForErp).ConfigureAwait(false);
                    if (!erpPushResult)
                    {
                        Console.WriteLine($"推送到ERP失败");
                        _logger.Error($"推送到ERP失败，任务单号：{erpDataAche.cordercode}", GetType().FullName);
                    }
                    else
                    {
                        Console.WriteLine("ERP推送成功！");
                        _logger.Info($"ERP推送成功!", GetType().FullName);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"推送到ERP过程中发生异常: {ex.Message}");
                    _logger.Error($"推送到ERP过程中发生异常: {ex.Message}", GetType().FullName);
                }
            });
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

                    if (_stationService.IsNotifierValChanged($"ForceScan_{StationCode}") == true)
                    {
                        StationInfo = $"强制扫码已触发，跳过到位检测";
                        _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                        break;
                    }
                    
                    if (_plcService.IsPlcTagValueChange(plcName, "XQPosition"))
                    {
                        var plcva = await _plcService.ReadPlcTagAsync(plcName, "XQPosition").ConfigureAwait(false);

                        StationInfo = $"收到Plc的到达入库位的信号";
                        _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);

                        if (plcva != null)
                        {
                            Console.WriteLine($"\n时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},收到Plc的到达料箱绑定位的信号,当前到位信号的值为{plcva.Value}");
                        }

                        break;
                    }
                    StationInfo = $"等待托盘到达料箱输送线入库位";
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

                    StationInfo = $"等待下层线头扫码完成完成和称重数据获取完成";
                    _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                    string zscanRslt = string.Empty;
                    string yscanRslt = string.Empty;

                    //第一步开始 左右扫码
                    int leftCount = 0; //下层线头左扫码次数
                    int rightCount = 0; //下层线头右扫码次数
                    bool leftScanSuc = false;
                    bool rightScanSuc = false;
                    double weight = 0;
                    bool abnormalWeight = false;

                    while (true)
                    {
                        if (abnormalWeight)
                        {
                            break;
                        }

                        //第一步 获取通过tcp协议获取重量，超重就告知plc  return
                        weight = await GetWeight();

                        if (weight < 50)
                        {
                            Console.WriteLine($"托盘重量差异，等待下一次托盘到达称重");
                            StationInfo = $"托盘重量差异，等待下一次托盘到达称重";
                            _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                            await Task.Delay(1000).ConfigureAwait(false);
                            abnormalWeight = true;
                            break;
                        }

                        if (!leftScanSuc)
                        {
                            zscanRslt = GetLeftScanCode();
                            if (zscanRslt.StartsWith("Error"))
                            {
                                Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},下层线头左扫码失败{leftCount + 1}次");
                                StationInfo = $"下层线头左扫码失败{leftCount + 1}次";
                                _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);

                                await Task.Delay(2000);
                                leftCount++;

                            }
                            else
                            {
                                leftScanSuc = true;
                            }
                        }

                        if (!rightScanSuc)
                        {
                            yscanRslt = GetRightScanCode();
                            if (yscanRslt.StartsWith("Error"))
                            {
                                Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},下层线头右扫码失败{rightCount + 1}次");
                                StationInfo = $"下层线头右扫码失败{rightCount + 1}次";
                                _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);

                                await Task.Delay(2000);
                                rightCount++;

                            }
                            else
                            {
                                rightScanSuc = true;
                            }
                        }

                        if (leftScanSuc == true && rightScanSuc == true)
                        {

                            StationInfo = $"下层线头扫码完成";
                            _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                            break;
                        }

                    }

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

                    var material = await GetGoodsByCodeAsync(mcode.Substring(0, 9));
                    string[] materialgysph = mcode.Split(',');
                    string gysph = materialgysph[1];
                    string[] gysandpi = gysph.Split('P');
                    // 检查 material 是否为 null 并且是否包含商品  
                    if (material != null && material.Count > 0)
                    {
                        // 修改每个商品的 Quantity  
                        foreach (var item in material)
                        {
                            // 根据你的需求修改数量，这里假设将数量增加 1  
                            item.quantity = (decimal)weight - 32;   //减去32去空料箱重量
                            item.processStatus = "来料";
                            item.materialstatus = "合格";
                        }
                        material[0].goodsProperty1 = gysandpi[0];
                        material[0].goodsProperty2 = gysandpi[1];
                    }
                    if (material != null)
                    {
                        //调用组盘接口
                        bool boo = await BindGoodsAsync(lxcode, material, "", "");  //后俩个参数为物料状态 跟工序状态
                        if (boo)
                        {
                            await AfterBindGoodsSucceededAsync(lxcode, mcode, weight, material).ConfigureAwait(false);
                        }
                        else
                        {
                            Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},料箱{lxcode}组盘失败");

                            StationInfo = $"料箱{lxcode}组盘失败";
                            _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                            await Task.Delay(2000);
                            continue;
                        }
                    }
                    else
                    {
                        StationInfo = $"未识别该物料码的信息，{mcode}";
                        _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                        await Task.Delay(1000).ConfigureAwait(false);
                        continue;
                    }

                    /*    #region 弃用

                   //第二部下发入库请求
                   while (true)
                   {

                       //***调用wms的物料组盘托接口，料箱码，重量，以及物料码
                       bool boo = await PostDataAsync(zscanRslt, 0, 0, "2");    // 1是叉车  2是ctu

                       if (boo)
                       {
                           Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},料箱{lxcode}组盘成功，等待新的料箱到达");

                           StationInfo = $"料箱{lxcode}组盘成功";
                           _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                           break;
                       }
                       else
                       {
                           Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},料箱{lxcode}组盘失败");

                           StationInfo = $"料箱{lxcode}组盘失败";
                           _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                           await Task.Delay(5000);
                       }

                   }

                   await _plcService.WritePlcTagAsync(plcName, "WorkbinScanOver", "1").ConfigureAwait(false);
                   #endregion*/

                    while (true)
                    {
                        if (!await _plcService.WritePlcTagAsync(plcName, "XQScanOver", "1"))
                        {
                            StationInfo = $"通知plc1.XQScanOver失败";
                            _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                            await Task.Delay(1000);
                            continue;
                        }
                        else
                        {
                            StationInfo = $"通知plc1.XQScanOver成功";
                            _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                            break;
                        }
                    }

                    break;
                }
            });
        }


        /// <summary>
        /// 测试
        /// </summary>
        /// <returns></returns>
        private async Task Step_WaitWorkbinScanCompletecs()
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


                    StationInfo = $"等待下层线头扫码完成完成和称重数据获取完成";
                    _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                    string zscanRslt = "1602";
                    string yscanRslt = "100110014,250114P1028,,,2500,,";

                    double weight = 485.5;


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


                    var material = await GetGoodsByCodeAsync(mcode.Substring(0, 9));
                    // 检查 material 是否为 null 并且是否包含商品  
                    if (material != null && material.Count > 0)
                    {
                        // 修改每个商品的 Quantity  
                        foreach (var item in material)
                        {
                            // 根据你的需求修改数量，这里假设将数量增加 1  
                            item.quantity = (decimal)weight;
                            item.processStatus = "来料";
                            item.materialstatus = "合格";
                        }
                    }

                    if (material != null)
                    {
                        //调用组盘接口
                        //bool boo = await BindGoodsAsync(lxcode, material, "", "");  //后俩个参数为物料状态 跟工序状态
                        bool boo = true;
                        if (boo)
                        {
                            await AfterBindGoodsSucceededAsync(lxcode, mcode, weight, material).ConfigureAwait(false);
                            Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},料箱{lxcode}组盘成功(测试流程)，ASN/ERP 逻辑与正式一致。\n");
                        }
                        else
                        {
                            Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},料箱{lxcode}组盘失败");

                            StationInfo = $"料箱{lxcode}组盘失败";
                            _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                            await Task.Delay(2000);
                            continue;
                        }
                    }
                    else
                    {
                        StationInfo = $"未识别该物料码的信息，{mcode}";
                        _logger.Info($"{StepName[Step]}: {StationInfo}", GetType().FullName);
                        await Task.Delay(1000).ConfigureAwait(false);
                        continue;
                    }


                    break;


                }
            });
        }
        public string GetLeftScanCode()
        {
            string scanRslt;
            //向scan服务发送检查命令  再接收回检测结果
            Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},向下前左扫码枪服务送扫码指令");
            string retChannel = Guid.NewGuid().ToString();
            bool r = _scannerService.SendScannerCmdAsync(Settings.ConfigData.xqzScannerSvrName, retChannel).Result;
            if (!r)
            {
                Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},向下前左扫码枪服务送扫码指令失败");

                StationInfo = $"向扫码枪服务{Settings.ConfigData.xqzScannerSvrName}发送扫码指令失败";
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
                        Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},下前左码为" + scanRslt);
                        _redisClient.SetHashValue($"{StationCode}.RealTime", "ZTempCode", $"{scanRslt}");
                        break;
                    }

                }

                long thisPoint = DateTime.Now.Ticks;
                TimeSpan span = new TimeSpan(thisPoint - firstPoint);
                if (span.TotalMilliseconds > 10000)
                {
                    scanRslt = "Error: Timeover";
                    Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},下前左扫码超时失败，" + scanRslt);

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
            Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},向下前右扫码枪服务送扫码指令");
            string retChannel = Guid.NewGuid().ToString();
            bool r = _scannerService.SendScannerCmdAsync(Settings.ConfigData.xqyScannerSvrName, retChannel).Result;
            if (!r)
            {
                Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},向下前右扫码枪服务送扫码指令失败");

                StationInfo = $"向扫码枪服务{Settings.ConfigData.xqyScannerSvrName}发送扫码指令失败";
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
                        Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},下前右码为" + scanRslt);
                        _redisClient.SetHashValue($"{StationCode}.RealTime", "YTempCode", $"{scanRslt}");
                        break;
                    }

                }

                long thisPoint = DateTime.Now.Ticks;
                TimeSpan span = new TimeSpan(thisPoint - firstPoint);
                if (span.TotalMilliseconds > 10000)
                {
                    scanRslt = "Error: Timeover";
                    Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},下前右扫码超时失败，" + scanRslt);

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

        public async Task<List<Goods>?> GetGoodsByCodeAsync(string goodsCode)
        {
            using (HttpClient client = new HttpClient())
            {
                // 设置请求的 URL，使用查询字符串传递参数  
                var baseUrl = $"http://192.168.20.93:5000/StorageBoxs/getListByScanGoodsCode?goodsCode={Uri.EscapeDataString(goodsCode)}";

                try
                {
                    // 发送 POST 请求 (注意：仍然是 POST，但参数在 URL 中)  
                    HttpResponseMessage response = await client.PostAsync(baseUrl, null); //  第二个参数是 content，这里传入 null，因为我们不需要请求体  

                    // 确保请求成功  
                    response.EnsureSuccessStatusCode();

                    // 读取响应内容  
                    string responseBody = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}, 响应内容: " + responseBody);

                    // 解析 JSON 响应  
                    try
                    {
                        var goodsList = JsonSerializer.Deserialize<List<Goods>>(responseBody);
                        // 处理 goodsList
                        return goodsList; // 返回商品列表  
                    }
                    catch (JsonException ex)
                    {
                        Console.WriteLine($"JSON 解析失败: {ex.Message}");
                        return null;
                    }



                }
                catch (HttpRequestException e)
                {
                    Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}, 请求错误: " + e.Message);
                    return null; // 请求失败，返回 null  
                }
                catch (JsonException e)
                {
                    Console.WriteLine($"时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}, 解析 JSON 时出错: " + e.Message);
                    return null; // JSON 解析失败，返回 null  
                }
            }
        }

        public async Task<bool> BindGoodsAsync(string storageBoxBarCode, List<Goods> goodsList, string materialStatus, string processStatus)
        {
            var url = "http://192.168.20.93:5000/StorageBoxs/bindGoodss";

            // 创建请求体对象  
            var requestBody = new
            {
                storageBoxBarCode,
                goodsList,
                materialStatus,
                processStatus
            };

            using (HttpClient client = new HttpClient())
            {
                // 将请求体序列化为 JSON  
                var jsonContent = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                try
                {
                    // 发送 POST 请求  
                    HttpResponseMessage response = await client.PostAsync(url, content);

                    // 确保请求成功  
                    response.EnsureSuccessStatusCode();

                    // 这里没有返回值，直接返回 true  
                    return true;
                }
                catch (HttpRequestException e)
                {
                    Console.WriteLine($"请求错误: {e.Message}");
                    return false; // 请求失败，返回 false  
                }
                catch (Exception e)
                {
                    Console.WriteLine($"发生错误: {e.Message}");
                    return false; // 其他错误处理  
                }
            }
        }


        public async Task<double> GetWeight()
        {
            return await WorkBinScaleReader.ReadWeightAsync(_logger, CancellationToken.None).ConfigureAwait(false);
        }

        private async Task<bool> PushToErp(string lxcode, double weight, List<Goods> material, string mcode, ErpDataAche erpDataAche, int inum)
        {
            try
            {
                if (!Settings.ConfigData.ErpPushEnable)
                {
                    var msg = $"ErpPushEnable=false，跳过真实 ERP 推送（PuArrVouch 等），模拟推送成功。料箱={lxcode}, ASN={erpDataAche?.ccode}";
                    Console.WriteLine($"\n时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}, {msg}");
                    _logger.Info(msg, GetType().FullName);
                    return true;
                }

                string token;
                var loginUrl = Settings.ConfigData.ErpLoginUrl?.Trim();
                if (string.IsNullOrEmpty(loginUrl))
                {
                    _logger.Error("配置 ErpLoginUrl 未设置，无法登录 ERP 获取 token", GetType().FullName);
                    return false;
                }

                // 1. 登录获取 token（地址来自 globalsettings.json 的 ErpLoginUrl）
                using (HttpClient loginClient = new HttpClient())
                {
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
                        _logger.Error($"登录ERP失败: {loginResult}");
                        return false;
                    }
                    Console.WriteLine($"登录ERP获取token成功");
                    token = loginObj.data.token;
                }

                // 2. 准备推送数据
                var pushData = new
                {
                    id = 1000000020,
                    cAsnCode = erpDataAche.ccode,
                    cVenCode = mcode.Substring(mcode.IndexOf('P') + 1, 4),  // 从物料码中提取供应商代码
                    cDepCode = "11",
                    cMaker = "张三",
                    cBusType = "普通采购",
                    cexch_name = "人民币",
                    cpocode = "CGPO2504270001",
                    cPtCode = 11,
                    itaxrate = 13,
                    iexchrate = 1,
                    cMemo = "",  // 添加料箱编号和重量信息
                    Data = new[]
                    {
                        new {
                            ivouchrowno = 1,
                            cWhCode = "200",
                            cInvCode = material[0].goodsCode,// 使用物料的料号
                            iQuantity = erpDataAche.ipoquantity,
                            iinvexchrate = 1500,
                            cunitid= "202",
                            iNum = 2,  //这里可能是箱数 ，先写死2箱吧
                            fRealQuantity = erpDataAche.ipoquantity,
                            fRealNumy= 2,//这里可能是箱数 ，先写死2箱吧
                            bGsp = 0,
                            cBatch = "250409F5048",
                            iPOsID = 1000104266,
                            cordercode = "CGPO2504270001"
                        }
                    }
                };

                // 修改序列化选项，确保不使用 Unicode 转义
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };

                // 记录推送参数到日志
                var pushDataJson = JsonSerializer.Serialize(pushData, options);
                Console.WriteLine($"\n时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},推送到ERP的参数：\n{pushDataJson}");
                _logger.Info($"准备推送到ERP的参数：{pushDataJson}", GetType().FullName);

                var pushUrl = Settings.ConfigData.ErpPuArrVouchUrl?.Trim();
                if (string.IsNullOrEmpty(pushUrl))
                {
                    _logger.Error("配置 ErpPuArrVouchUrl 未设置，无法推送到货单", GetType().FullName);
                    return false;
                }

                // 3. 推送数据到ERP（地址来自 globalsettings.json 的 ErpPuArrVouchUrl）
                using (HttpClient pushClient = new HttpClient())
                {
                    pushClient.Timeout = TimeSpan.FromSeconds(20);

                    // 修改 Authorization 头的设置方式
                    pushClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    pushClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    // 记录 token 和请求头信息到日志
                    Console.WriteLine($"\n时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},使用的token值：{token}");
                    _logger.Info($"使用的token值：{token}", GetType().FullName);

                    var pushContent = new StringContent(
                        pushDataJson,  // 直接使用已经序列化好的JSON字符串
                        Encoding.UTF8,
                        "application/json"
                    );

                    // 输出完整请求信息用于调试
                    Console.WriteLine($"请求URL: {pushUrl}");
                    Console.WriteLine($"Authorization: Bearer {token}");
                    Console.WriteLine($"Content-Type: {pushContent.Headers.ContentType}");
                    Console.WriteLine($"请求体: {pushDataJson}");

                    // 推送数据到ERP
                    var pushResponse = await pushClient.PostAsync(pushUrl, pushContent);
                    var pushResult = await pushResponse.Content.ReadAsStringAsync();

                    // 先记录原始响应
                    Console.WriteLine($"\n时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},ERP响应原始内容：{pushResult}");
                    _logger.Info($"ERP响应原始内容：{pushResult}", GetType().FullName);

                    // 检查响应内容是否为空
                    if (string.IsNullOrWhiteSpace(pushResult))
                    {
                        Console.WriteLine("推送到ERP失败：响应内容为空");
                        _logger.Error("推送到ERP失败：响应内容为空");
                        return false;
                    }

                    try
                    {
                        // 尝试处理响应内容，先清理可能的特殊字符
                        pushResult = pushResult.Trim(); // 移除首尾空白字符

                        // 检查响应是否是有效的JSON格式
                        if (!pushResult.StartsWith("{") || !pushResult.EndsWith("}"))
                        {
                            Console.WriteLine($"推送到ERP失败：响应格式不正确，原始响应：{pushResult}");
                            _logger.Error($"推送到ERP失败：响应格式不正确，原始响应：{pushResult}");
                            return false;
                        }

                        // 使用JsonSerializerOptions来处理可能的大小写不匹配问题
                        var pushObj = JsonSerializer.Deserialize<ErpPushResponse>(pushResult, options);

                        if (pushObj == null)
                        {
                            Console.WriteLine("推送到ERP失败：无法解析响应数据");
                            _logger.Error("推送到ERP失败：无法解析响应数据");
                            return false;
                        }

                        if (!pushObj.success)
                        {
                            Console.WriteLine($"\n时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},推送到ERP失败:\n" +
                                $"错误代码: {pushObj.code}\n" +
                                $"错误信息: {pushObj.msg}\n" +
                                $"完整响应: {pushResult}");
                            _logger.Error($"推送到ERP失败: 代码={pushObj.code}, 消息={pushObj.msg}, 响应={pushResult}");
                            return false;
                        }

                        //if (pushObj.data != null && pushObj.data.Count > 0)
                        if (pushObj.data != null )
                        {
                            /*var vouchInfo = pushObj.data[0];
                            Console.WriteLine($"成功推送到ERP:\n" +
                                $"料箱编号: {lxcode}\n" +
                                $"凭证类型: {vouchInfo.vouchType}\n" +
                                $"凭证ID: {vouchInfo.vouchId}\n" +
                                $"凭证号: {vouchInfo.vouchCode}");
                            _logger.Info($"成功推送到ERP, 料箱编号: {lxcode}, 凭证类型: {vouchInfo.vouchType}, 凭证ID: {vouchInfo.vouchId}, 凭证号: {vouchInfo.vouchCode}");*/
                            Console.WriteLine($"推送成功！data数据为:{pushObj.data}");
                            _logger.Info($"推送成功！data数据为:{pushObj.data}");
                            return true;
                        }
                        else
                        {
                            //Console.WriteLine("推送到ERP成功，但未返回凭证信息");
                            //_logger.Info("推送到ERP成功，但未返回凭证信息");
                            Console.WriteLine($"推送ERP成功，但为返回数据信息");
                            _logger.Info($"推送ERP成功，但为返回数据信息");
                            return true;
                        }
                    }
                    catch (JsonException ex)
                    {
                        // 记录更详细的错误信息
                        Console.WriteLine($"解析ERP响应数据失败: {ex.Message}\n" +
                            $"错误类型: {ex.GetType().Name}\n" +
                            $"原始响应: {pushResult}\n" +
                            $"堆栈跟踪: {ex.StackTrace}");
                        _logger.Error($"解析ERP响应数据失败: {ex.Message}\n原始响应: {pushResult}\n堆栈跟踪: {ex.StackTrace}");

                        // 可以尝试输出响应内容的字节信息，帮助诊断问题
                        if (!string.IsNullOrEmpty(pushResult))
                        {
                            var bytes = Encoding.UTF8.GetBytes(pushResult);
                            var hexString = BitConverter.ToString(bytes);
                            Console.WriteLine($"响应内容的十六进制表示: {hexString}");
                            _logger.Info($"响应内容的十六进制表示: {hexString}");
                        }

                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"推送到ERP时发生错误: {ex.Message}");
                _logger.Error($"推送到ERP时发生错误: {ex.Message}");
                return false;
            }
        }
        //#region 没在此处调用
        ///// <summary>
        ///// 通过ASN获取信息
        ///// </summary>
        ///// <returns></returns>
        //private async Task<bool> GetASNInfoAsync()
        //{
        //    try
        //    {
        //        string token;
        //        // 1. 登录获取token
        //        using (HttpClient loginClient = new HttpClient())
        //        {
        //            var loginUrl = "http://192.168.30.67:7066/Login";
        //            var loginData = new
        //            {
        //                appKey = "opab55625a8ba4a7db9",
        //                appSecret = "09576b0090f04bba9ac83a00cc38f161"
        //            };

        //            var loginContent = new StringContent(
        //                JsonSerializer.Serialize(loginData),
        //                Encoding.UTF8,
        //                "application/json"
        //            );

        //            var loginResponse = await loginClient.PostAsync(loginUrl, loginContent);
        //            loginResponse.EnsureSuccessStatusCode();

        //            var loginResult = await loginResponse.Content.ReadAsStringAsync();
        //            var loginObj = JsonSerializer.Deserialize<ErpLoginResponse>(loginResult);

        //            if (!loginObj.success || string.IsNullOrEmpty(loginObj.data?.token))
        //            {
        //                _logger.Error($"登录ERP失败: {loginResult}");
        //                return false;
        //            }
        //            Console.WriteLine($"登录ERP获取token成功");
        //            token = loginObj.data.token;
        //        }

        //        //2、获取redis中的ASN码，来发送请求
        //        string? value = await _redisClient.GetStringValueAsync("ASNCode");
        //        if (value != null)
        //        {
        //            var getASNUrl = "http://192.168.30.67:7066/PuAsnList/Get";
        //            using (HttpClient getInfoClient = new HttpClient())
        //            {
        //                // 修改 Authorization 头的设置方式
        //                getInfoClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        //                getInfoClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        //                //请求数据
        //                var requestData = new { ccode = value };

        //                // 修改序列化选项，确保不使用 Unicode 转义
        //                var options = new JsonSerializerOptions
        //                {
        //                    WriteIndented = true,
        //                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        //                    PropertyNameCaseInsensitive = true // 允许属性名不区分大小写
        //                };

        //                // 记录推送参数到日志
        //                var pushDataJson = JsonSerializer.Serialize(requestData, options);
        //                Console.WriteLine($"\n时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss},推送到ERP的参数：\n{pushDataJson}");
        //                _logger.Info($"通过ASN获取信息,ASN号：{pushDataJson}", GetType().FullName);

        //                var getContent = new StringContent(
        //                    pushDataJson,
        //                    Encoding.UTF8,
        //                    "application/json"
        //                    );

        //                //创建httprequstmessage
        //                var request = new HttpRequestMessage
        //                {
        //                    Method = HttpMethod.Get,
        //                    RequestUri = new Uri(getASNUrl),
        //                    Content = getContent
        //                };

        //                HttpResponseMessage response = await getInfoClient.SendAsync(request);

        //                // 确保请求成功
        //                response.EnsureSuccessStatusCode();

        //                // 读取响应内容
        //                string responseBody = await response.Content.ReadAsStringAsync();
        //                Console.WriteLine($"响应内容:    {responseBody}");

        //                bool flag = await _redisClient.SetStringValueAsync("ErpPushData", responseBody);
        //                // 反序列化
        //                ErpPushAche erpPushAche = JsonSerializer.Deserialize<ErpPushAche>(responseBody, options);

        //                Console.WriteLine($"ID: {erpPushAche.id}, 名称: {erpPushAche.Data.iQuantity}");

        //                //将响应体的数据赋值给类字段


        //                //jsonData = responseBody;
        //                return true;
        //            }

        //        }
        //        else
        //        {
        //            Console.WriteLine("未读取到ASN码！");
        //            return false;

        //        }

        //    }
        //    catch (Exception e)
        //    {
        //        Console.WriteLine("通过ASN码获取数据失败！");
        //        return false;

        //    }
        //}

        //#endregion
    }
}
