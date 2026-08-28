using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Uow;
using WarehouseManagement.Cells;
using WarehouseManagement.IOControls;
using WarehouseManagement.AgvTasks.Aggregates;
using WarehouseManagement.StorageBoxs.Aggregates;
using System.Net.Http;
using WarehouseManagement.AgvTasks.Dto;
using Lion.AbpPro.Extension.Customs.Http;
using Serilog;
using Lion.AbpPro.ConfigurationOptions;
using Microsoft.Extensions.Options;

namespace WarehouseManagement.AgvTasks
{
    public class RcsApiManager : AgvTaskDomainService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly AGVOptions _aGVOptions;
        //private readonly IDistributedCache<AgvTask> _cache;//设置缓存

        //    public AgvTaskManager(
        //IAgvTaskRepository AgvTaskRepository,
        //IDistributedCache<AgvTaskDto> cache)
        //    {
        //        _AgvTaskRepository = AgvTaskRepository;
        //        _cache = cache;
        //    }
        public string CMSServer { get; set; }
        public string AGVEnable { get; set; }

        public RcsApiManager(IHttpClientFactory httpClientFactory, IOptionsSnapshot<AGVOptions> aGVOptions)
        {
            _httpClientFactory = httpClientFactory;
            _aGVOptions = aGVOptions.Value;
            CMSServer = aGVOptions.Value.Server;
            AGVEnable = aGVOptions.Value.Enable;
        }
        /// <summary>
        /// 创建AGV任务
        /// </summary>
        /// <returns></returns>
        public async Task<ResultAgvTaskDto> CreateTaskAsync(string reqCode)
        {
            Log.Information("开始创建AGV任务");
            GenAgvTaskDto genAgvTaskDto = new GenAgvTaskDto(reqCode);
            var response =
  await _httpClientFactory.PostAsync<GenAgvTaskDto, ResultAgvTaskDto>("TTWMS",
  $"{CMSServer}/rcms/services/rest/hikRpcService/genAgvSchedulingTask", genAgvTaskDto);
            
            return response;
        }
        public async Task<ResultAgvTaskDto> CreateTaskAsync(string reqCode, string taskTyp, string[] userCallCodePath, string taskCode, string podCode)
        {
            Log.Information("开始创建AGV任务");
            if (AGVEnable.Equals("true"))
            {
                GenAgvTaskDto genAgvTaskDto = new GenAgvTaskDto(reqCode, taskTyp, userCallCodePath, taskCode, podCode);
                var response =
                  await _httpClientFactory.PostAsync<GenAgvTaskDto, ResultAgvTaskDto>("TTWMS",
                  $"{CMSServer}/rcms/services/rest/hikRpcService/genAgvSchedulingTask", genAgvTaskDto);
                Log.Information("AGV任务执行结果" + response.Message);
                return response;
            }
            else
            { 
                return new ResultAgvTaskDto("0", "成功", reqCode, "");
            }

        }


        /// <summary>
        /// 创建CTU任务
        /// </summary>
        /// <param name="reqCode"></param>
        /// <param name="taskTyp"></param>
        /// <param name="ctnrTyp"></param>
        /// <param name="userCallCodePath"></param>
        /// <param name="taskCode"></param>
        /// <returns></returns>
        public async Task<ResultAgvTaskDto> CreateCTUTaskAsync(string reqCode, string taskTyp, string ctnrTyp, string[] userCallCodePath, string taskCode, string boxCode)
        {
            Log.Information("开始创建CTU任务");
            if (AGVEnable.Equals("true"))
            {
                Log.Information("任务编号"+taskCode);
                GenAgvTaskDto genAgvTaskDto = new GenAgvTaskDto(reqCode, taskTyp, ctnrTyp, taskCode, userCallCodePath, boxCode);
                var response =
                  await _httpClientFactory.PostAsync<GenAgvTaskDto, ResultAgvTaskDto>("TTWMS",
                  $"{CMSServer}/rcms/services/rest/hikRpcService/genAgvSchedulingTask", genAgvTaskDto);
                Log.Information(
                    $"CTU任务执行结果 ReqCode:{reqCode} TaskCode:{taskCode} TaskTyp:{taskTyp} " +
                    $"BoxCode:{boxCode} CtnrTyp:{ctnrTyp} Start:{userCallCodePath?.FirstOrDefault()} " +
                    $"End:{userCallCodePath?.Skip(1).FirstOrDefault()} Code:{response?.Code} " +
                    $"Message:{response?.Message} Data:{response?.Data}");
                return response;
            }
            else
            {
                return new ResultAgvTaskDto("0", "成功", reqCode, "");
            }

        }
        /// <summary>
        /// 继续执行AGV任务
        /// </summary>
        /// <returns></returns>
        public async Task<ResultAgvTaskDto> ContinueTaskAsync(string reqCode)
        {
            ContinueAgvTaskDto continueAgvTaskDto =new ContinueAgvTaskDto(reqCode);
            var response =
  await _httpClientFactory.PostAsync<ContinueAgvTaskDto, ResultAgvTaskDto>("TTWMS",
  $"{CMSServer}/rcms/services/rest/hikRpcService/continueTask", continueAgvTaskDto);
            Log.Information("继续执行AGV任务");
            return response;
        }

