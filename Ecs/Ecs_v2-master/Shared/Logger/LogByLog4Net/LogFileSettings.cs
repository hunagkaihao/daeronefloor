using Shared.Config;

namespace Shared.Logger.LogByLog4Net
{
    /// <summary>
    /// 文件日志的运行时配置。
    /// 该类型集中处理默认值和非法配置，避免这些保护逻辑散落在日志初始化及清理任务中。
    /// </summary>
    public sealed class LogFileSettings
    {
        private const int DefaultRetentionDays = 30;
        private const int DefaultMaxFileSizeMB = 100;
        private const string DefaultMinimumLevel = "INFO";
        private const string DefaultRollingPeriod = "Day";

        private static readonly HashSet<string> SupportedLogLevels = new(StringComparer.OrdinalIgnoreCase)
        {
            "DEBUG", "INFO", "WARN", "ERROR", "FATAL"
        };

        private LogFileSettings()
        {
        }

        /// <summary>
        /// 是否启用文件日志。
        /// </summary>
        public bool Enabled { get; private init; }

        /// <summary>
        /// 已转换为绝对路径的日志目录。
        /// </summary>
        public string DirectoryPath { get; private init; } = string.Empty;

        /// <summary>
        /// 经过校验的最低日志级别。
        /// </summary>
        public string MinimumLevel { get; private init; } = DefaultMinimumLevel;

        /// <summary>
        /// 经过校验的滚动周期；当前固定支持按天滚动。
        /// </summary>
        public string RollingPeriod { get; private init; } = DefaultRollingPeriod;

        /// <summary>
        /// 历史日志保留天数。
        /// </summary>
        public int RetentionDays { get; private init; } = DefaultRetentionDays;

        /// <summary>
        /// 单个日志文件的最大容量，单位为 MB。
        /// </summary>
        public int MaxFileSizeMB { get; private init; } = DefaultMaxFileSizeMB;

        /// <summary>
        /// 从全局配置创建安全、可直接使用的文件日志配置。
        /// </summary>
        /// <param name="config">globalsettings.json 绑定后的全局配置对象。</param>
        /// <param name="baseDirectory">程序运行目录，用于解析相对日志路径。</param>
        public static LogFileSettings From(ConfigData config, string baseDirectory)
        {
            ArgumentNullException.ThrowIfNull(config);

            // 配置路径为空时仍提供可用的兜底目录，避免 Path.GetFullPath 因空值导致程序启动失败。
            var configuredDirectory = string.IsNullOrWhiteSpace(config.LogDirectory)
                ? Path.Combine(baseDirectory, "logs")
                : config.LogDirectory.Trim();

            var absoluteDirectory = Path.IsPathRooted(configuredDirectory)
                ? Path.GetFullPath(configuredDirectory)
                : Path.GetFullPath(Path.Combine(baseDirectory, configuredDirectory));

            var configuredLevel = config.LogMinimumLevel?.Trim().ToUpperInvariant();

            return new LogFileSettings
            {
                Enabled = config.LogFileEnabled,
                DirectoryPath = absoluteDirectory,
                MinimumLevel = configuredLevel != null && SupportedLogLevels.Contains(configuredLevel)
                    ? configuredLevel
                    : DefaultMinimumLevel,

                // 当前需求明确为一天一份日志。保留该配置项便于运维识别策略，但暂不放开其他周期，
                // 防止误填 Hour 等值后生成数量不可控的日志文件。
                RollingPeriod = DefaultRollingPeriod,
                RetentionDays = config.LogRetentionDays > 0 ? config.LogRetentionDays : DefaultRetentionDays,
                MaxFileSizeMB = config.LogMaxFileSizeMB > 0 ? config.LogMaxFileSizeMB : DefaultMaxFileSizeMB
            };
        }
    }
}
