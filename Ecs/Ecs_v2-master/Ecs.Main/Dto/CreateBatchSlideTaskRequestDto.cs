namespace Ecs.Main.Dto
{
    /// <summary>
    /// 一键下发请求体。lane 取值：3（滑道3：1F0131~1F0137）或 4（滑道4：1F0138~1F0144）。
    /// 按 外→内 顺序为整条巷道中「有货且无在途任务」的点位批量创建待下发任务。
    /// </summary>
    public class CreateBatchSlideTaskRequestDto
    {
        public string Lane { get; set; } = string.Empty;
    }
}
