using Volo.Abp;
using Volo.Abp.ExceptionHandling;

namespace WarehouseManagement.StockTasks
{
    /// <summary>
    /// 料箱当前库位与输送线扫码起点冲突。调用方需终止本次扫码的建单重试。
    /// </summary>
    public sealed class ConveyorStockInLocationException : UserFriendlyException, IHasHttpStatusCode
    {
        /// <summary>区分料箱库位冲突和可重试的并发冲突。</summary>
        public int HttpStatusCode => (int)System.Net.HttpStatusCode.UnprocessableEntity;

        /// <summary>记录发生冲突的料箱和扫码起点。</summary>
        public ConveyorStockInLocationException(string message) : base(message)
        {
        }
    }
}
