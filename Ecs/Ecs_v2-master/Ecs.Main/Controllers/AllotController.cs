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
    /*[Route("ecs/allotment")]
    [ApiController]
    public class AllotController : ControllerBase
    {

        private readonly IAllotingService mAllotingService;
        private readonly ILog mLogger;

        private readonly IStationService mStationService;
        private readonly IPlcService mplcService;



        public AllotController(IAllotingService allotingService, ILog Logger, IStationService stationSvc, IPlcService plcService)
        {
            mAllotingService = allotingService;
            mLogger = Logger;
            mStationService = stationSvc;
            mplcService = plcService;
        }


        [HttpPost("allotMoneyType")]
        public async Task<ResDto> AllotMoneyType(int allotPosition, string parVal)
        {
            AllotResult allotResult = await mAllotingService.AllotMoneyTypeAsync(allotPosition, parVal);
            ResDto response = new ResDto
            {
                success = allotResult.success,
                msg = allotResult.errMsg
            };
            //日志： 收到这么一个消息  调用哪个接口 参数是什么  返回了什么   
            mLogger.WriteLog($"调用了ecs/allotment/allotMoneyType接口，参数为{allotPosition}、{parVal}，返回值为 success: {response.success}, msg: {response.msg}", LogGrade.INFO, GetType().FullName);
            return response;
        }

        [HttpPost("allocFinished")]
        public async Task<ResDto> AllocFinished(int allotPosition)
        {
            AllotResult allotResult = await mAllotingService.AllocFinished(allotPosition);
            ResDto response = new ResDto
            {
                success = allotResult.success,
                msg = allotResult.errMsg
            };

            //

            if (allotResult.success)
            {
                mStationService.NotifyStation($"AllocFinished{allotPosition}");
            }


            //日志： 收到这么一个消息  调用哪个接口 参数是什么  返回了什么   
            mLogger.WriteLog($"调用了ecs/allotment/allocFinished接口，参数为{allotPosition}，返回值为 success: {response.success}, msg: {response.msg}", LogGrade.INFO, GetType().FullName);
            return response;
        }

        [HttpPost("moneyAddRequest")]
        public async Task<ResDto> MoneyAddRequest(CashValue parVal)
        {
            ResDto? response;

            ResponseDto? responseDto = await mAllotingService.MoneyAddRequest(parVal);
            if (responseDto != null)
            {
                response = new ResDto
                {
                    success = responseDto.success,
                    msg = responseDto.msg
                };
                mLogger.WriteLog($"调用了ecs/allotment/moneyAddRequest接口，参数为{parVal}，返回值为 success: {response.success}, msg: {response.msg}", LogGrade.INFO, GetType().FullName);
                return response;
            }

            response = new ResDto
            {
                success = false,
                msg = "空"
            };
            mLogger.WriteLog($"调用了ecs/allotment/moneyAddRequest接口，参数为{parVal}，返回值为 success: {response.success}, msg: {response.msg}", LogGrade.INFO, GetType().FullName);
            return response;

        }

        [HttpPost("vehicleDisabled")]
        public async Task<ResDto> VehicleDisabled()
        {
            AllotResult allotResult = await mAllotingService.VehicleDisabled();
            ResDto response = new ResDto
            {
                success = allotResult.success,
                msg = allotResult.errMsg
            };
            mLogger.WriteLog($"调用了ecs/allotment/vehicleDisabled接口，返回值为 success: {response.success}, msg: {response.msg}", LogGrade.INFO, GetType().FullName);
            return response;
        }


        [HttpPost("vehicleEnabled")]
        public async Task<ResDto> VehicleEnabled()
        {
            AllotResult allotResult = await mAllotingService.VehicleEnabled();
            ResDto response = new ResDto
            {
                success = allotResult.success,
                msg = allotResult.errMsg
            };
            mLogger.WriteLog($"调用了ecs/allotment/vehicleEnabled接口，返回值为 success: {response.success}, msg: {response.msg}", LogGrade.INFO, GetType().FullName);
            return response;
        }

        [HttpPost("trayIsEmpty")]
        public async Task<ResDto> TrayIsEmpty(int emptyTrayPos)
        {
            AllotResult allotResult = await mAllotingService.TrayIsEmpty(emptyTrayPos);
            ResDto response = new ResDto
            {
                success = allotResult.success,
                msg = allotResult.errMsg
            };
            mLogger.WriteLog($"调用了ecs/allotment/trayIsEmpty接口，设置托盘为空位分支位为{emptyTrayPos}，返回值为 success: {response.success}, msg: {response.msg}", LogGrade.INFO, GetType().FullName);
            return response;
        }

        [HttpGet("ReadMoneytpyeforCallCashs")]
        public async Task<string?> ReadMoneytpyeforCallCashs(int allotPosition)
        {
            CallCash? money = await mAllotingService.ReadMoneytpyeforCallCashsAsync(allotPosition);
            if (money != null)
                return money.Money;
            else
                return null;
        }

        [HttpGet("StepReset")]
        public bool StepReset()
        {
            for (int i = 1; i <= 6; i++)
            {
                mStationService.NotifyStation($"StepReset{i}");
            }
            //向plc StepReset点位 发送一个信息1 表示我们这边已经重置过  让他们那边也重置一下 
            if (mplcService.WritePlcTag("Plc1", "StepReset", "1"))
            {
                mLogger.WriteLog($"向plc发送一个重置信号成功", LogGrade.INFO, GetType().FullName);
            }
            else
            {
                mLogger.WriteLog($"向plc发送一个重置信号失败", LogGrade.INFO, GetType().FullName);
            }
            return true;

        }

        [HttpGet("allocFinished2")]
        public  bool AllocFinished2(int allotPosition)
        {

            //通知用手将空托盘拿开了
             mStationService.NotifyStation($"AwayWithHands{allotPosition}");

            //日志： 收到这么一个消息  调用哪个接口 参数是什么  返回了什么   
            mLogger.WriteLog($"调用了ecs/allotment/AllocFinished2，参数为{allotPosition}", LogGrade.INFO, GetType().FullName);
            return true;
        }


    }*/
}
