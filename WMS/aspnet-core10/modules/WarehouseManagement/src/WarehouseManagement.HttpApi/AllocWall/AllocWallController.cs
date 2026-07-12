using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseManagement.AllocWall.Dto;

namespace WarehouseManagement.AllocWall
{
    [Route("AllocWall")]
    public class AllocWallController : WarehouseManagementController, IAllocWallService
    {
        private readonly IAllocWallService _allocWallService;

        public AllocWallController(IAllocWallService allocWallService)
        {
            _allocWallService = allocWallService;
        }

        [HttpPost("turnoff")]
        [SwaggerOperation(summary: "熄灭分拨墙指示灯", Tags = new[] { "AllocWall" })]
        public async Task<bool> TurnOffLight(string controllerIP, int channelPort, int lightPos)
        {
            return await _allocWallService.TurnOffLight(controllerIP, channelPort, lightPos);
        }

        [HttpPost("turnon")]
        [SwaggerOperation(summary: "点亮分拨墙指示灯", Tags = new[] { "AllocWall" })]
        public async Task<bool> TurnOnLight(string controllerIP, int channelPort, int lightPos, LightColor color, int markLow, int markHigh)
        {
            return await _allocWallService.TurnOnLight(controllerIP, channelPort, lightPos, color, markLow, markHigh);
        }
        [HttpPost("buttonPushed")]
        [SwaggerOperation(summary: "点亮分拨墙指示灯", Tags = new[] { "AllocWall" })]
        public async Task<ButtonPushedOutDto> WallButtonPushed(ButtonPushedDto input)
        {
            return await _allocWallService.WallButtonPushed(input);
        }
    }
}
