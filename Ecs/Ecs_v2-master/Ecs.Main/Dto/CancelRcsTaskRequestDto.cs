namespace Ecs.Main.Dto
{
    /// <summary>
    /// 本系统取消 RCS 任务接口入参（仅需任务单号，对应 AGV 任务主键 Id 字符串）
    /// </summary>
    public class CancelRcsTaskRequestDto
    {
        public string TaskCode { get; set; } = string.Empty;
    }
}
