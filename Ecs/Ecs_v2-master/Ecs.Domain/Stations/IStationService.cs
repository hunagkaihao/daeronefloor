namespace Ecs.Domain.Stations
{
    public interface IStationService
    {
        /// <summary>
        /// 通知工站，通知名NotifierName可以自定义，但需确保被通知方使用相同的名称
        /// </summary>
        /// <param name="NotifierName"></param>
        public void NotifyStation(string NotifierName);

        /// <summary>
        /// 判断是否收到通知，通知名必须与通知方一致
        /// </summary>
        /// <param name="NotifierName"></param>
        /// <returns></returns>
        public bool? IsNotifierValChanged(string NotifierName);

        /// <summary>
        /// 更新工站实时信息（信息可以包含步骤、错误、状态等）
        /// </summary>
        /// <param name="stationCode"></param>
        /// <param name="infoMark"></param>
        /// <param name="info"></param>
        public void UpdateStationInfo(string stationCode, string infoMark, string info);
        
        /// <summary>
        /// 异步更新工站实时信息（信息可以包含步骤、错误、状态等）
        /// </summary>
        /// <param name="stationCode"></param>
        /// <param name="infoMark"></param>
        /// <param name="info"></param>
        /// <returns></returns>
        public Task UpdateStationInfoAsync(string stationCode, string infoMark, string info);

        /// <summary>
        /// 获取工站实时信息
        /// </summary>
        /// <param name="stationCode"></param>
        /// <param name="infoMark"></param>
        /// <returns></returns>
        public string? GetStationInfo(string stationCode, string infoMark);
        
        /// <summary>
        /// 异步获取工站实时信息
        /// </summary>
        /// <param name="stationCode"></param>
        /// <param name="infoMark"></param>
        /// <returns></returns>
        public Task<string?> GetStationInfoAsync(string stationCode, string infoMark);
        
        /// <summary>
        /// 获取指定工站的所有实时信息
        /// </summary>
        /// <param name="stationCode"></param>
        /// <returns></returns>
        public Dictionary<string, string>? GetAllStationInfo(string stationCode);

        /// <summary>
        /// 异步获取指定工站的所有实时信息
        /// </summary>
        /// <param name="stationCode"></param>
        /// <returns></returns>
        public Task<Dictionary<string, string>?> GetAllStationInfoAsync(string stationCode);
    }
}
