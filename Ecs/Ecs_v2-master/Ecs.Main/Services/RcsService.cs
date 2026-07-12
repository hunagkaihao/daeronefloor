using Ecs.Main.Dto;
using Shared.HttpHelp;
using System;
using System.Threading.Tasks;

namespace Ecs.Main.Services
{
    public class RcsService
    {
        private readonly string _cmsserver;
        private readonly string _agvEnable;

        public RcsService()
        {
            // 从配置文件中读取配置
            _cmsserver = Shared.Config.Settings.ConfigData.CMSServer ?? "http://localhost:8080";
            _agvEnable = Shared.Config.Settings.ConfigData.AGVEnable ?? "false";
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
            Console.WriteLine("开始创建CTU任务");
            if (_agvEnable.Equals("true"))
            {
                Console.WriteLine("任务编号" + taskCode);
                GenAgvTaskDto genAgvTaskDto = new GenAgvTaskDto(reqCode, taskTyp, ctnrTyp, taskCode, userCallCodePath, boxCode);
                var response = await RestApi.PostAsync<ResultAgvTaskDto>(_cmsserver,
                    "/rcms/services/rest/hikRpcService/genAgvSchedulingTask", genAgvTaskDto);
                Console.WriteLine("CTU任务执行结果" + response.Message);
                return response;
            }
            else
            {
                return new ResultAgvTaskDto("0", "成功", reqCode, "");
            }
        }

        /// <summary>
        /// 解绑和绑定料箱和仓位
        /// </summary>
        /// <param name="reqCode">请求编号</param>
        /// <param name="stgBinCode">仓位编码</param>
        /// <param name="ctnrTyp">容器类型（2=大料箱，1=小料箱）</param>
        /// <param name="ctnrCode">料箱编码</param>
        /// <param name="ctnrNum">容器数量</param>
        /// <param name="indBind">"1"表示绑定，"0"表示解绑</param>
        /// <returns></returns>
        public async Task<ResultAgvTaskDto> BindCtnrAndBinAsync(string reqCode, string stgBinCode, string ctnrTyp, string ctnrCode, string ctnrNum, string indBind)
        {
            Console.WriteLine($"开始{(indBind == "1" ? "绑定" : "解绑")}料箱和仓位");
            
            if (_agvEnable.Equals("true"))
            {
                try
                {
                    BindCtnrAndBinDto dto = new BindCtnrAndBinDto(reqCode, stgBinCode, ctnrTyp, ctnrCode, ctnrNum, indBind);
                    dto.ReqTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    
                    var response = await RestApi.PostAsync<ResultAgvTaskDto>(_cmsserver,
                        "/rcms/services/rest/hikRpcService/bindCtnrAndBin", dto);
                    
                    Console.WriteLine($"料箱和仓位{(indBind == "1" ? "绑定" : "解绑")}结果: {response.Message}");
                    return response;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"调用RCS绑定/解绑接口失败: {ex.Message}");
                    return new ResultAgvTaskDto("1", $"调用RCS接口失败: {ex.Message}", reqCode, "");
                }
            }
            else
            {
                Console.WriteLine("AGV功能未启用，模拟返回成功");
                return new ResultAgvTaskDto("0", "成功", reqCode, "");
            }
        }

        /// <summary>
        /// 解绑和绑定料箱和仓位（使用DTO）
        /// </summary>
        /// <param name="dto">绑定/解绑数据传输对象</param>
        /// <returns></returns>
        public async Task<ResultAgvTaskDto> BindCtnrAndBinAsync(BindCtnrAndBinDto dto)
        {
            return await BindCtnrAndBinAsync(dto.ReqCode, dto.StgBinCode, dto.CtnrTyp, dto.CtnrCode, dto.CtnrNum, dto.IndBind);
        }

        /// <summary>
        /// 取消 RCS 任务（POST .../hikRpcService/cancelTask）
        /// </summary>
        /// <param name="reqCode">本次请求唯一编号（32 位 Guid N）</param>
        /// <param name="taskCode">要取消的任务单号（如 AGV 任务主键 Id.ToString()）</param>
        public async Task<ResultAgvTaskDto> CancelTaskAsync(string reqCode, string taskCode)
        {
            Console.WriteLine($"开始取消RCS任务, TaskCode={taskCode}");

            if (_agvEnable.Equals("true"))
            {
                try
                {
                    var dto = new CancelAgvTaskDto(reqCode, taskCode);
                    var response = await RestApi.PostAsync<ResultAgvTaskDto>(_cmsserver,
                        "/rcms/services/rest/hikRpcService/cancelTask", dto);

                    if (response == null)
                    {
                        return new ResultAgvTaskDto("1", "RCS 返回为空", reqCode, "");
                    }

                    Console.WriteLine($"取消任务结果: Code={response.Code}, Message={response.Message}");
                    return response;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"调用RCS取消任务接口失败: {ex.Message}");
                    return new ResultAgvTaskDto("1", $"调用RCS取消任务失败: {ex.Message}", reqCode, "");
                }
            }

            Console.WriteLine("AGV功能未启用，模拟取消成功");
            return new ResultAgvTaskDto("0", "成功", reqCode, "");
        }
    }
}

