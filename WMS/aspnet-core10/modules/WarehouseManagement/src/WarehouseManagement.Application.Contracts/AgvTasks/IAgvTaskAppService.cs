using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Application.Dtos;
using Lion.AbpPro.Extension.Customs.Dtos;
using WarehouseManagement.AgvTasks.Dto;

namespace WarehouseManagement.AgvTasks
{
    public interface IAgvTaskAppService : IApplicationService
    {

        Task<AgvTaskDto> CreateAsync(CreateAgvTaskDto input);
        /// <summary>
        /// 中大立德定制AGV任务创建接口
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ResultAgvTaskDto> CreateAgvTaskInZdldAsync(CreateAgvTaskDto input);

        Task<PagedResultDto<AgvTaskDto>> GetPagingListAsync(PagingAgvTaskListInput input);

        Task<AgvTaskDto> UpdateAsync(UpdateAgvTaskDto input);

        Task DeleteAsync(IdIntInput input);

        //Task<AgvTaskDto> SetAsExecutingAsync(IdIntInput input);
        /// <summary>
        /// 创建AGV任务
        /// </summary>
        /// <param name="reqCode"></param>
        /// <returns></returns>
        Task CreateAgvTaskAsync(CreateAgvTaskDto input);
        /// <summary>
        /// 创建CTU任务
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ResultAgvTaskDto> CreateCTUTaskAsync(CreateCTUTaskDto input);
        /// <summary>
        /// 获取AGV任务状态
        /// </summary>
        /// <param name="reqCode"></param>
        /// <returns></returns>
        Task GetAgvTaskStatusAsync(CreateAgvTaskDto input);
        /// <summary>
        /// 获取AGV任务状态
        /// </summary>
        /// <param name="reqCode"></param>
        /// <returns></returns>
        Task<ResultAgvTaskDto> AgvCallbackAsync(AgvCallBackRequest input);
        /// <summary>
        /// CTU回调接口
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ResultAgvTaskDto> CtuCallbackAsync(AgvCallBackRequest input);
        

        /// <summary>
        /// 创建CTU入库任务
        /// </summary>
        /// <param name="boxCode"></param>
        /// <param name="startCellCode"></param>
        /// <returns></returns>
        Task CreateCTUStockInAsync(string boxCode, string startCellCode);
        /// <summary>
        /// 创建CTU出库任务
        /// </summary>
        /// <param name="boxCode"></param>
        /// <param name="endCellCode"></param>
        /// <returns></returns>
        Task CreateCTUStockOutAsync(string boxCode, string endCellCode);
        //Task CreateCTUStockInAsync(string boxCode);

        Task AssignCTUStockInAsync(string reqCode);

        Task ExcuteCTUStockInAsync(string reqCode);

        Task FinishCTUStockInAsync(IdIntInput input);
        /// <summary>
        /// 将任务设置为执行
        /// </summary>
        /// <param name="taskId"></param>
        /// <returns></returns>
        Task SetAsExecutingAsync(int taskId);
        /// <summary>
        /// 将任务设置为完成
        /// </summary>
        /// <returns></returns>
        Task SetAsCompletedAsync(int taskId);

        /// <summary>
        /// 将任务设置为取消
        /// </summary>
        /// <returns></returns>
        Task SetAsCancelAsync(int taskId , bool isSync);
        /// <summary>
        /// 获取AGV任务
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<AgvTaskDto> GetByTaskIdAsync(IdIntInput input);

        /// <summary>
        /// 获取AGV状态
        /// </summary>
        /// <param name="mapCode"></param>
        /// <returns></returns>
        Task<ResultAgvStatusDto> QueryAgvStatusAsync(string mapCode);

        /// <summary>
        /// 解绑和绑定料箱和仓位
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ResultAgvTaskDto> BindCtnrAndBinAsync(BindCtnrAndBinDto input);


    }
}
