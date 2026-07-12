using Microsoft.AspNetCore.Mvc;
using Ecs.Domain.Plcs;
using Ecs.Main.Dto;

namespace Ecs.Main.Controllers
{
    [Route("Ecs/Plc")]
    [ApiController]
    public class PlcController : ControllerBase
    {
        private readonly IPlcService _plcService;

        public PlcController(IPlcService plcService)
        {
            _plcService = plcService;
        }

        [HttpGet("plcMonitor")]
        public async Task<Dictionary<string, string>> GetPlcMonitor()
        {
            var res = await _plcService.GetAllMonitorValueAsync();
            return res;
        }        

        [HttpPost("plcWrite")]
        public async Task<ResultDto> WritePlcTag(string plcName, string tagName, string value)
        {
            bool ret = await _plcService.WritePlcTagAsync(plcName, tagName, value);
            if (!ret)
                return new ResultDto() { success = false, message = $"Write {plcName}.{tagName} with value {value} failed" };
            else
                return new ResultDto() { success = true, message = $"Write {plcName}.{tagName} with value {value} succeeded" };
        }
    }
}
