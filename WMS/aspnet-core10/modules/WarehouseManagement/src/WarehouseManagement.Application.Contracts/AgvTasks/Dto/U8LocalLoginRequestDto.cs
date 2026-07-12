namespace WarehouseManagement.AgvTasks.Dto
{
    /// <summary>
    /// 本地 U8 网关 POST API/Login 请求体
    /// </summary>
    public class U8LocalLoginRequestDto
    {
        public string AppKey { get; set; }
        public string AppSecret { get; set; }
    }
}
