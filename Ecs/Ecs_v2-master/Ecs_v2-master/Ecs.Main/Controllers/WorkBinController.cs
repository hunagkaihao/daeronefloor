using Ecs.BgJob;
using Ecs.Domain.Alloting;
using Ecs.Domain.Alloting.Models;
using Ecs.Domain.Mjjs;
using Ecs.Domain.Plcs;
using Ecs.Domain.Stations;
using Ecs.Main.Dto;
using Ecs.Service.Stations;
using Microsoft.AspNetCore.Mvc;
using Shared.Logger.ILogger;
using Shared.Logger.ILogger.Enumeration;

namespace Ecs.Main.Controllers
{
    [Route("ecs")]
    [ApiController]
    public class WorkBinController : ControllerBase
    {

      
        private readonly ILog mLogger;

        private readonly IStationService mStationService;
        private readonly IPlcService mplcService;



        public WorkBinController( ILog Logger, IStationService stationSvc, IPlcService plcService)
        {
          
            mLogger = Logger;
            mStationService = stationSvc;
            mplcService = plcService;
        }

        [HttpGet("LabelOver")]
        public void LabelOver()
        {


            if (mplcService.WritePlcTag("Plc1", "WorkbinLabeling", "1"))
            {
                mLogger.WriteLog($"向plc1发送一个贴标完成信号成功", LogGrade.INFO, GetType().FullName);
            }


        }


        [HttpGet("BandingOver")]
        public void BandingOver()
        {


            if (mplcService.WritePlcTag("Plc1", "WorkbinBanding", "1"))
            {
                mLogger.WriteLog($"向plc1发送一个绑定完成信号成功", LogGrade.INFO, GetType().FullName);
            }


        }


        [HttpGet("RequestCheck")]
        public void RequestCheck()
        {
           
          
            if (mplcService.WritePlcTag("Plc1", "RequestCheck", "1"))
            {
                mLogger.WriteLog($"向plc1发送一个请求抽检信号成功", LogGrade.INFO, GetType().FullName);
            }
            

        }


        [HttpGet("CheckOver")]
        public void CheckOver()
        {


            if (mplcService.WritePlcTag("Plc1", "CheckOver", "1"))
            {
                mLogger.WriteLog($"向plc1发送一个抽检完成信号成功", LogGrade.INFO, GetType().FullName);
            }


        }





        [HttpGet("GetWorkbinRuntype")]
        public  async Task<string> GetWorkbinRuntype()
        {

           var type=await  mplcService.ReadPlcTagAsync("Plc1", "WorkbinRunType").ConfigureAwait(false);
            if (type == null)
            {
                return "";

            }
            else
            {
                return type.Value.ToString();

            }

        }


        [HttpGet("GetTrayRunType")]
        public async Task<string> GetTrayRunType()
        {

            var type = await mplcService.ReadPlcTagAsync("Plc2", "TrayRunType").ConfigureAwait(false);
            if (type == null)
            {
                return "";

            }
            else
            {
                return type.Value.ToString();

            }

        }

        [HttpGet("GetWorkBinDevType")]
        public async Task<string> GetWorkBinDevType()
        {
            //1自动 2手动

            var type = await mplcService.ReadPlcTagAsync("Plc1", "WorkbinDeviceType").ConfigureAwait(false);
            if (type == null)
            {
                return "";

            }
            else
            {
                return type.Value.ToString();

            }

        }


        //达尔

        [HttpGet("GetHCstataType")]
        public async Task<string> GetHCstataType()
        {
            //1自动 2手动

            var type = await mplcService.ReadPlcTagAsync("Plc1", "HcState").ConfigureAwait(false);
            if (type == null)
            {
                return "";

            }
            else
            {
                return type.Value.ToString();

            }

        }

    }
}
