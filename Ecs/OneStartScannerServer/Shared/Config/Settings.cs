using Microsoft.Extensions.Configuration;

namespace Shared.Config
{
    public class ConfigData
    {
        public string LogDbConnString { get; set; } = string.Empty;
        public string LoggerClass { get; set; } = string.Empty;


        public string RedisConnString { get; set; } = string.Empty;
        public int RedisDBNumForScannerSvr { get; set; } = 0;
        public int RedisDBNumForSimSvr { get; set; } = 0;

        //1线
        public string ScannerOneStartSvrName { get; set; } = string.Empty;

        public string ScannerOneStartIPAddr { get; set; } = string.Empty;
        public int ScannerOneStartPort { get; set; } = 0;

        public string ScannerOneEndSvrName { get; set; } = string.Empty;

        public string ScannerOneEndIPAddr { get; set; } = string.Empty;
        public int ScannerOneEndPort { get; set; } = 0;

        //2线
        public string ScannerTwoStartSvrName { get; set; } = string.Empty;

        public string ScannerTwoStartIPAddr { get; set; } = string.Empty;
        public int ScannerTwoStartPort { get; set; } = 0;

        public string ScannerTwoEndSvrName { get; set; } = string.Empty;

        public string ScannerTwoEndIPAddr { get; set; } = string.Empty;
        public int ScannerTwoEndPort { get; set; } = 0;

        //3线
        public string ScannerThreeStartSvrName { get; set; } = string.Empty;

        public string ScannerThreeStartIPAddr { get; set; } = string.Empty;
        public int ScannerThreeStartPort { get; set; } = 0;

        public string ScannerSvrName { get; set; } = string.Empty;

        public string ScannerIPAddr { get; set; } = string.Empty;
        public int ScannerPort { get; set; } = 0;



        //达尔双层输送线 下前
        public string XQZScannerName { get; set; } = string.Empty;
        public string XQZScannerIPAddr { get; set; } = string.Empty;
        public int XQZScannerPort { get; set; } = 0;


        public string XQYScannerName { get; set; } = string.Empty;

        public string XQYScannerIPAddr { get; set; } = string.Empty;
        public int XQYScannerPort { get; set; } = 0;

        //达尔双层输送线 下后
        public string XHZScannerName { get; set; } = string.Empty;
        public string XHZScannerIPAddr { get; set; } = string.Empty;
        public int XHZScannerPort { get; set; } = 0;


        public string XHYScannerName { get; set; } = string.Empty;

        public string XHYScannerIPAddr { get; set; } = string.Empty;
        public int XHYScannerPort { get; set; } = 0;

        //达尔双层输送线 上
        public string SZScannerName { get; set; } = string.Empty;
        public string SZScannerIPAddr { get; set; } = string.Empty;
        public int SZScannerPort { get; set; } = 0;


        public string SYScannerName { get; set; } = string.Empty;

        public string SYScannerIPAddr { get; set; } = string.Empty;
        public int SYScannerPort { get; set; } = 0;

        //达尔缓存输送线 
        public string HCZScannerName { get; set; } = string.Empty;
        public string HCZScannerIPAddr { get; set; } = string.Empty;
        public int HCZScannerPort { get; set; } = 0;


        public string HCYScannerName { get; set; } = string.Empty;

        public string HCYScannerIPAddr { get; set; } = string.Empty;
        public int HCYScannerPort { get; set; } = 0;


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
