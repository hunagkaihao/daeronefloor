namespace Ecs.Main.Dto
{
    /// <summary>
    /// 按库位编号复位请求体
    /// </summary>
    public class ResetStockLocationDto
    {
        public string LocationCode { get; set; } = string.Empty;
    }
}
