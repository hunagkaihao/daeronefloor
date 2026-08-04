namespace Ecs.Main.Dto
{
    /// <summary>
    /// 创建滑道/巷道任务请求体。
    /// 该接口只负责校验并写库（LocationTask 置为「待下发」），不直接调用 RCS，
    /// 由后台任务 SlideTaskDispatchJob 按创建时间 FIFO 择机下发。
    /// </summary>
    public class CreateSlideTaskRequestDto
    {
        /// <summary>起点库位编码（滑道点位）。</summary>
        public string LocationCode { get; set; } = string.Empty;

        /// <summary>目标库位编码；为空时默认使用配置 SSXXCode（双层线下层入口）。</summary>
        public string? Destination { get; set; }
    }
}
