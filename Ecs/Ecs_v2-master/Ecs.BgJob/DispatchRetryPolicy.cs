namespace Ecs.BgJob
{
    /// <summary>
    /// 滑道任务下发的重试策略：失败退避与失败上限。
    /// 连续失败达到 <see cref="MaxConsecutiveFailures"/> 次后放弃重试，
    /// 由 <see cref="SlideTaskDispatchJob"/> 将任务置为「已失败」并让出 FIFO 队列。
    /// </summary>
    public static class DispatchRetryPolicy
    {
        /// <summary>连续失败达到该次数后任务置为「已失败」，避免永久阻塞队列。</summary>
        public const int MaxConsecutiveFailures = 5;

        private static readonly int[] BackoffMs = { 2000, 5000, 10000, 20000, 30000 };

        /// <summary>
        /// 第 <paramref name="consecutiveFailures"/> 次失败后，下次重试前的等待毫秒数（封顶 30s）。
        /// </summary>
        public static int DelayBeforeRetryMs(int consecutiveFailures)
        {
            int index = consecutiveFailures - 1;
            if (index <= 0)
            {
                return BackoffMs[0];
            }
            if (index >= BackoffMs.Length)
            {
                return BackoffMs[^1];
            }
            return BackoffMs[index];
        }

        /// <summary>连续失败达到上限后应放弃重试。</summary>
        public static bool ShouldAbort(int consecutiveFailures)
        {
            return consecutiveFailures >= MaxConsecutiveFailures;
        }
    }
}
