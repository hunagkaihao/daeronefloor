using Ecs.Domain.Stations;
using Shared.Config;
using Shared.Logger.ILogger;
using Shared.Redis.IRedisCli;

namespace Ecs.Service.Stations
{
    public class StationService : IStationService
    {
        private readonly ILog _logService;
        private readonly IRedisClient _redisClient;
        private static readonly string NotifierChannelName = "Station.Notifier";
        private static readonly string NotifierTempChannelName = "Station.NotifierTemp";

        public StationService(ILog logger, IRedisClient redisClient)
        {
            _logService = logger;
            _redisClient = redisClient;
            _redisClient.Build(Settings.ConfigData.RedisConnString, Settings.ConfigData.RedisDBNumForEcs);

            try
            {
                string?[] notifierKeys = _redisClient.GetHashFields(NotifierChannelName);
                string?[] notifierTempKeys = _redisClient.GetHashFields(NotifierTempChannelName);
                _redisClient.RemoveHashFields(NotifierChannelName, notifierKeys);
                _redisClient.RemoveHashFields(NotifierTempChannelName, notifierTempKeys);
            }
            catch (Exception ex)
            {
                _logService.Error(ex.Message, GetType().FullName);
            }
        }

        public void NotifyStation(string notifierName)
        {
            try
            {
                string? notifierVal = _redisClient.GetHashValue(NotifierChannelName, notifierName);
                if (notifierVal == null)
                    _redisClient.SetHashValue(NotifierChannelName, notifierName, "1");
                else
                {
                    if (!int.TryParse(notifierVal, out int val))
                        _redisClient.SetHashValue(NotifierChannelName, notifierName, "1");
                    else
                    {
                        val++;
                        if (val == int.MaxValue)
                            val = 1;
                        _redisClient.SetHashValue(NotifierChannelName, notifierName, val.ToString());
                    }
                }
            }
            catch (Exception e)
            {
                _logService.Error(e.Message, GetType().FullName);
            }
        }

        public bool? IsNotifierValChanged(string notifierName)
        {
            try
            {
                string? notifierVal = _redisClient.GetHashValue(NotifierChannelName, notifierName);
                string? notifierTempVal = _redisClient.GetHashValue(NotifierTempChannelName, notifierName);
                if (notifierVal != notifierTempVal)
                {
                    _redisClient.SetHashValue(NotifierTempChannelName, notifierName, notifierVal);
                    return true;
                }
                return false;
            }
            catch (Exception e)
            {
                _logService.Error(e.Message, GetType().FullName);
                return null;
            }
        }

        public void UpdateStationInfo(string stationCode, string infoMark, string info)
        {
            try
            {
                _redisClient.SetHashValue($"{stationCode}.RealTime", infoMark, info);
            }
            catch (Exception e)
            {
                _logService.Error(e.Message, GetType().FullName);
            }
        }

        public async Task UpdateStationInfoAsync(string stationCode, string infoMark, string info)
        {
            try
            {
                await _redisClient.SetHashValueAsync($"{stationCode}.RealTime", infoMark, info);
            }
            catch (Exception e)
            {
                _logService.Error(e.Message, GetType().FullName);
            }
        }

        public string? GetStationInfo(string stationCode, string infoMark)
        {
            try
            {
                return _redisClient.GetHashValue($"{stationCode}.RealTime", infoMark);
            }
            catch (Exception e)
            {
                _logService.Error(e.Message, GetType().FullName);
                return null;
            }
        }

        public async Task<string?> GetStationInfoAsync(string stationCode, string infoMark)
        {
            try
            {
                return await _redisClient.GetHashValueAsync($"{stationCode}.RealTime", infoMark);
            }
            catch (Exception e)
            {
                _logService.Error(e.Message, GetType().FullName);
                return null;
            }
        }

        public Dictionary<string, string>? GetAllStationInfo(string stationCode)
        {
            try
            {
                KeyValuePair<string?, string?>[] value = _redisClient.GetAllHashFieldValuePairs($"{stationCode}.RealTime");
                if (value.Length == 0)
                    return new Dictionary<string, string>();

                Dictionary<string, string> keyValuePairs = new();
                foreach(var kvp in value)
                {
                    keyValuePairs.Add(kvp.Key ?? "", kvp.Value ?? "");
                }
                return keyValuePairs;
            }
            catch (Exception e)
            {
                _logService.Error(e.Message, GetType().FullName);
                return null;
            }
        }

        public async Task<Dictionary<string, string>?> GetAllStationInfoAsync(string stationCode)
        {
            try
            {
                KeyValuePair<string?, string?>[] value = await _redisClient.GetAllHashFieldValuePairsAsync($"{stationCode}.RealTime");
                if (value.Length == 0)
                    return new Dictionary<string, string>();

                Dictionary<string, string> keyValuePairs = new();
                foreach (var kvp in value)
                {
                    keyValuePairs.Add(kvp.Key ?? "", kvp.Value ?? "");
                }
                return keyValuePairs;
            }
            catch (Exception e)
            {
                _logService.Error(e.Message, GetType().FullName);
                return null;
            }
        }
    }
}
