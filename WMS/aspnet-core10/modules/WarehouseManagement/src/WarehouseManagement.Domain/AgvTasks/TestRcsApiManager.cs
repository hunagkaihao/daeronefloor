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
using Volo.Abp.Domain.Entities;

namespace WarehouseManagement.AgvTasks
{
    public class TestRcsApiManager : AgvTaskDomainService
    {
        /// <summary>
        /// 测试使用，正式环境不使用
        /// </summary>
        public TestRcsApiManager()
        {

        }
        public async Task<ResultAgvTaskDto> CreateTaskAsync(string reqCode)
        {
            return new ResultAgvTaskDto("0", "成功", reqCode, "");

        }
        public async Task<ResultAgvTaskDto> CreateTaskAsync(string reqCode, string taskTyp, string[] userCallCodePath, string taskCode, string podCode)
        {

            return new ResultAgvTaskDto("0", "成功", reqCode, "");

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
            return new ResultAgvTaskDto("0", "成功", reqCode, "");

        }
        /// <summary>
        /// 继续执行AGV任务
        /// </summary>
        /// <returns></returns>
        public async Task<ResultAgvTaskDto> ContinueTaskAsync(string reqCode)
        {
            return new ResultAgvTaskDto("0", "成功", reqCode, "");
        }

        public async Task<ResultAgvTaskDto> CancelTaskAsync(string reqCode)
        {
            return new ResultAgvTaskDto("0", "成功", reqCode, "");
        }

        public async Task<ResultAgvTaskDto> CancelTaskAsync(string reqCode, string s)
        {
            return new ResultAgvTaskDto("0", "成功", reqCode, "");
        }

        public async Task<ResultAgvTaskStatusDto> FindTaskSatusAsync(string reqCode,
List<string> taskCodes)
        {
            return new ResultAgvTaskStatusDto();

        }

        /// <summary>
        /// 查询货架\储位与物料批次绑定关系
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<ResultAgvStatusDto> QueryAgvStatusAsync(string reqCode, string mapCode)
        {
            return new ResultAgvStatusDto("0", "成功", reqCode);

        }

        public async Task<ResultAgvTaskDto> BindCtnrAndBinAsync(string reqCode, string stgBinCode, string ctnrTyp, string ctnrCode,
    string ctnrNum, string indBind)
        {

            return new ResultAgvTaskDto("0", "成功", reqCode, "");


        }
    }
}
