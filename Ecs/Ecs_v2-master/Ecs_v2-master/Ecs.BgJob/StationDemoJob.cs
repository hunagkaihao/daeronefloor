using Ecs.Domain.Plcs;
using Ecs.Domain.Stations;
using Shared.Logger.ILogger;
using Microsoft.Extensions.Hosting;

namespace Ecs.BgJob
{
    /// <summary>
    /// 针对工位处理的后台任务Demo
    /// </summary>
    public class StationDemoJob : IHostedService, IDisposable
    {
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
            Step1 = 1, //注意：从1开始
            Step2,
            Step3
        }
        private readonly Dictionary<EnumStep, string> StepName = new() 
        { 
            { EnumStep.ResetStep, "步骤复位" },
            { EnumStep.NoStep, "无步骤" },
            { EnumStep.Step1, "步骤1" },
            { EnumStep.Step2, "步骤2" },
            { EnumStep.Step3, "步骤3" }
        };
        private EnumStep mStep;
        private EnumStep Step
        {
            get => mStep;
            set {
                mStep = value;
                _stationService.UpdateStationInfo(StationCode, "Step", value.ToString());
                _stationService.UpdateStationInfo(StationCode, "StepName", StepName[value]);
            }
        }
        private void InitStep()
        {
            string? step = _stationService.GetStationInfo(StationCode, "Step");
            if(!Enum.TryParse<EnumStep>(step, out EnumStep enumStep)) //还没有步骤信息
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
            if(info == null)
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
            if(odCode == null)
            {
                mOrderCode = "";
                _stationService.UpdateStationInfo(StationCode, "OrderCode", "");
                return;
            }
            mOrderCode = odCode;
        }
        #endregion

        public CancellationTokenSource JobCancelSource {get; set;}
        public CancellationToken JobCancelToken {get; set; }
        public CancellationTokenSource StepCancelSource { get; set; }
        public CancellationToken StepCancelToken { get; set; }

        private const int mDelayTime = 200;
        private readonly ILog _logger;
        private readonly IStationService _stationService;        
        private readonly IPlcService _plcService;        

        public StationDemoJob(ILog logger, 
            IStationService stationSvc, 
            IPlcService plcSvc)
        {
            _logger = logger;
            _stationService = stationSvc;
            _plcService = plcSvc;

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

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _ = WorkAsync();
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            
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
            if(JumpStep == EnumStep.NoStep) 
                Step = nextStep;
            else
                Step = JumpStep;
        }

        private async Task WorkAsync()
        {
            await Task.Run(async() => {
                while(true)
                {
                    if(JobCancelToken.IsCancellationRequested)
                    {
                        break;
                    }
                    
                    await Task.Delay(mDelayTime).ConfigureAwait(false);

                    if(Step == EnumStep.ResetStep)
                    {
                        Step_ResetStep();
                    }

                    if(Step == EnumStep.Step1)
                    {
                        await Step_Step1().ConfigureAwait(false);
                        Jumpto(EnumStep.Step2);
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
            StepCancelSource = new CancellationTokenSource();
            StepCancelToken = StepCancelSource.Token;
        }

        private async Task Step_Step1()
        {
            await Task.Run(async() => {
                while(true)
                {
                    if(StepCancelToken.IsCancellationRequested)
                    {
                        break;
                    }

                    await Task.Delay(mDelayTime).ConfigureAwait(false);

                    //Do something

                    break;
                }
            });
        }
    }
}