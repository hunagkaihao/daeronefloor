using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using WarehouseManagement.AllocWall.Dto;

namespace WarehouseManagement.AllocWall
{
    public interface IAllocWallService : IApplicationService
    {
        Task<bool> TurnOnLight(string controllerIP, int channelPort, int lightPos, LightColor color, int markLow, int markHigh);

        Task<bool> TurnOffLight(string controllerIP, int channelPort, int lightPos);

        Task<ButtonPushedOutDto> WallButtonPushed(ButtonPushedDto input);
    }
}
