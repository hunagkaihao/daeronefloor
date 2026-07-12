using Lion.AbpPro.Extension.Customs.Dtos;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using WarehouseManagement.AgvTasks.Dto;

namespace WarehouseManagement.AgvTasks
{
    [Route("AgvTasks")]
    public class AgvTasksController : WarehouseManagementController, IAgvTaskAppService
    {
        private readonly IAgvTaskAppService _agvTaskAppService;

        public AgvTasksController(IAgvTaskAppService agvTaskAppService)
        {
            _agvTaskAppService = agvTaskAppService;
        }

        [HttpPost("create")]
        [SwaggerOperation(summary: "创建AGV任务", Tags = new[] { "AgvTasks" })]
        public async Task<AgvTaskDto> CreateAsync(CreateAgvTaskDto input)
        {
            return await _agvTaskAppService.CreateAsync(input);
        }
        [HttpPost("createAGVTaskInZdld")]
        [SwaggerOperation(summary: "创建AGV任务(中大立德)", Tags = new[] { "AgvTasks" })]
        public async Task<ResultAgvTaskDto> CreateAgvTaskInZdldAsync(CreateAgvTaskDto input)
        {
            return await _agvTaskAppService.CreateAgvTaskInZdldAsync(input);
        }
        //[HttpPost("createCTUStockIn")]
        //[SwaggerOperation(summary: "创建CTU入库任务", Tags = new[] { "AgvTasks" })]
        //public async Task CreateCTUStockInAsync(string boxCode)
        //{
        //    await _agvTaskAppService.CreateCTUStockInAsync(boxCode);
        //}
        [HttpPost("createCTUStockIn")]
        [SwaggerOperation(summary: "创建CTU入库任务", Tags = new[] { "AgvTasks" })]
        public async Task CreateCTUStockInAsync(string boxCode, string startCellCode)
        {
            await _agvTaskAppService.CreateCTUStockInAsync(boxCode, startCellCode);
        }
        [HttpPost("createCTUStockOut")]
        [SwaggerOperation(summary: "创建CTU出库任务", Tags = new[] { "AgvTasks" })]
        public async Task CreateCTUStockOutAsync(string boxCode, string endCellCode)
        {
            await _agvTaskAppService.CreateCTUStockOutAsync(boxCode, endCellCode);
        }
        [HttpPost("finishCTUStockIn")]
        [SwaggerOperation(summary: "完成CTU入库任务", Tags = new[] { "AgvTasks" })]
        public async Task FinishCTUStockInAsync(IdIntInput input)
        {
            await _agvTaskAppService.FinishCTUStockInAsync(input);
        }

        [HttpPost("delete")]
        [SwaggerOperation(summary: "删除AGV任务", Tags = new[] { "AgvTasks" })]
        public async Task DeleteAsync(IdIntInput input)
        {
            await _agvTaskAppService.DeleteAsync(input);
        }
        [HttpPost("page")]
        [SwaggerOperation(summary: "获取AGV任务清单", Tags = new[] { "AgvTasks" })]
        public async Task<PagedResultDto<AgvTaskDto>> GetPagingListAsync(PagingAgvTaskListInput input)
        {
            return await _agvTaskAppService.GetPagingListAsync(input); ;
        }