        public async Task<ResultAgvTaskDto> CancelTaskAsync(string reqCode, string taskCode)
        {
            if (AGVEnable.Equals("true"))
            {
                CancelAgvTaskDto cancelAgvTaskDto = new CancelAgvTaskDto(reqCode, taskCode);
                var response =
      await _httpClientFactory.PostAsync<CancelAgvTaskDto, ResultAgvTaskDto>("TTWMS",
      $"{CMSServer}/rcms/services/rest/hikRpcService/cancelTask", cancelAgvTaskDto);
                return response;
            }
            else
            {
                return new ResultAgvTaskDto("0", "成功", reqCode, "");
            }
            
        }
 
        public async Task<ResultAgvTaskStatusDto> FindTaskSatusAsync(string reqCode,
      List<string> taskCodes)
        {
            // 通过access token 获取用户信息
            //Dictionary<string, string> headers = new Dictionary<string, string>
            //    { { "Authorization", $"Bearer {accessToken}" } };
            //调用AGV接口
            List<string> strs = new List<string>();
            strs.Add("123");
            GetAgvTaskStatusDto getAgvTaskStatusDto = new GetAgvTaskStatusDto(reqCode, taskCodes);
            //查询AGV任务状态接口
            var response =
  await _httpClientFactory.PostAsync<GetAgvTaskStatusDto, ResultAgvTaskStatusDto>("TTWMS",
  $"{CMSServer}/rcms/services/rest/hikRpcService/queryTaskStatus", getAgvTaskStatusDto);
            return response;

        }

        /// <summary>
        /// 查询货架\储位与物料批次绑定关系
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<ResultAgvStatusDto> QueryAgvStatusAsync(string reqCode, string mapCode)
        {
            if (AGVEnable.Equals("true"))
            {
                QueryAgvStatusDto queryAgvStatusDto = new QueryAgvStatusDto(reqCode, mapCode);
                //查询AGV任务状态接口
                var response =
      await _httpClientFactory.PostAsync<QueryAgvStatusDto, ResultAgvStatusDto>("TTWMS",
      $"{CMSServer}/rcms-dps/rest/queryAgvStatus", queryAgvStatusDto);
                return response;
            }
            else
            {
                return new ResultAgvStatusDto("0", "成功", reqCode);
            }

        }

        /// <summary>
        /// 解绑和绑定料箱和仓位
        /// </summary>
        /// <param name="reqCode"></param>
        /// <param name="stgBinCode"></param>
        /// <param name="ctnrTyp"></param>
        /// <param name="ctnrCode"></param>
        /// <param name="ctnrNum"></param>
        /// <param name="indBind"></param>
        /// <returns></returns>
        public async Task<ResultAgvTaskDto> BindCtnrAndBinAsync(string reqCode, string stgBinCode, string ctnrTyp, string ctnrCode,
            string ctnrNum, string indBind)
        {
            if (AGVEnable.Equals("true"))
            {
                BindCtnrAndBinDto bindCtnrAndBinDto = new BindCtnrAndBinDto(reqCode, stgBinCode, ctnrTyp, ctnrCode, ctnrNum, indBind);
                //查询AGV任务状态接口
                var response =
      await _httpClientFactory.PostAsync<BindCtnrAndBinDto, ResultAgvTaskDto>("TTWMS",
      $"{CMSServer}/rcms/services/rest/hikRpcService/bindCtnrAndBin", bindCtnrAndBinDto);
                return response;
            }
            else
            {
                return new ResultAgvTaskDto("0", "成功", reqCode, "");
            }

        }


    }
}
