namespace Ecs.Domain.Mjjs
{
    public class MjjOpResult
    {
        public bool success { get; set; }
        public string errMsg { get; set; } = string.Empty;
    }

    /// <summary>
    /// 约定：
    /// 面对密集架操作屏
    /// 左手边为左侧，右手边为右侧
    /// 最左侧的列为第1列
    /// 靠近操作屏节号为1
    /// </summary>
    public interface IMjjService
    {
        /// <summary>
        /// 打开密集架
        /// </summary>
        /// <param name="colNo">打开的列</param>
        /// <param name="zyNo">打开列的左或右，1：左侧，2：右侧</param>
        /// <param name="inoutState">存放状态，1：入库，2：出库</param>
        /// <returns></returns>
        public Task<MjjOpResult> OpenMjjAsync(byte colNo, byte zyNo, byte inoutState);

        /// <summary>
        /// 闭合密集架
        /// </summary>
        /// <returns></returns>
        public Task<MjjOpResult> ResetMjjAsync();

        /// <summary>
        /// 指定列左移
        /// </summary>
        /// <param name="colNo"></param>
        /// <returns></returns>
        public Task<MjjOpResult> MoveLeftAsync(byte colNo);

        /// <summary>
        /// 指定列右移
        /// </summary>
        /// <param name="colNo"></param>
        /// <returns></returns>
        public Task<MjjOpResult> MoveRightAsync(byte colNo);

        /// <summary>
        /// 获取密集架某项状态数据
        /// </summary>
        /// <param name="itemName">状态项名称</param>
        /// <returns>若获取失败，返回"error"</returns>
        public Task<string> GetMjjStatusAync(string itemName);
        
        /// <summary>
        /// 获取密集架所有的状态数据
        /// </summary>
        /// <returns></returns>
        public Task<Dictionary<string, string>> GetAllMjjStatusAsync();

        //左----右   1列  2列  3列  4列（固定列）  合架：2333   2：左开  1：右开  0：两边开  3：两边合
        //zyNo：1：左侧  2：右侧
        /// <summary>
        /// 判断密集架是否在目标位置
        /// </summary>
        /// <param name="colNo"></param>
        /// <param name="zyNo"></param>
        /// <param name="columnStatus"></param>
        /// <returns>MjjOpResult.success为true代表在目标位，false代表不在目标位，MjjOpResult.errMsg表示不在目标位的描述</returns>
        public MjjOpResult IsMjjAtTargetPosition(byte colNo, byte zyNo, string columnStatus);

        /// <summary>
        /// 判断密集架是否闭合
        /// </summary>
        /// <param name="columnStatus"></param>
        /// <returns>MjjOpResult.success为true代表闭合，false代表未闭合，MjjOpResult.errMsg表示未闭合的描述</returns>
        public MjjOpResult IsMjjAtClosedPosition(string columnStatus);

        /// <summary>
        /// 根据库位排号，推算密集架列号
        /// 约定：固定列所在的库位排为排1
        /// </summary>
        /// <param name="cellRow"></param>
        /// <returns>正常情况下反回大于等于1的整数，异常时返回-1</returns>
        public int GetMjjColFromCellRow(int cellRow);

        /// <summary>
        /// 根据库位排号，推算密集架左右号
        /// 约定：固定列所在的库位排为排1
        /// </summary>
        /// <param name="cellRow"></param>
        /// <returns>正常返回：1左侧  2右侧 异常返回-1</returns>
        public int GetMjjZYNoFromCellRow(int cellRow);
    }
}