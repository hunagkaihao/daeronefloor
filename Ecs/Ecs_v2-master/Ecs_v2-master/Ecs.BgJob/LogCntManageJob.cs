using Shared.Config;
using Shared.Logger.ILogger;
using Microsoft.Extensions.Hosting;

namespace Ecs.BgJob
{
    /// <summary>
    /// 后台定时清理日志数量任务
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
            mTimer.Change(0, Timeout.Infinite); //开始任务时清理一次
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

            //Do something
            mLogger.DeleteLogItems(Settings.ConfigData.LogMaxVolume);


            mTimer.Change(mDelayTime, Timeout.Infinite);
        }
    }
}