using Microsoft.Extensions.Configuration;

namespace Shared.Config
{
    //**********************

    public class Money
    {

        public string MoneyType { get; set; } = "";
        public int MinTrayCode { get; set; } = 0;
        public int MaxTrayCode { get; set; } = 0;
    }




    public class WebApiAddr
    {
        public string BaseUrl { get; set; } = "";
        public string CallBackPath { get; set; } = "";
    }


    //***********************
    public class PlcHeartBeatSet
    {
        public string PlcName { get; set; } = string.Empty;
        public string HeartTagName { get; set; } = string.Empty; //需要为整型数据
        public int CycleTime { get; set; }
    }

    public class BackGroundJob
    {
        public string BGJobName { get; set; } = string.Empty;
    }


    public class ConfigData
    {
        public string LogDbConnString { get; set; } = "";
        public string LoggerClass { get; set; } = string.Empty;
        public int LogMaxVolume { get; set; }
        public int LogClearInterval { get; set; }

        public string RedisConnString { get; set; } = "";
        public int RedisDBNumForEcs { get; set; } = 0;
        public int RedisDBNumForPlcCache { get; set; } = 0;
        public string EcsDbConnString { get; set; } = string.Empty;

        public bool RemovePlcTagTempValueOnStart { get; set; }
        public string PlcTagMonitorChannel { get; set; } = string.Empty;
        public List<PlcHeartBeatSet> HeartBeatsFromPlc { get; set; } = new List<PlcHeartBeatSet>();
        public List<PlcHeartBeatSet> HeartBeatsToPlc { get; set; } = new List<PlcHeartBeatSet>();




        public List<BackGroundJob> BackgroundJobs { get; set; } = new List<BackGroundJob>();

        //-----分拣系统
        public List<WebApiAddr> WebApi_MoneyAddRequest { get; set; } = new List<WebApiAddr>();





        // 达尔双层输送线 

        //下前左 扫码枪服务器名称
        public string xqzScannerSvrName { get; set; } = string.Empty;
        public string xqyScannerSvrName { get; set; } = string.Empty;

        //下后左
        public string xhzScannerSvrName { get; set; } = string.Empty;
        public string xhyScannerSvrName { get; set; } = string.Empty;

        //上左
        public string szScannerSvrName { get; set; } = string.Empty;
        public string syScannerSvrName { get; set; } = string.Empty;

        //称重
        public string WeightSvrIP { get; set; } = string.Empty;
        public int WeightSvrPort { get; set; } = 0;

        //滑道点位编码
        public string HdOneCode { get; set; } = string.Empty;
        public string HdTwoCode { get; set; } = string.Empty;

        public string HdThreeCode { get; set; } = string.Empty;
        public string HdFourCode { get; set; } = string.Empty;

        //双层输送线下层入口编码 
        public string SSXXCode { get; set; } = string.Empty;

        //双层输送线上层出口编码 
        public string SSXSCode { get; set; } = string.Empty;


        //缓存输送线 扫码枪服务器名称
        public string hczScannerSvrName { get; set; } = string.Empty;
        public string hcyScannerSvrName { get; set; } = string.Empty;

        // RCS调度任务配置
        public string CMSServer { get; set; } = string.Empty;
        public string AGVEnable { get; set; } = "false";
        public string RCSTaskType { get; set; } = "F014";
        public string RCSSingleDirectionTaskType { get; set; } = "F015";
        /// <summary>供应商取空箱后 SSXS→滑道 单向搬运的 RCS 任务模板（如 F017）。</summary>
        public string RCSOutStockSingleDirectionTaskType { get; set; } = "F017";
        public string RCSContainerType { get; set; } = "3";

        /// <summary>
        /// 滑道任务（SlideTaskDispatchJob）下发 RCS 前是否等待下层称重位清空；
        /// 测试环境如称重设备不可达可置 false 跳过。默认 true。
        /// </summary>
        public bool DispatchCheckWeighEmpty { get; set; } = true;

        /// <summary>ERP 登录获取 Token 的完整 URL（如 http://host:port/Login）。</summary>
        public string ErpLoginUrl { get; set; } = "";
        /// <summary>ERP 采购 ASN 列表接口完整 URL（如 http://host:port/PuAsnList/Get）。</summary>
        public string ErpPuAsnListUrl { get; set; } = "";

        /// <summary>ERP 到货单推送接口完整 URL（如 http://host:port/PuArrVouch/Add）。</summary>
        public string ErpPuArrVouchUrl { get; set; } = "";

        /// <summary>是否真实调用 ERP 到货单等推送接口；为 false 时跳过 HTTP 请求并视为推送成功（用于测试）。默认 true。</summary>
        public bool ErpPushEnable { get; set; } = true;

    }



    public static class Settings
    {
        public static ConfigData ConfigData = new ConfigData();

        static Settings()
        {
            string settingFile = $@"{AppDomain.CurrentDomain.BaseDirectory}ConfigFiles/globalsettings.json";
            IConfiguration config = new ConfigurationBuilder().AddJsonFile(settingFile).Build();
            config.Bind(ConfigData);
        }
    }
}
