using Ecs.Domain.Plcs.Models;
using Ecs.Domain.Plcs.Tags;

namespace Ecs.Domain.Plcs
{
    public delegate void PlcTagValueChanged(string plcName, string tagName, PlcTagValue? tagNewValue);

    /// <summary>
    /// PLC相关业务的处理服务，包括PLC变量的读写、订阅、监控
    /// </summary>
    public interface IPlcService
    {
        /// <summary>
        /// 同步向PLC写变量
        /// </summary>
        /// <param name="plcName">被写的PLC名称</param>
        /// <param name="tagName">被写的变量名称</param>
        /// <param name="tagValue">被写的变量值</param>
        /// <returns>true：写入成功，false：写入失败</returns>
        public bool WritePlcTag(string plcName, string tagName, string tagValue);

        /// <summary>
        /// 异步向PLC写变量
        /// </summary>
        /// <param name="plcName">被写的PLC名称</param>
        /// <param name="tagName">被写的变量名称</param>
        /// <param name="tagValue">被写的变量值</param>
        /// <returns>true：写入成功，false：写入失败</returns>
        public Task<bool> WritePlcTagAsync(string plcName, string tagName, string tagValue);

        /// <summary>
        /// 同步读变量
        /// </summary>
        /// <param name="plcName">被读的PLC名称</param>
        /// <param name="tagName">被读的变量名称</param>
        /// <returns></returns>
        public PlcTagValue? ReadPlcTag(string plcName, string tagName);

        /// <summary>
        /// 异步读变量
        /// </summary>
        /// <param name="plcName">被读的PLC名称</param>
        /// <param name="tagName">被读的变量名称</param>
        /// <returns></returns>
        public Task<PlcTagValue?> ReadPlcTagAsync(string plcName, string tagName);
                
        /// <summary>
        /// 判断Plc变量是否存在
        /// </summary>
        /// <param name="plcName">变量所在的PLC名</param>
        /// <param name="tagName">命令名</param>
        /// <returns>true：存在，false：不存在，null：发生错误</returns>
        public bool? IsPlcTagExist(string plcName, string tagName);

        /// <summary>
        /// 判断Plc变量值是否发生变化
        /// </summary>
        /// <param name="plcName">变量所在的PLC名</param>
        /// <param name="tagName">被判断的变量名</param>
        /// <returns>true：发生变化，false：未发生变化</returns>
        public bool IsPlcTagValueChange(string plcName, string tagName);

        /// <summary>
        /// 注册代理：plcName下的变量tagName的值发生变化，调用PlcTagValueChanged代理
        /// </summary>
        /// <param name="plcName"></param>
        /// <param name="tagName"></param>
        /// <param name="handle"></param>
        /// <returns></returns>
        public bool Subscribe(string plcName, string tagName, PlcTagValueChanged handle);

        /// <summary>
        /// 异步注册代理：plcName下的变量tagName的值发生变化，调用PlcTagValueChanged代理
        /// </summary>
        /// <param name="plcName"></param>
        /// <param name="tagName"></param>
        /// <param name="handle"></param>
        /// <returns></returns>
        public Task<bool> SubscribeAsync(string plcName, string tagName, PlcTagValueChanged handle);

        #region Monitor
        /// <summary>
        /// 获取监控变量配置信息
        /// </summary>
        /// <returns></returns>
        public List<MonitorItem>? GetAllMonitorSets();

        /// <summary>
        /// 异步获取监控变量配置信息
        /// </summary>
        /// <returns></returns>
        public Task<List<MonitorItem>?> GetAllMonitorSetsAsync();

        /// <summary>
        /// 增加监控变量设置
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool? AddMonitorSet(MonitorItem item);

        /// <summary>
        /// 异步增加监控变量设置
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public Task<bool?> AddMonitorSetAsync(MonitorItem item);

        /// <summary>
        /// 获取指定的监控变量值
        /// </summary>
        /// <param name="monitorName"></param>
        /// <returns></returns>
        public string? GetMonitorValue(string monitorName);

        /// <summary>
        /// 异步获取指定的监控变量值
        /// </summary>
        /// <param name="monitorName"></param>
        /// <returns></returns>
        public Task<string?> GetMonitorValueAsync(string monitorName);

        /// <summary>
        /// 获取所有的监控变量值
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, string> GetAllMonitorValue();

        /// <summary>
        /// 异步获取所有的监控变量值
        /// </summary>
        /// <returns></returns>
        public Task<Dictionary<string, string>> GetAllMonitorValueAsync();

        #endregion
    }
}
