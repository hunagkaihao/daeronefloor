using Microsoft.Extensions.Hosting;
using Shared.Config;
using Shared.Logger.ILogger;
using Shared.Logger.LogByLog4Net;

namespace Ecs.BgJob
{
    /// <summary>
    /// 后台定时清理超过保留期限的文件日志。
    /// 仅处理由 ECS 生成且名称符合规则的日志文件，不改变其他后台任务及业务流程。
    /// </summary>
    public class LogCntManageJob : IHostedService, IDisposable
    {
        private readonly Timer mTimer;
        private readonly int mDelayTime = Settings.ConfigData.LogClearInterval;
        private readonly ILog mLogger;

        public LogCntManageJob(ILog logger)
        {
            mTimer = new Timer(DoWork, null, Timeout.Infinite, Timeout.Infinite);
            mLogger = logger;
        }

        public void Dispose()
        {
            mTimer.Dispose();
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            mTimer.Change(0, Timeout.Infinite); // 服务启动时先执行一次清理，随后按配置间隔运行。
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            mTimer.Change(Timeout.Infinite, Timeout.Infinite);
            return Task.CompletedTask;
        }

        private void DoWork(object? obj)
        {
            mTimer.Change(Timeout.Infinite, Timeout.Infinite);

            try
            {
                if (string.Equals(Settings.ConfigData.LoggerClass, "MySqlLogger", StringComparison.OrdinalIgnoreCase))
                {
                    // MySqlLogger 继续沿用原来的“按数量清理”接口，确保数据库日志的既有行为不受本次修改影响。
                    mLogger.DeleteLogItems(Settings.ConfigData.LogMaxVolume);
                    return;
                }

                var fileSettings = LogFileSettings.From(Settings.ConfigData, AppDomain.CurrentDomain.BaseDirectory);
                if (!fileSettings.Enabled)
                {
                    // 日志保存关闭时不访问日志目录，确保开关语义完整且不会误清理已有文件。
                    return;
                }

                var deletedCount = LogFileRetentionManager.DeleteExpiredFiles(
                    fileSettings.DirectoryPath,
                    fileSettings.RetentionDays,
                    DateTime.Now,
                    Log4NetLogger.ActiveLogFilePath,
                    (filePath, ex) => mLogger.Error($"清理过期日志失败，文件：{filePath}，原因：{ex.Message}"));

                if (deletedCount > 0)
                {
                    mLogger.Info($"过期日志清理完成，共删除 {deletedCount} 个文件，保留天数：{fileSettings.RetentionDays} 天。");
                }
            }
            catch (Exception ex)
            {
                // 清理异常只能影响本次日志维护，不能终止宿主服务或阻断任何业务任务。
                mLogger.Error($"执行过期日志清理任务失败：{ex}");
            }
            finally
            {
                // 即使本次清理失败也重新安排下次执行，避免一次临时文件占用导致任务永久停止。
                mTimer.Change(mDelayTime, Timeout.Infinite);
            }
        }
    }
}
