using Shared.Config;
using Shared.Logger.ILogger.Enumeration;
using Shared.Logger.ILogger.Models;
using System.Runtime.CompilerServices;

namespace Shared.Logger.LogByLog4Net
{
    public class Log4NetLogger : Shared.Logger.ILogger.ILog
    {
        private static readonly log4net.ILog? log = null;
        private static readonly string? activeLogDirectory;

        /// <summary>
        /// 当前日期对应的主日志文件路径；文件日志关闭或初始化失败时为空。
        /// 路径在每次读取时按当天日期计算，确保程序跨天连续运行时不会永久排除启动日的旧日志。
        /// </summary>
        public static string? ActiveLogFilePath => string.IsNullOrWhiteSpace(activeLogDirectory)
            ? null
            : Path.Combine(activeLogDirectory, $"ecs-{DateTime.Now:yyyy-MM-dd}.log");

        static Log4NetLogger()
        {
            try
            {
                var fileSettings = LogFileSettings.From(Settings.ConfigData, AppDomain.CurrentDomain.BaseDirectory);
                var configuredLogFilePath = Log4NetFileConfigurator.Configure(fileSettings);
                activeLogDirectory = configuredLogFilePath == null ? null : Path.GetDirectoryName(configuredLogFilePath);
                log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod()?.DeclaringType);
            }
            catch (Exception ex)
            {
                // 日志属于辅助能力。目录无权限或配置异常时仅写入系统诊断通道，
                // 不把异常继续抛给 PLC、扫码、调度等原有业务启动流程。
                System.Diagnostics.Trace.WriteLine($"文件日志初始化失败：{ex}");
            }
        }

        public static void Info(string message) { log?.Info(message); }
        public static void Warn(string message) { log?.Warn(message); }
        public static void Error(string message) { log?.Error(message); }
        public static void Fatal(string message) { log?.Fatal(message); }
        public static void Debug(string message) { log?.Debug(message); }

        public void WriteLog(string logContent, LogGrade grade = LogGrade.INFO, string? callerOwner = null, [CallerMemberName] string callerName = "")
        {
            // 统一通过级别映射写入，修正原条件判断导致 ERROR、FATAL、DEBUG 等级错乱的问题。
            log?.Logger.Log(typeof(Log4NetLogger), LogLevelMapper.ToLog4NetLevel(grade), logContent, null);
        }

        public void Info(string message, string? callerOwner = null, [CallerMemberName] string callerName = "")
        {
            log?.Info(message);
        }

        public void Error(string message, string? callerOwner = null, [CallerMemberName] string callerName = "")
        {
            log?.Error(message);
        }

        public void Warning(string message, string? callerOwner = null, [CallerMemberName] string callerName = "")
        {
            log?.Warn(message);
        }

        public void Debug(string message, string? callerOwner = null, [CallerMemberName] string callerName = "")
        {
            log?.Debug(message);
        }

        public void Fatal(string message, string? callerOwner = null, [CallerMemberName] string callerName = "")
        {
            log?.Fatal(message);
        }

        public List<LogItem>? GetLogItems(string partOfLogContent, LogGrade? grade)
        {
            return null;
        }

        public int GetLogItemCount()
        {
            return 0;
        }

        public void DeleteLogItems(int remainNum)
        {
            return;
        }
    }
}
