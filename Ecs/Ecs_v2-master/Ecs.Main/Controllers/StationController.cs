using Microsoft.AspNetCore.Mvc;
using Ecs.Domain.Stations;
using Ecs.Main.Dto;
using System;

namespace Ecs.Main.Controllers
{
    [Route("Ecs/Station")]
    [ApiController]
    public class StationController : ControllerBase
    {
        private readonly IStationService _stationService;

        public StationController(IStationService stationService)
        {
            _stationService = stationService;
        }

        [HttpGet("stationInfo")]
        public async Task<Dictionary<string, string>> GetStationInfo(string stationCode)
        {
            Dictionary<string, string>? info = await _stationService.GetAllStationInfoAsync(stationCode);
            return info ?? new Dictionary<string, string>();
        }

        /// <summary>
        /// 触发HDTask通知，用于触发空满交换任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("triggerHDTask")]
        public ResultDto TriggerHDTask()
        {
            try
            {
                _stationService.NotifyStation("HDTask");
                return new ResultDto() { success = true, message = "HDTask通知触发成功" };
            }
            catch (Exception ex)
            {
                return new ResultDto() { success = false, message = $"触发失败: {ex.Message}" };
            }
        }
    }
}
