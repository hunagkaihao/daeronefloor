using Microsoft.AspNetCore.Mvc;
using Ecs.Domain.Stations;
using Ecs.Main.Dto;
using Ecs.Domain.Scanners;

namespace Ecs.Main.Controllers
{
    [Route("Ecs/Scanner")]
    [ApiController]
    public class ScannerController : ControllerBase
    {
        private readonly IScannerService _scanService;

        public ScannerController(IScannerService scanServie)
        {
            _scanService = scanServie;
        }

        [HttpPost("scan")]
        public async Task<ResultDto> Scan(string scannerSvrName, string retChannel)
        {
            bool ret = await _scanService.SendScannerCmdAsync(scannerSvrName, retChannel);
            return new ResultDto() { success = ret, message = ret ? "发送成功" : "发送失败" };
        }

        [HttpPost("scanResult")]
        public async Task<string> GetScanRslt(string retChannel)
        {
            string? ret = await _scanService.GetScanResultAsync(retChannel);
            return ret == null ? "No Response" : ret;
        }


    }
}
