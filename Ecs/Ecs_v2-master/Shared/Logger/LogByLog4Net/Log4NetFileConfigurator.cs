using log4net;
using log4net.Appender;
using log4net.Layout;
using log4net.Repository.Hierarchy;
using System.Text;

namespace Shared.Logger.LogByLog4Net
{
    /// <summary>
    /// 根据 globalsettings.json 中的配置创建 log4net 文件输出器。
    /// 采用代码配置是为了保证日志开关、目录、级别、滚动及容量限制只有一个配置来源。
    /// </summary>
    internal static class Log4NetFileConfigurator
    {
        private const string LogFilePrefix = "ecs-";

        /// <summary>
        /// 配置当前 Shared 程序集使用的 log4net 仓储。
        /// </summary>
        /// <returns>当天主日志文件的完整路径；文件日志关闭时返回 null。</returns>
        public static string? Configure(LogFileSettings settings)
        {
            ArgumentNullException.ThrowIfNull(settings);

            var repository = (Hierarchy)LogManager.GetRepository(typeof(Log4NetLogger).Assembly);
            repository.ResetConfiguration();
            repository.Root.Level = LogLevelMapper.ToLog4NetLevel(settings.MinimumLevel);

            if (!settings.Enabled)
            {
                // 文件日志关闭时不添加任何输出器，但仍把仓储标记为已配置，
                // 这样原有业务代码可以继续安全调用 ILog，而不会产生文件或额外异常。
                repository.Configured = true;
                return null;
            }

            Directory.CreateDirectory(settings.DirectoryPath);

            var layout = new PatternLayout
            {
                // 毫秒、线程、级别和调用日志类可以串起错误发生前后的完整流程，便于现场排错。
                ConversionPattern = "%date{yyyy-MM-dd HH:mm:ss.fff} [%thread] %-5level %logger - %message%newline"
            };
            layout.ActivateOptions();

            var appender = new RollingFileAppender
            {
                Name = "EcsUnifiedRollingFileAppender",
                File = Path.Combine(settings.DirectoryPath, LogFilePrefix),
                AppendToFile = true,
                Encoding = new UTF8Encoding(false),
                Layout = layout,
                Threshold = LogLevelMapper.ToLog4NetLevel(settings.MinimumLevel),

                // Composite 同时支持按日期和按容量滚动：正常情况下一天一个文件，
                // 当天文件超过配置容量后才生成同日期分卷，防止单文件无限增大。
                RollingStyle = RollingFileAppender.RollingMode.Composite,
                DatePattern = "yyyy-MM-dd'.log'",
                StaticLogFileName = false,
                MaximumFileSize = $"{settings.MaxFileSizeMB}MB",
                MaxSizeRollBackups = -1,
                CountDirection = 1,
                PreserveLogFileNameExtension = true,

                // 多个线程写同一文件时采用最小锁模型，每次写入后及时释放文件句柄，
                // 降低日志写入对并行业务线程以及运维查看日志的影响。
                LockingModel = new FileAppender.MinimalLock()
            };
            appender.ActivateOptions();

            repository.Root.AddAppender(appender);
            repository.Configured = true;

            return Path.Combine(settings.DirectoryPath, $"{LogFilePrefix}{DateTime.Now:yyyy-MM-dd}.log");
        }
    }
}
