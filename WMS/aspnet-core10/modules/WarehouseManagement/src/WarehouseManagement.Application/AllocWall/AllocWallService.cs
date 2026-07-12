using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseManagement.AllocWall.Dto;
using WarehouseManagement.Permissions;

namespace WarehouseManagement.AllocWall
{
    public class AllocWallService : WarehouseManagementAppService, IAllocWallService
    {
        private readonly AllocWallManager _allocWallManager;
        private object _lock = new object();

        public AllocWallService(AllocWallManager allocWallManager)
        {
            _allocWallManager = allocWallManager;
        }

        public async Task<bool> TurnOffLight(string controllerIP, int channelPort, int lightPos)
        {
            return await _allocWallManager.TurnOffLight(controllerIP, channelPort, (byte)lightPos);
        }

        public async Task<bool> TurnOnLight(string controllerIP, int channelPort, int lightPos, LightColor color, int markLow, int markHigh)
        {
            return await _allocWallManager.TurnOnLight(controllerIP, channelPort, (byte)lightPos, color, markLow, markHigh);
        }
        public async Task<ButtonPushedOutDto> WallButtonPushed(ButtonPushedDto input)
        {
            return await _allocWallManager.WallButtonPushed(input);
        }
    }
}