        [HttpPost("update")]
        [SwaggerOperation(summary: "修改AGV任务", Tags = new[] { "AgvTasks" })]
        public async Task<AgvTaskDto> UpdateAsync(UpdateAgvTaskDto input)
        {
            return await _agvTaskAppService.UpdateAsync(input);
        }
        [HttpPost("assignCTUStockIn")]
        [SwaggerOperation(summary: "下达CTU入库任务", Tags = new[] { "AgvTasks" })]
        public async Task AssignCTUStockInAsync(string reqCode)
        {
            await _agvTaskAppService.AssignCTUStockInAsync(reqCode);
        }
        [HttpPost("excuteCTUStockIn")]
        [SwaggerOperation(summary: "执行CTU入库任务", Tags = new[] { "AgvTasks" })]
        public async Task ExcuteCTUStockInAsync(string reqCode)
        {
            await _agvTaskAppService.ExcuteCTUStockInAsync(reqCode);
        }
        [HttpPost("createAgvTask")]
        [SwaggerOperation(summary: "创建AGV任务", Tags = new[] { "AgvTasks" })]
        public async Task CreateAgvTaskAsync(CreateAgvTaskDto input)
        {
            await _agvTaskAppService.CreateAgvTaskAsync(input);
        }
        [HttpPost("createCTUTask")]
        [SwaggerOperation(summary: "创建CTU任务", Tags = new[] { "AgvTasks" })]
        public async Task<ResultAgvTaskDto> CreateCTUTaskAsync(CreateCTUTaskDto input)
        {
            return await _agvTaskAppService.CreateCTUTaskAsync(input);
        }
        [HttpPost("getAgvTaskStatus")]
        [SwaggerOperation(summary: "创建AGV任务", Tags = new[] { "AgvTasks" })]
        public async Task GetAgvTaskStatusAsync(CreateAgvTaskDto input)
        {
            await _agvTaskAppService.GetAgvTaskStatusAsync(input);
        }
        [HttpPost("agvCallback")]
        [SwaggerOperation(summary: "创建AGV任务", Tags = new[] { "AgvTasks" })]
        public async Task<ResultAgvTaskDto> AgvCallbackAsync(AgvCallBackRequest input)
        {
            return await _agvTaskAppService.AgvCallbackAsync(input);
        }
        [HttpPost("ctuCallback")]
        [SwaggerOperation(summary: "CTU任务回调", Tags = new[] { "AgvTasks" })]
        public async Task<ResultAgvTaskDto> CtuCallbackAsync(AgvCallBackRequest input)
        {
            return await _agvTaskAppService.CtuCallbackAsync(input);
        }
        [HttpPost("setAsExecuting")]
        [SwaggerOperation(summary: "将任务设置为执行中", Tags = new[] { "AgvTasks" })]
        public async Task SetAsExecutingAsync(int taskId)
        {
            await _agvTaskAppService.SetAsExecutingAsync(taskId);
        }
        [HttpPost("setAsCompleted")]
        [SwaggerOperation(summary: "将任务设置为完成", Tags = new[] { "AgvTasks" })]
        public async Task SetAsCompletedAsync(int taskId)
        {
            await _agvTaskAppService.SetAsCompletedAsync(taskId);
        }
        [HttpPost("setAsCancel")]
        [SwaggerOperation(summary: "将任务设置为取消", Tags = new[] { "AgvTasks" })]
        public async Task SetAsCancelAsync(int taskId,bool isSync)
        {
            await _agvTaskAppService.SetAsCancelAsync(taskId, isSync);
        }
        [HttpPost("getByTaskId")]
        [SwaggerOperation(summary: "获取AGV任务", Tags = new[] { "AgvTasks" })]
        public async Task<AgvTaskDto> GetByTaskIdAsync(IdIntInput input)
        {
            return await _agvTaskAppService.GetByTaskIdAsync(input);
        }
        
        [HttpPost("queryAgvStatus")]
        [SwaggerOperation(summary: "获取AGV状态", Tags = new[] { "AgvTasks" })]
        public async Task<ResultAgvStatusDto> QueryAgvStatusAsync(string mapCode)
        {
            return await _agvTaskAppService.QueryAgvStatusAsync(mapCode);
        }
        [HttpPost("bindCtnrAndBin")]
        [SwaggerOperation(summary: "解绑和绑定料箱和仓位", Tags = new[] { "AgvTasks" })]
        public async Task<ResultAgvTaskDto> BindCtnrAndBinAsync(BindCtnrAndBinDto input)
        {
            return await _agvTaskAppService.BindCtnrAndBinAsync(input);
        }
    }
}
