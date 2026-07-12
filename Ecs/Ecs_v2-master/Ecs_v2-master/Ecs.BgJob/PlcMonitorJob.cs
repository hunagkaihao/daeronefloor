using Ecs.Domain.Plcs;
using Ecs.Domain.Plcs.Enumeration;
using Ecs.Domain.Plcs.Models;
using Ecs.Domain.Plcs.Tags;
using Shared.Config;
using Shared.Logger.ILogger;
using Shared.Redis.IRedisCli;
using Microsoft.Extensions.Hosting;

namespace Ecs.BgJob
{
    /// <summary>
    /// 后台PLC变量监控以及心跳监控
    /// </summary>
    public class PlcMonitorJob : IHostedService, IDisposable
    {
        private readonly IPlcService mPlcService;
        private readonly ILog mLogger;
        private readonly IRedisClient mEcsRedisClient;
        private readonly string MonitorChannelName = Settings.ConfigData.PlcTagMonitorChannel;
        
        private Timer[] mTimersForHeartBeatFromPlc;
        private Timer[] mTimersForHeartBeatToPlc;
        private string[] mLastHeartBeatValFromPlc;
        private string[] mLastHeartBeatValToPlc;

        public PlcMonitorJob(IPlcService plcService, ILog logger, IRedisClient redisClient)
        {
            mPlcService = plcService;
            mLogger = logger;
            mEcsRedisClient = redisClient;
            mEcsRedisClient.Build(Settings.ConfigData.RedisConnString, Settings.ConfigData.RedisDBNumForEcs);

            int heartBeatNumFromPlc = Settings.ConfigData.HeartBeatsFromPlc.Count;
            if (heartBeatNumFromPlc <= 0)
            {
                mTimersForHeartBeatFromPlc = new Timer[0];
                mLastHeartBeatValFromPlc = new string[0];
            }
            else
            {
                mTimersForHeartBeatFromPlc = new Timer[heartBeatNumFromPlc];
                mLastHeartBeatValFromPlc = new string[heartBeatNumFromPlc];
                for (int i = 0; i < heartBeatNumFromPlc; i++)
                {
                    Timer timer = new Timer(HeartBeatFromPlc, i, Timeout.Infinite, Timeout.Infinite);
                    mTimersForHeartBeatFromPlc[i] = timer;
                    mLastHeartBeatValFromPlc[i] = "";
                }
            }

            int heartBeatNumToPlc = Settings.ConfigData.HeartBeatsToPlc.Count;
            if (heartBeatNumToPlc <= 0)
            {
                mTimersForHeartBeatToPlc = new Timer[0];
                mLastHeartBeatValToPlc = new string[0];
            }
            else
            {
                mTimersForHeartBeatToPlc = new Timer[heartBeatNumToPlc];
                mLastHeartBeatValToPlc = new string[heartBeatNumToPlc];
                for (int i = 0; i < heartBeatNumToPlc; i++)
                {
                    Timer timer = new Timer(HeartBeatToPlc, i, Timeout.Infinite, Timeout.Infinite);
                    mTimersForHeartBeatToPlc[i] = timer;
                    mLastHeartBeatValToPlc[i] = "";
                }
            }
        }

