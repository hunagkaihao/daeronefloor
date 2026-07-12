using Ecs.BgJob;
using Ecs.Domain.Alloting;
using Ecs.Domain.Alloting.Models;
using Ecs.Domain.DaerSsx;
using Ecs.Domain.DaerSsx.Models;
using Ecs.Domain.Mjjs;
using Ecs.Domain.Models;
using Ecs.Domain.Plcs;
using Ecs.Domain.Stations;
using Ecs.EfCore.Repositories;
using Ecs.Main.Dto;
using Ecs.Service.Stations;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using Shared.Logger.ILogger;
using Shared.Logger.ILogger.Enumeration;

using System.Text;
using System.Text.Json;

namespace Ecs.Main.Controllers
{
    [Route("ecs/daerssx")]
    [ApiController]
    public class DaerOutBoxController : ControllerBase
    {


        private readonly ILog mLogger;

        private readonly IStationService mStationService;
        private readonly IPlcService mplcService;


        private readonly IDaerSsxService mDaerSsxService;

        public DaerOutBoxController(ILog Logger, IStationService stationSvc, IPlcService plcService, IDaerSsxService daerSsxService)
        {

            mLogger = Logger;
            mStationService = stationSvc;
            mplcService = plcService;

            mDaerSsxService = daerSsxService;
        }

        [HttpGet("getPendingBoxRecordsAsync")]
        public async Task<List<BoxRecord>?> GetPendingBoxRecordsAsync()
        {
            // 验证请求参数  


            try
            {
                // 调用 Service 层来处理业务逻辑  
                return await mDaerSsxService.GetPendingBoxRecordsAsync();


            }
            catch (Exception ex)
            {
                // 记录错误日志  
                mLogger.Error($"Error adding outbox tasks: {ex.Message}");
                return null;
            }
        }

        [HttpGet("getAllBoxRecordsByTaskIdAsync")]
        public async Task<List<BoxRecord>?> GetAllBoxRecordsByTaskIdAsync()
        {
            // 验证请求参数  


            try
            {
                // 调用 Service 层来处理业务逻辑  
                return await mDaerSsxService.GetAllBoxRecordsByTaskIdAsync();


            }
            catch (Exception ex)
            {
                // 记录错误日志  
                mLogger.Error($"Error adding outbox tasks: {ex.Message}");
                return null;
            }
        }

        [HttpPost("addOutBoxTasks")]
        public async Task<IActionResult> AddOutBoxTasks([FromBody] OutBoxTaskRequest request)
        {
            // 验证请求参数  
            if (request == null)
            {
                return BadRequest(new { status = "error", message = "请求体不能为空" });
            }
            if (string.IsNullOrEmpty(request.SupplierCode))
            {
                return BadRequest(new { status = "error", message = "供应商代码不能为空" });
            }
            if (request.BoxCount <= 0)
            {
                return BadRequest(new { status = "error", message = "箱子数量必须大于 0" });
            }

            try
            {
                // 调用 Service 层来处理业务逻辑  
                string meg = await mDaerSsxService.AddOutBoxTaskAsync(request.SupplierCode, request.BoxCount);
                if (meg == "success")
                {
                    return Ok(new { status = "success", message = "任务下发成功" }); // 返回成功消息  
                }
                else
                {
                    return BadRequest(new { status = "error", message = meg }); // 返回 Service 层返回的错误消息  
                }
            }
            catch (Exception ex)
            {
                // 记录错误日志  
                mLogger.Error($"Error adding outbox tasks: {ex.Message}");
                return StatusCode(500, new { status = "error", message = "服务器内部错误" }); // 返回通用的服务器错误消息  
            }
        }
        /// <summary>
        /// 根据ASN码来请求
        /// </summary>
        /// <param name="ccode"></param>
        /// <returns></returns>
        [HttpGet("setASNCodeInfo")]
        public async Task<IActionResult> SetASNCodeInfoAsync([FromQuery]string ccode)
        {
            //校验传递的参数
            if (ccode == null)
            {
                mLogger.Error($"ASN码不能为空！");
                return BadRequest(new { status = "error", message = "ASN码不能为空" });

            }

            var flag = await mDaerSsxService.SetASNCodeAsync(ccode);

            if (flag == true)
            {
                return Ok(new { status = "success", message = "输入成功" });
            }
            else
            {
                return BadRequest(new { status = "error", message = "物料进货未完成" });
            }
            

        }

        [HttpGet("getIntoStroge")]
        public async Task<IntoStrogeDto> GetIntoStorageInfo()
        {
            try
            {
                // 调用 Service 层来处理业务逻辑  
                return await mDaerSsxService.GetIntoStrogeInfoAsync();

            }
            catch (Exception ex)
            {
                // 记录错误日志  
                mLogger.Error($"错误信息： {ex.Message}");
                return null;
            }

        }

       
        public class OutBoxTaskRequest
        {
            public string? SupplierCode { get; set; }
            public int BoxCount { get; set; }
        }


    }
}
