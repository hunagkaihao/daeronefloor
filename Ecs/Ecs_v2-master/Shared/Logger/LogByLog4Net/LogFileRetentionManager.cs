using System.Text.RegularExpressions;

namespace Shared.Logger.LogByLog4Net
{
    /// <summary>
    /// 负责清理超过保留期限的 ECS 文件日志。
    /// </summary>
    public static class LogFileRetentionManager
    {
        // 仅匹配本模块生成的主日志和容量分卷日志，防止误删同目录中的其他系统文件。
        // 兼容 ecs-2026-08-17.log、ecs-2026-08-17.1.log 和 ecs-2026-08-17.log.1 三种常见命名形式。
        private static readonly Regex EcsLogFileNamePattern = new(
            @"^ecs-\d{4}-\d{2}-\d{2}(?:(?:\.\d+)?\.log|\.log\.\d+)$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

        /// <summary>
        /// 删除最后写入时间早于保留截止时间的历史 ECS 日志。
        /// </summary>
        /// <param name="logDirectory">日志目录，只扫描当前目录，不递归扫描子目录。</param>
        /// <param name="retentionDays">保留天数，必须大于 0。</param>
        /// <param name="now">计算截止时间所使用的当前时间。</param>
        /// <param name="activeLogFilePath">当前主日志路径，该文件无论时间如何都不会被删除。</param>
        /// <param name="onDeleteError">单个文件删除失败时的回调；失败不会中断后续文件清理。</param>
        /// <returns>本次成功删除的文件数量。</returns>
        public static int DeleteExpiredFiles(
            string logDirectory,
            int retentionDays,
            DateTime now,
            string? activeLogFilePath = null,
            Action<string, Exception>? onDeleteError = null)
        {
            if (string.IsNullOrWhiteSpace(logDirectory) || retentionDays <= 0)
            {
                return 0;
            }

            var normalizedDirectory = Path.GetFullPath(logDirectory);
            if (!Directory.Exists(normalizedDirectory))
            {
                return 0;
            }

            var normalizedActiveFile = string.IsNullOrWhiteSpace(activeLogFilePath)
                ? null
                : Path.GetFullPath(activeLogFilePath);
            var expireBefore = now.AddDays(-retentionDays);
            var deletedCount = 0;

            // TopDirectoryOnly 与严格文件名匹配共同限定清理边界，避免日志清理扩散到子目录或其他文件。
            foreach (var filePath in Directory.EnumerateFiles(normalizedDirectory, "ecs-*", SearchOption.TopDirectoryOnly))
            {
                var normalizedFile = Path.GetFullPath(filePath);
                if (!EcsLogFileNamePattern.IsMatch(Path.GetFileName(normalizedFile)) ||
                    string.Equals(normalizedFile, normalizedActiveFile, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                try
                {
                    // 等于截止时间的文件仍予以保留，只有明确早于截止时间才删除。
                    if (File.GetLastWriteTime(normalizedFile) < expireBefore)
                    {
                        File.Delete(normalizedFile);
                        deletedCount++;
                    }
                }
                catch (Exception ex)
                {
                    // 某个文件可能正被占用或权限不足，记录后继续处理其他文件，不能影响后台任务生命周期。
                    onDeleteError?.Invoke(normalizedFile, ex);
                }
            }

            return deletedCount;
        }
    }
}