        public void Dispose()
        {
            foreach(var timer in mTimersForHeartBeatFromPlc)
            {
                timer.Dispose();
            }
            foreach(var timer in mTimersForHeartBeatToPlc)
            {
                timer.Dispose();
            }
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            StartPlcTagMonitor();
            StartHeartBeatMonitor();
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
        
        private bool StartPlcTagMonitor()
        {
            try
            {                
                string?[] _fields = mEcsRedisClient.GetHashFields(MonitorChannelName);
                mEcsRedisClient.RemoveHashFields(MonitorChannelName, _fields); //删除监控通道的所有字段

                List<MonitorItem>? _items = mPlcService.GetAllMonitorSets();
                if (_items == null || _items.Count == 0)
                    return false;

                foreach (MonitorItem item in _items)
                {
                    string? _plcName = item.PlcName;
                    string? _tagName = item.TagName;
                    string? _monitorName = item.MonitorName;

                    if (string.IsNullOrEmpty(_plcName) ||
                        string.IsNullOrEmpty(_tagName) ||
                        string.IsNullOrEmpty(_monitorName))
                        continue;

                    if (true != mPlcService.IsPlcTagExist(_plcName, _tagName))
                        continue;

                    PlcTagValue? _val = mPlcService.ReadPlcTag(_plcName, _tagName);
                    UpdateMonitorValue($"{_monitorName}", _val?.Value ?? "");
                    mPlcService.Subscribe(_plcName, _tagName, (_plcName_, _tagName_, _tagValue_)=>{
                        try
                        {
                            if (_tagValue_ == null)
                                return;
                            UpdateMonitorValue($"{_monitorName}", _tagValue_.Value);
                        }
                        catch (Exception ex)
                        {
                            mLogger.Error(ex.Message, GetType().FullName);
                        }
                    });
                }
                return true;
            }
            catch(Exception ex)
            {
                mLogger.Error(ex.Message, GetType().FullName);
                return false;
            }
        }

        private void StartHeartBeatMonitor()
        {
            int _count = mTimersForHeartBeatFromPlc.Length;
            if (_count > 0)
            {
                for(int i = 0; i < _count; i++)
                    mTimersForHeartBeatFromPlc[i].Change(Settings.ConfigData.HeartBeatsFromPlc[i].CycleTime, Timeout.Infinite);
            }
            
            _count = mTimersForHeartBeatToPlc.Length;
            if (_count > 0)
            {
                for(int i = 0; i < _count; i++)
                    mTimersForHeartBeatToPlc[i].Change(Settings.ConfigData.HeartBeatsToPlc[i].CycleTime, Timeout.Infinite);
            }
        }

        private void HeartBeatFromPlc(object? state)
        {
            try
            {
                int _idx = (int)state!; //state为计时器的索引
                List<PlcHeartBeatSet> _sets = Settings.ConfigData.HeartBeatsFromPlc;
                if (_idx >= _sets.Count || _idx < 0)
                    return;

                mTimersForHeartBeatFromPlc[_idx].Change(Timeout.Infinite, Timeout.Infinite); //停止计时

                PlcHeartBeatSet _plcHeartBeatSet = _sets[_idx];
                string _plcName = _plcHeartBeatSet.PlcName;
                string _heartTag = _plcHeartBeatSet.HeartTagName;
                int _cycleTime = _plcHeartBeatSet.CycleTime;

                PlcTagValue? _valueThisTime = mPlcService.ReadPlcTag(_plcName, _heartTag);
                if (_valueThisTime == null || _valueThisTime.Quality == EnumQuality.Bad) //读不到心跳信号的值，认为PLC没有心跳
                {
                    UpdateMonitorValue($"{_plcName}.{_heartTag}", false.ToString());
                    mTimersForHeartBeatFromPlc[_idx].Change(_cycleTime, Timeout.Infinite);
                    return;
                }

                if (_valueThisTime.Value != mLastHeartBeatValFromPlc[_idx])
                {
                    mLastHeartBeatValFromPlc[_idx] = _valueThisTime.Value;
                    UpdateMonitorValue($"{_plcName}.{_heartTag}", true.ToString());
                    mTimersForHeartBeatFromPlc[_idx].Change(_cycleTime, Timeout.Infinite);
                    return;
                }

                UpdateMonitorValue($"{_plcName}.{_heartTag}", false.ToString());

                mTimersForHeartBeatFromPlc[_idx].Change(_cycleTime, Timeout.Infinite);
            }
            catch(Exception ex)
            {
                mLogger.Error($"{ex.Message}", GetType().FullName);
            }
        }

        private void HeartBeatToPlc(object? state)
        {
            try
            {
                int _idx = (int)state!; //state为计时器的索引
                List<PlcHeartBeatSet> _sets = Settings.ConfigData.HeartBeatsToPlc;
                if (_idx >= _sets.Count || _idx < 0)
                    return;

                mTimersForHeartBeatToPlc[_idx].Change(Timeout.Infinite, Timeout.Infinite); //停止计时

                PlcHeartBeatSet _plcHeartBeatSet = _sets[_idx];
                string _plcName = _plcHeartBeatSet.PlcName;
                string _heartTag = _plcHeartBeatSet.HeartTagName;
                int _cycleTime = _plcHeartBeatSet.CycleTime;

                string _lastVal = mLastHeartBeatValToPlc[_idx];
                if(_lastVal == "" || _lastVal.ToLower() == "false")
                {   
                    mPlcService.WritePlcTag(_plcName, _heartTag, true.ToString());
                    mLastHeartBeatValToPlc[_idx] = "true";
                }
                else
                {    
                    mPlcService.WritePlcTag(_plcName, _heartTag, false.ToString());
                    mLastHeartBeatValToPlc[_idx] = "false";
                }

                mTimersForHeartBeatToPlc[_idx].Change(_cycleTime, Timeout.Infinite);
            }
            catch(Exception ex)
            {
                mLogger.Error($"{ex.Message}", GetType().FullName);
            }
        }

        public bool UpdateMonitorValue(string monitorName, string monitorVal)
        {
            try
            {
                mEcsRedisClient.SetHashValue(MonitorChannelName, monitorName, monitorVal);
                return true;
            }
            catch (Exception ex)
            {
                mLogger.Error(ex.Message, GetType().FullName);
                return false;
            }
        }

        public async Task<bool> UpdateMonitorValueAsync(string monitorName, string monitorVal)
        {
            try
            {
                await mEcsRedisClient.SetHashValueAsync(MonitorChannelName, monitorName, monitorVal);
                return true;
            }
            catch (Exception ex)
            {
                mLogger.Error(ex.Message, GetType().FullName);
                return false;
            }
        }
    }
}