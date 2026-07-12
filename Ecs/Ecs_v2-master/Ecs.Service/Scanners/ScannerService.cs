using Ecs.Domain.Scanners;
using Newtonsoft.Json;
using Shared.Config;
using Shared.Logger.ILogger;
using Shared.Logger.ILogger.Enumeration;
using Shared.Redis.IRedisCli;
using System.Reflection;

namespace Ecs.Service.Scanners
{
    public class ScannerService : IScannerService
    {
        private readonly IRedisClient _redisClient;
        private readonly ILog _logger;

        public ScannerService(IRedisClient redisClient, ILog logger)
        {
            _redisClient = redisClient;
            _redisClient.Build(Settings.ConfigData.RedisConnString, Settings.ConfigData.RedisDBNumForEcs);
            _logger = logger;
        }

        public async Task<bool> SendScannerCmdAsync(string scannerSvrNm, string dataSaveChannel)
        {
            try
            {
                if (scannerSvrNm == string.Empty)
                    return false;
                if (dataSaveChannel == string.Empty)
                    return false;

                ScannerMsg msg = new ScannerMsg()
                {
                    Cmd = "Scan",
                    ResponseChannel = dataSaveChannel
                };

                string data = JsonConvert.SerializeObject(msg);
                await _redisClient.PublishAsync($"{scannerSvrNm}.Cmd", data);
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error($"{ex.Message}", GetType().FullName);
                return false;
            }
        }

        public async Task<string?> GetScanResultAsync(string dataSaveChannel)
        {
            try
            {
                string? ret = await _redisClient.GetStringValueAsync(dataSaveChannel);
                return ret;
            }
            catch (Exception ex)
            {
                _logger.Error($"{ex.Message}", GetType().FullName);
                return null;
            }
        }

        public Task<bool?> GetScanSvrConnectStateAsync(string scannerSvrNm)
        {
            throw new NotImplementedException();
        }
    }
}
