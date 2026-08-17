using log4net.Core;
using Shared.Logger.ILogger.Enumeration;

namespace Shared.Logger.LogByLog4Net
{
    /// <summary>
    /// 统一维护业务日志级别与 log4net 日志级别之间的映射关系。
    /// </summary>
    internal static class LogLevelMapper
    {
        /// <summary>
        /// 将业务日志枚举转换为 log4net 的日志级别。
        /// 使用完整 switch 可避免原先条件判断中 ERROR 被误记为 FATAL 等级的问题。
        /// </summary>
        public static Level ToLog4NetLevel(LogGrade grade)
        {
            return grade switch
            {
                LogGrade.DEBUG => Level.Debug,
                LogGrade.INFO => Level.Info,
                LogGrade.WARN => Level.Warn,
                LogGrade.ERROR => Level.Error,
                LogGrade.FATAL => Level.Fatal,
                _ => Level.Info
            };
        }

        /// <summary>
        /// 将配置文件中的最低日志级别转换为 log4net 级别。
        /// 调用前配置已经过归一化，此处仍保留 INFO 兜底以增强容错性。
        /// </summary>
        public static Level ToLog4NetLevel(string level)
        {
            return level.ToUpperInvariant() switch
            {
                "DEBUG" => Level.Debug,
                "WARN" => Level.Warn,
                "ERROR" => Level.Error,
                "FATAL" => Level.Fatal,
                _ => Level.Info
            };
        }
    }
}
