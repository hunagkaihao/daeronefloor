using Ecs.Models;
using Shared.Logger.ILogger;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Ecs.Services
{
    public class ErpService
    {
        private readonly ILog _logger;
        private readonly JsonSerializerOptions _jsonOptions;
        private const string ErpBaseUrl = "http://192.168.30.67:7066";

        public ErpService(ILog logger)
        {
            _logger = logger;
            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
        }

        public async Task<bool> PushToErp(string lxcode, double weight, List<Goods> material, string mcode)
        {
            // 将原来PushToErp方法的实现移到这里
            // 内容与原方法相同，但使用类的成员变量_logger和_jsonOptions
        }
    }
} 