using WarehouseManagement.AgvTasks.Dto;
using WarehouseManagement.Permissions;
using Lion.AbpPro.Extension.Customs.Dtos;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using WarehouseManagement.AgvTasks.Aggregates;
using Lion.AbpPro.Extension.System;
using System.Linq;
using WarehouseManagement.Goodss;
using WarehouseManagement.StorageBoxs;
using WarehouseManagement.Cells;
using System.Net.Http;
using Lion.AbpPro.Extension.Customs.Http;
using Serilog;
using Newtonsoft.Json;
using Volo.Abp.Uow;
using WarehouseManagement.StockTasks;
using Volo.Abp.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WarehouseManagement.StockTasks.Dto;
using WarehouseManagement.PreCallTasks;
using WarehouseManagement.PreCallTasks.Aggregates;

namespace WarehouseManagement.AgvTasks
{
    //[Authorize(WarehouseManagementPermissions.AgvTaskManagement.Default)]
    public class AgvTaskAppService : WarehouseManagementAppService,
         IAgvTaskAppService //implement the IAgvTaskAppService
    {
        //private readonly IRepository<AgvTask, Guid> _agvTaskRepository;
        /// <summary>
        ///  注意 为了快速直接注入仓库层 规范上是不允许的
        ///  这里注入仓储也只是为了查询分页
        ///  如果是其他的操作全部通过对应manger进行操作
        /// </summary>
        private readonly IAgvTaskRepository _agvTaskRepository;
        private readonly AgvTaskManager _agvTaskManagement;
        //private readonly TestRcsApiManager _rcsApiManager;
        private readonly RcsApiManager _rcsApiManager;
        private readonly CellManager _cellManager;
        private readonly StockTaskManager _stockTaskManager;
        private readonly ICellRepository _cellRepository;
        private readonly StorageBoxManager _storageBoxManager;
        private readonly PreCallTaskManager _preCallTaskManager;
        private readonly IPreCallTaskRepository _preCallTaskRepository;
        private readonly PreCallTaskGroundManager _preCallTaskGroundManager;
        private readonly IPreCallTaskGroundRepository _preCallTaskGroundRepository;
        private readonly IServiceProvider _sp;
        private readonly IStorageBoxRepository _storageBoxRepository;
        public AgvTaskAppService(IAgvTaskRepository agvTaskRepository, 
            AgvTaskManager agvTaskManagement,
            CellManager cellManager,
            StockTaskManager stockTaskManager,
            //TestRcsApiManager rcsApiManager,
            RcsApiManager rcsApiManager,
            ICellRepository cellRepository,
            StorageBoxManager storageBoxManager,
            PreCallTaskManager preCallTaskManager,
            IPreCallTaskRepository preCallTaskRepository,
            PreCallTaskGroundManager preCallTaskGroundManager,
            IPreCallTaskGroundRepository preCallTaskGroundRepository,
            IHost host,
            IStorageBoxRepository storageBoxRepository)
        {
            _agvTaskRepository = agvTaskRepository;
            _agvTaskManagement = agvTaskManagement;
            _rcsApiManager = rcsApiManager;
            _cellManager = cellManager;
            _stockTaskManager = stockTaskManager;
            _cellRepository = cellRepository;
            _storageBoxManager = storageBoxManager;
            _preCallTaskManager = preCallTaskManager;
            _preCallTaskRepository = preCallTaskRepository;
            _preCallTaskGroundManager = preCallTaskGroundManager;
            _preCallTaskGroundRepository = preCallTaskGroundRepository;
            _sp = host.Services;
            _storageBoxRepository = storageBoxRepository;
        }
        //[Authorize(WarehouseManagementPermissions.AgvTaskManagement.Create)]
        public async Task<AgvTaskDto> CreateAsync(CreateAgvTaskDto input)
        {
            var agvTask = await _agvTaskManagement.CreateAsync(input.ReqCode,input.ClientCode, input.TaskTyp, 
                input.WbCode,input.PodCode,input.MaterialLot);
            //AgvTask agvTask = new AgvTask(input.ClientCode, input.TaskTyp, input.WbCode);

            //List<string> strs = new List<string>();
            //strs.Add("123");
            //var response = _rcsApiManager.FindTaskSatusAsync("1234", strs);

            var response1 = await _rcsApiManager.CreateTaskAsync(input.ReqCode);
            return  base.ObjectMapper.Map<AgvTask, AgvTaskDto>(agvTask);
        }

        public async Task<ResultAgvTaskDto> CreateAgvTaskInZdldAsync(CreateAgvTaskDto input)
        {
            input.ReqCode = Guid.NewGuid().ToString("N");
            var response = await _rcsApiManager.CreateTaskAsync(input.ReqCode, input.TaskTyp, input.UserCallCodePath, null, null);
            if (response.Code == "1")
            {
                Log.Error("调用AGV创建任务失败:" + response.Message);
                throw new UserFriendlyException(message: response.Message);
            }
            else
            {
                //response.
            }
            return response;
        }
        public async Task<PagedResultDto<AgvTaskDto>> GetPagingListAsync(PagingAgvTaskListInput input)
        {

            //var result = new PagedResultDto<AgvTaskDto>();
            //var totalCount = await _agvTaskRepository.GetPagingCountAsync(input.Filter);
            //result.TotalCount = totalCount;
            //if (totalCount <= 0) return result;

            //var entities = await _agvTaskRepository.GetPagingListAsync(input.Filter, input.PageSize,
            //    input.SkipCount, false);
            //result.Items = ObjectMapper.Map<List<AgvTask>, List<AgvTaskDto>>(entities);

            //return result;

            //Get the IQueryable<Book> from the repository
            var queryable = await _agvTaskRepository.GetQueryableAsync();

            //Prepare a query to join books and authors
            var query = from agvTask in queryable
                        where agvTask.CreationTime >= input.StartCreationTime & agvTask.CreationTime <= input.EndCreationTime
                        //& agvTask.StockBarcode.Contains(input.Filter.IsNullOrEmpty() ? "" : input.Filter.Trim())
                        //& agvTask.ManageStatus.ToString().Contains(input.ManageStatus=="All"?"":input.ManageStatus)
                        //& (input.AgvTaskStatus == "All" ? 1==1 :agvTask.AgvTaskStatus == Enum.Parse<AgvTaskStatus>(input.AgvTaskStatus))
                        select new { agvTask};

            //Paging
            query = query
                //.OrderBy(NormalizeSorting(input.Sorting))
                .OrderByDescending(f => f.agvTask.Id)
                .Skip(input.SkipCount)
                .Take(1000);
            //.Take(input.MaxResultCount);

            //Execute the query and get a list
            var queryResult = await AsyncExecuter.ToListAsync(query);

            //Convert the query result to a list of BookDto objects
            var agvTaskDtos = queryResult.Select(x =>
            {
                var agvTaskDtos = ObjectMapper.Map<AgvTask, AgvTaskDto>(x.agvTask);
                //agvTaskDtos.StartCellCode = x.scell?.CellCode;
                //agvTaskDtos.EndCellCode = x.ecell?.CellCode;
                return agvTaskDtos;
            }).Take(input.PageSize).ToList();

            //Get the total count with another query
            //var totalCount = await _agvTaskDetailRepository.GetCountAsync();
            var totalCount = queryResult.Count() + input.SkipCount; ;

            return new PagedResultDto<AgvTaskDto>(
                totalCount,
                agvTaskDtos
            );
        }

    
        /// <summary>
        /// 更新用户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        //[Authorize(WarehouseManagementPermissions.AgvTaskManagement.Update)]
        public virtual async Task<AgvTaskDto> UpdateAsync(UpdateAgvTaskDto input)
        {
            var agvTask= await _agvTaskManagement.UpdateAsync(input.Id, input.ReqCode, 
                input.ClientCode, input.TaskTyp, input.WbCode, input.PodCode,input.MaterialLot);
            return base.ObjectMapper.Map<AgvTask, AgvTaskDto>(agvTask);
        }
        /// <summary>
        /// 删除用户
        /// </summary>
        //[Authorize(WarehouseManagementPermissions.AgvTaskManagement.Delete)]
        public virtual async Task DeleteAsync(IdIntInput input)
        {
            await _agvTaskManagement.DeleteAsync(input.Id);
            //await _agvTaskRepository.DeleteAsync(input.Id);
        }

        /// <summary>
        /// 创建AGV任务
        /// </summary>
        /// <param name="reqCode"></param>
        /// <returns></returns>
        public async Task CreateAgvTaskAsync(CreateAgvTaskDto input)
        {
            //var response1 = await _rcsApiManager.CreateTaskAsync(input.ReqCode,input.TaskTyp,input.UserCallCodePath);
        }

        public async Task<ResultAgvTaskDto> CreateCTUTaskAsync(CreateCTUTaskDto input)
        {
            Log.Information("MES开始调用CreateCTUTask，输入参数:");
            Log.Information("");
            string reqCode = Guid.NewGuid().ToString("N"); ;//请求码 不唯一
            string ctnrTyp = "";//容器类型
            //var taskTyp = CTUInTaskType;
            //string[] userCallCodePath = new string[2];
            //userCallCodePath[0] = startCell.CellName + "${05}";//按照仓位下达任务
            //userCallCodePath[1] = endCell.CellName + "${05}";//按照仓位下达任务
            //检查起始点是否存在
            Cell startCell =await _cellManager.GetByNameAsync(input.UserCallCodePath[0]);
            if (startCell == null)
            {
                Log.Error("WMS未查询到开始库位");
                return new ResultAgvTaskDto("99", "WMS未查询到开始库位", reqCode, "");
            }
            Cell endCell = await _cellManager.GetByNameAsync(input.UserCallCodePath[0]);
            if (endCell == null)
            {
                Log.Error("WMS未查询到结束库位");
                return new ResultAgvTaskDto("99", "WMS未查询到结束库位", reqCode, "");
            }
            //创建CTU任务
            var response = await _rcsApiManager.CreateCTUTaskAsync(reqCode, input.TaskTyp, ctnrTyp, input.UserCallCodePath,input.TaskCode, input.CtnrCode);
            
            if (response.Code != "0")
            {
                Log.Error("调用CTU接口创建任务失败");
                return response;//如果创建失败，则直接返回错误。
            }
            if (input.TaskTyp == "StockIn")
            {
                //创建入库任务
                await _agvTaskManagement.CreateCTUStockInAsync(input.CtnrCode,startCell,endCell,reqCode
                    ,input.TaskTyp,input.UserCallCodePath);
                //调用亮灯系统
            }
            if (input.TaskTyp == "StockOut")
            { 
                //创建出库
            }
                return response;
        }
        /// <summary>
        /// 获取AGV任务状态
        /// </summary>
        /// <param name="reqCode"></param>
        /// <returns></returns>
        public async Task GetAgvTaskStatusAsync(CreateAgvTaskDto input)
        {
            List<string> strs = new List<string>();
            strs.Add(input.ReqCode);
            var response = await _rcsApiManager.FindTaskSatusAsync(input.ReqCode, strs);
        }
        /// <summary>
        /// 获取AGV任务状态
        /// </summary>
        /// <param name="reqCode"></param>
        /// <returns></returns>
        [UnitOfWork]
        public async Task<ResultAgvTaskDto> AgvCallbackAsync(AgvCallBackRequest input)
        {
            Log.Information("Agv调度回调开始");
            Log.Information("AGV回调输入参数:" + JsonConvert.SerializeObject(input));
            if (input.Method == "taskStart")
            {
                //_agvTaskManagement.
                try
                {
                    await _agvTaskManagement.SetAsTaskStart(Convert.ToInt32(input.TaskCode));
                    return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
                }
                catch (Exception e)
                {
                    Log.Error($"回调错误{e.Message}");
                    return new ResultAgvTaskDto("1", e.Message, input.ReqCode, "");
                }

            }
            else if (input.Method == "cellOut")
            {
                try
                {
                    //设置库位为可用
                    await _agvTaskManagement.SetAsCellOut(Convert.ToInt32(input.TaskCode));
                    return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
                }
                catch (Exception e)
                {
                    Log.Error($"回调错误{e.Message}");
                    return new ResultAgvTaskDto("1", e.Message, input.ReqCode, "");
                }

            }
            else if (input.Method == "taskFinish")
            {
                try
                {

                    await _agvTaskManagement.SetAsCompletedAsync(Convert.ToInt32(input.TaskCode));

                    return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
                }
                catch (Exception e)
                {
                    Log.Error($"回调错误{e.Message}");
                    return new ResultAgvTaskDto("1", e.Message, input.ReqCode, "");
                }

            }
            else if (input.Method == "backTaskFinish")
            {


                    return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
                

            }
            else
            {
                return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
            }
        }


        /// <summary>
        /// CTU任务回调
        /// </summary>
        /// <param name="reqCode"></param>
        /// <returns></returns>
        [UnitOfWork]
        public async Task<ResultAgvTaskDto> CtuCallbackAsync(AgvCallBackRequest input)
        {
            Log.Information("Ctu调度回调开始");
            Log.Information("Ctu回调输入参数:" + JsonConvert.SerializeObject(input));
            if (input.Method == "taskStart")
            {
                try
                {
                   var agvTask =  await _agvTaskManagement.SetAsTaskStart(Convert.ToInt32(input.TaskCode));
                    //设置stockTask任务状态
                    await _stockTaskManager.SetAsStatusAsync(agvTask.StockTaskId, ManageStatus.CTUTaskStart);
                    return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
                }
                catch (Exception e)
                {
                    Log.Error($"回调错误{e.Message}");
                    return new ResultAgvTaskDto("1", e.Message, input.ReqCode, "");
                }

            }
            else if (input.Method == "cellOut")
            {
                try
                {
                    //设置库位为可用
                    var agvTask = await _agvTaskManagement.SetAsCellOut(Convert.ToInt32(input.TaskCode));
                    //设置stockTask任务状态
                    await _stockTaskManager.SetAsStatusAsync(agvTask.StockTaskId, ManageStatus.CTUCellOut);
                    return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
                }
                catch (Exception e)
                {
                    Log.Error($"回调错误{e.Message}");
                    return new ResultAgvTaskDto("1", e.Message, input.ReqCode, "");
                }

            }
            else if (input.Method == "taskFinish")
            {
                try
                {
                    //设置库位为可用
                    //var entity = await _agvTaskManagement.SetAsTaskCompletedAsync(input.TaskCode, input.StgBinCode);
                    var agvTask = await _agvTaskManagement.SetAsCompletedAsync(Convert.ToInt32(input.TaskCode));
                    await _stockTaskManager.SetAsCompletedAsync(agvTask.StockTaskId);
                    await _stockTaskManager.AssignDelayCTUStockOutAsync();
                    return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
                }
                catch (Exception e)
                {
                    Log.Error($"回调错误{e.Message}");
                    return new ResultAgvTaskDto("1", e.Message, input.ReqCode, "");

                }

            }
            //不用
            else if (input.Method == "taskFinishF001")
            {
                try
                {
                    //设置库位为可用
                    //var entity = await _agvTaskManagement.SetAsTaskCompletedAsync(input.TaskCode, input.StgBinCode);
                    var agvTask = await _agvTaskManagement.SetAsCompletedAsync(Convert.ToInt32(input.TaskCode));
                    await _stockTaskManager.SetAsCompletedAsync(agvTask.StockTaskId);

                    //更新容器类型为1   -任
                    await _agvTaskManagement.BindCtnrAndBinAsync(agvTask.EndPositionCode, agvTask.CtnrTyp, agvTask.BoxCode, "1", "0");
                    await _agvTaskManagement.BindCtnrAndBinAsync(agvTask.EndPositionCode,"1", agvTask.BoxCode, "1", "1");
                    //更新容器类型为1   -任

                    await _stockTaskManager.AssignDelayCTUStockOutAsync();
                    return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
                }
                catch (Exception e)
                {
                    Log.Error($"回调错误{e.Message}");
                    return new ResultAgvTaskDto("1", e.Message, input.ReqCode, "");

                }

            }


            else if (input.Method == "taskFinishF014")
            {
                try
                {
                    //设置库位为可用
                    //var entity = await _agvTaskManagement.SetAsTaskCompletedAsync(input.TaskCode, input.StgBinCode);
                    var agvTask = await _agvTaskManagement.SetAsCompletedAsync(Convert.ToInt32(input.TaskCode));
                    await _stockTaskManager.SetAsCompletedAsync(agvTask.StockTaskId);
                    //更新容器类型为1
                    await _agvTaskManagement.BindCtnrAndBinAsync(agvTask.EndPositionCode, agvTask.CtnrTyp, agvTask.BoxCode, "1", "0");
                    await _agvTaskManagement.BindCtnrAndBinAsync(agvTask.EndPositionCode, "1", agvTask.BoxCode, "1", "1");
                    await _stockTaskManager.AssignDelayCTUStockOutAsync();
                    return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
                }
                catch (Exception e)
                {
                    Log.Error($"回调错误{e.Message}");
                    return new ResultAgvTaskDto("1", e.Message, input.ReqCode, "");

                }

            }

            else if (input.Method == "outTaskFinish")
            {
                try
                {
                    //设置库位为可用
                    var agvTask = await _agvTaskManagement.SetAsCompletedAsync(Convert.ToInt32(input.TaskCode));
                    await _stockTaskManager.SetAsCompletedAsync(agvTask.StockTaskId);
                    //解绑仓位
                    await _agvTaskManagement.BindCtnrAndBinAsync(agvTask.EndPositionCode, agvTask.CtnrTyp, agvTask.BoxCode, "1", "0");
                    //设置库位状态
                    var cell = await _cellRepository.FindByNameAsync(agvTask.EndPositionCode);
                    if (cell == null)
                        throw new UserFriendlyException(message: "库位不存在");
                    cell.SetCellStatus(CellStatus.Nohave.ToString());
                    //更新料箱的库位状态
                    var box = await _storageBoxManager.UpdateStockCellAsync(agvTask.BoxCode, 0);
                    await _stockTaskManager.AssignDelayCTUStockOutAsync();
                    return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
                }
                catch (Exception e)
                {
                    Log.Error($"回调错误{e.Message}");
                    return new ResultAgvTaskDto("1", e.Message, input.ReqCode, "");

                }

            }
            //缓存-热翻斗-空箱-缓存  （空满交换）
            else if (input.Method == "RFDkmjhFinish")
            {
                try
                {
                    //设置库位为可用
                    var agvTask = await _agvTaskManagement.SetAsCompletedAsync(Convert.ToInt32(input.TaskCode));
                    await _stockTaskManager.SetAsCompletedAsync(agvTask.StockTaskId);
                    //解绑仓位
                    await _agvTaskManagement.BindCtnrAndBinAsync(agvTask.EndPositionCode, agvTask.CtnrTyp, agvTask.BoxCode, "1", "0");                   
                    //设置库位状态
                    var cell = await _cellRepository.FindByNameAsync(agvTask.EndPositionCode);
                    if (cell == null)
                        throw new UserFriendlyException(message: "库位不存在");
                    cell.SetCellStatus(CellStatus.Nohave.ToString());
                    //更新料箱的库位状态
                    var box = await _storageBoxManager.UpdateStockCellAsync(agvTask.BoxCode, 0);
                    
                    // 处理91-8-1库位的容器解绑和重新绑定
                    var sourceCell = await _cellRepository.FindByCodeAsync("91-8-1");
                    //新增获取91-8-1库位的库存信息
                    var sourceStorageBox = await _storageBoxRepository.FindByCellIdAsync(sourceCell.Id);
                    if (sourceCell != null)
                    {
                        // 查找绑定在91-8-1库位上的容器
                        var containerBox = await _storageBoxManager.GetByCellIdAsync(sourceCell.Id);
                        if (containerBox != null)
                        {
                            Log.Information($"找到91-8-1库位上的容器: {containerBox.StorageBoxBarcode}");
                            
                            // 先尝试绑定到92-3-2
                            var targetCell1 = await _cellRepository.FindByCodeAsync("92-3-2");
                            var Cell9242 = await _cellRepository.FindByCodeAsync("92-4-2");
                            Cell targetCell = null;
                            
                            if (targetCell1 != null && targetCell1.CellStatus == CellStatus.Nohave && targetCell1.RunStatus == CellRunStatus.Enable)
                            {
                                string ctnrTyp = string.IsNullOrEmpty(containerBox.CtnrTyp) ? "1" : containerBox.CtnrTyp;
                                targetCell = targetCell1;
                                Log.Information($"库位92-3-2可用，将绑定容器 {containerBox.StorageBoxBarcode}");
                                await _agvTaskManagement.BindCtnrAndBinAsync(Cell9242.CellName, ctnrTyp, agvTask.BoxCode, "1", "0");
                                await _agvTaskManagement.BindCtnrAndBinAsync(targetCell.CellName, ctnrTyp, sourceStorageBox.StorageBoxBarcode, "1", "1");
                            }
                            else
                            {
                                // 如果92-3-2不可用，检查92-4-2
                                var targetCell2 = await _cellRepository.FindByCodeAsync("92-4-2");
                                if (targetCell2 != null && targetCell2.CellStatus == CellStatus.Nohave && targetCell2.RunStatus == CellRunStatus.Enable)
                                {
                                    string ctnrTyp = string.IsNullOrEmpty(containerBox.CtnrTyp) ? "1" : containerBox.CtnrTyp;
                                    targetCell = targetCell2;
                                    Log.Information($"库位92-4-2可用，将绑定容器 {containerBox.StorageBoxBarcode}");
                                    await _agvTaskManagement.BindCtnrAndBinAsync(targetCell.CellName, ctnrTyp, agvTask.BoxCode, "1", "0");
                                    await _agvTaskManagement.BindCtnrAndBinAsync(targetCell.CellName, ctnrTyp, sourceStorageBox.StorageBoxBarcode, "1", "1");
                                }
                                else
                                {
                                    Log.Warning($"库位92-3-2和92-4-2都不可用，无法重新绑定容器 {containerBox.StorageBoxBarcode}");
                                }
                            }
                            
                            if (targetCell != null)
                            {
                                // 解绑91-8-1库位
                                string ctnrTyp = string.IsNullOrEmpty(containerBox.CtnrTyp) ? "1" : containerBox.CtnrTyp;
                                //await _agvTaskManagement.BindCtnrAndBinAsync(sourceCell.CellName, ctnrTyp, containerBox.StorageBoxBarcode, "1", "0");
                                sourceCell.SetCellStatus(CellStatus.Nohave.ToString());
                                await _cellRepository.UpdateAsync(sourceCell);
                                Log.Information($"已解绑91-8-1库位上的容器 {containerBox.StorageBoxBarcode}");

                                // 绑定到新库位
                                // await _agvTaskManagement.BindCtnrAndBinAsync(targetCell.CellName, ctnrTyp, containerBox.StorageBoxBarcode, "1", "1");
                                //新增解绑92-4-2库位，并重新绑定成正确的容器编号和类型
                               // await _agvTaskManagement.BindCtnrAndBinAsync(targetCell.CellName, ctnrTyp, agvTask.BoxCode, "1", "0");
                               // await _agvTaskManagement.BindCtnrAndBinAsync(targetCell.CellName, ctnrTyp, sourceStorageBox.StorageBoxBarcode, "1", "1");
                                await _storageBoxManager.UpdateStockCellAsync(containerBox.StorageBoxBarcode, targetCell.Id);
                                targetCell.SetCellStatus(CellStatus.Have.ToString());
                                await _cellRepository.UpdateAsync(targetCell);
                                Log.Information($"已将容器 {containerBox.StorageBoxBarcode} 绑定到库位 {targetCell.CellCode}");
                            }
                        }
                        else
                        {
                            Log.Information("91-8-1库位上没有容器，无需处理");
                        }
                    }
                    else
                    {
                        Log.Warning("库位91-8-1不存在");
                    }
                    
                    // 解锁91-8-1库位（如果被锁定）
                    var cell9181 = await _cellRepository.FindByCodeAsync("91-8-1");
                    if (cell9181 != null && cell9181.RunStatus == CellRunStatus.Selected)
                    {
                        await _cellManager.SetAsEnableAsync(cell9181.CellCode);
                        Log.Information($"RFDkmjhFinish: 已解锁91-8-1库位");
                    }
                    else if (cell9181 == null)
                    {
                        Log.Warning($"RFDkmjhFinish: 库位91-8-1不存在");
                    }
                    
                    // 解锁92-4-2库位（如果被锁定）
                    var cell9242 = await _cellRepository.FindByCodeAsync("92-4-2");
                    if (cell9242 != null && cell9242.RunStatus == CellRunStatus.Selected)
                    {
                        await _cellManager.SetAsEnableAsync(cell9242.CellCode);
                        Log.Information($"RFDkmjhFinish: 已解锁92-4-2库位");
                    }
                    else if (cell9242 == null)
                    {
                        Log.Warning($"RFDkmjhFinish: 库位92-4-2不存在");
                    }
                    
                    await _stockTaskManager.AssignDelayCTUStockOutAsync();
                    return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
                }
                catch (Exception e)
                {
                    Log.Error($"RFDkmjhFinish回调错误{e.Message}", e);
                    return new ResultAgvTaskDto("1", e.Message, input.ReqCode, "");

                }

            }
            //货架到热处理待转区
           /* else if (input.Method == "outTaskFinishDZ")
            {
                try
                {
                    //设置库位为可用
                    //var entity = await _agvTaskManagement.SetAsTaskCompletedAsync(input.TaskCode, input.StgBinCode);
                    var agvTask = await _agvTaskManagement.SetAsCompletedAsync(Convert.ToInt32(input.TaskCode));
                    await _stockTaskManager.SetAsCompletedAsync(agvTask.StockTaskId);
                    await _stockTaskManager.AssignDelayCTUStockOutAsync();
                    return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
                }
                catch (Exception e)
                {
                    Log.Error($"回调错误{e.Message}");
                    return new ResultAgvTaskDto("1", e.Message, input.ReqCode, "");

                }

            }*/
            //HCKMTransfer任务完成回调
            else if (input.Method == "HCkmjhFinish")
            {
                /*
任务完成：将 AgvTask 和 StockTask 设置为完成状态
92 - 3 - 2 容器处理：
检查 92 - 3 - 2 是否有容器
如果有，将其绑定到目标库位（ManageLaneWay，即仓位2）
更新 WMS 中的绑定关系
92 - 4 - 2 到 92 - 3 - 2 的换绑：
检查 92 - 4 - 2 是否有容器
如果有，执行换绑流程：
先调用 RCS 解绑 92 - 4 - 2 库位（IndBind = "0"）
更新 WMS 中 92 - 4 - 2 库位状态为无货
再调用 RCS 绑定 92 - 3 - 2 库位（IndBind = "1"）
更新 WMS 中容器绑定关系（从 92 - 4 - 2 换绑到 92 - 3 - 2）
更新 92 - 3 - 2 库位状态为有货
                */
                try
                {
                    //设置库位为可用
                    var agvTask = await _agvTaskManagement.SetAsCompletedAsync(Convert.ToInt32(input.TaskCode));
                    await _stockTaskManager.SetAsCompletedAsync(agvTask.StockTaskId);
                    
                    // 获取StockTask实体，检查任务类型
                    var entity = await _stockTaskManager.FindByIdAsync(agvTask.StockTaskId);
                    if (entity != null && entity.ManageTypeCode == ManageType.HCKMTransfer)
                    {
                        // 获取92-3-2库位上的料箱
                        var sourceCell = await _cellRepository.FindByCodeAsync("92-3-2");
                        if (sourceCell != null)
                        {
                            var containerBox = await _storageBoxManager.GetByCellIdAsync(sourceCell.Id);
                            if (containerBox != null)
                            {
                                Log.Information($"HCkmjhFinish: 找到92-3-2库位上的容器: {containerBox.StorageBoxBarcode}");
                                
                                // 使用ManageLaneWay字段作为目标库位编码
                                if (!string.IsNullOrEmpty(entity.ManageLaneWay))
                                {
                                    var targetCell = await _cellRepository.FindByCodeAsync(entity.ManageLaneWay);
                                    if (targetCell != null)
                                    {
                                        Log.Information($"HCkmjhFinish: 找到目标库位: {entity.ManageLaneWay}, 将绑定容器 {containerBox.StorageBoxBarcode}");
                                        
                                        // 解绑92-3-2库位
                                        string ctnrTyp = string.IsNullOrEmpty(containerBox.CtnrTyp) ? "1" : containerBox.CtnrTyp;
                                        //await _agvTaskManagement.BindCtnrAndBinAsync(sourceCell.CellName, ctnrTyp, containerBox.StorageBoxBarcode, "1", "0");
                                        sourceCell.SetCellStatus(CellStatus.Nohave.ToString());
                                        await _cellRepository.UpdateAsync(sourceCell);
                                        Log.Information($"HCkmjhFinish: 已解绑92-3-2库位上的容器 {containerBox.StorageBoxBarcode}");
                                        
                                        // 绑定到目标库位
                                        //await _agvTaskManagement.BindCtnrAndBinAsync(targetCell.CellName, ctnrTyp, containerBox.StorageBoxBarcode, "1", "1");
                                        await _storageBoxManager.UpdateStockCellAsync(containerBox.StorageBoxBarcode, targetCell.Id);
                                        targetCell.SetCellStatus(CellStatus.Have.ToString());
                                        await _cellRepository.UpdateAsync(targetCell);
                                        Log.Information($"HCkmjhFinish: 已将容器 {containerBox.StorageBoxBarcode} 绑定到库位 {targetCell.CellCode}");
                                        
                                        // 92-3-2的货物更新完成后，检查92-4-2是否有物料，如果有则更新到92-3-2位置
                                        // 因为92-3-2和92-4-2是输送线，92-3-2空了，92-4-2的容器会自动移动过来
                                        var sourceCell2 = await _cellRepository.FindByCodeAsync("92-4-2");
                                        if (sourceCell2 != null)
                                        {
                                            var containerBox2 = await _storageBoxManager.GetByCellIdAsync(sourceCell2.Id);
                                            if (containerBox2 != null)
                                            {
                                                Log.Information($"HCkmjhFinish: 找到92-4-2库位上的容器: {containerBox2.StorageBoxBarcode}，将移动到92-3-2位置");
                                                
                                                // 解绑92-4-2库位（先调用RCS解绑，再更新WMS）
                                                string ctnrTyp2 = string.IsNullOrEmpty(containerBox2.CtnrTyp) ? "1" : containerBox2.CtnrTyp;
                                                try
                                                {
                                                    // 调用RCS解绑92-4-2库位
                                                    await _agvTaskManagement.BindCtnrAndBinAsync(
                                                        sourceCell2.CellName, 
                                                        ctnrTyp2, 
                                                        containerBox2.StorageBoxBarcode, 
                                                        "1", 
                                                        "0"); // IndBind="0" 表示解绑
                                                    Log.Information($"HCkmjhFinish: RCS解绑92-4-2库位成功，容器: {containerBox2.StorageBoxBarcode}");
                                                }
                                                catch (Exception ex)
                                                {
                                                    Log.Error(ex, $"HCkmjhFinish: RCS解绑92-4-2库位失败，容器: {containerBox2.StorageBoxBarcode}，继续执行WMS换绑");
                                                    // 继续执行，不中断流程
                                                }
                                                
                                                // 更新WMS中92-4-2库位状态为无货
                                                sourceCell2.SetCellStatus(CellStatus.Nohave.ToString());
                                                await _cellRepository.UpdateAsync(sourceCell2);
                                                Log.Information($"HCkmjhFinish: 已更新WMS中92-4-2库位状态为无货，容器: {containerBox2.StorageBoxBarcode}");
                                                
                                                // 绑定到92-3-2库位（此时92-3-2已经是空的了）
                                                try
                                                {
                                                    // 调用RCS绑定92-3-2库位
                                                    await _agvTaskManagement.BindCtnrAndBinAsync(
                                                        sourceCell.CellName, 
                                                        ctnrTyp2, 
                                                        containerBox2.StorageBoxBarcode, 
                                                        "1", 
                                                        "1"); // IndBind="1" 表示绑定
                                                    Log.Information($"HCkmjhFinish: RCS绑定92-3-2库位成功，容器: {containerBox2.StorageBoxBarcode}");
                                                }
                                                catch (Exception ex)
                                                {
                                                    Log.Error(ex, $"HCkmjhFinish: RCS绑定92-3-2库位失败，容器: {containerBox2.StorageBoxBarcode}，继续执行WMS换绑");
                                                    // 继续执行，不中断流程
                                                }
                                                
                                                // 更新WMS中容器绑定关系：将容器从92-4-2换绑到92-3-2
                                                await _storageBoxManager.UpdateStockCellAsync(containerBox2.StorageBoxBarcode, sourceCell.Id);
                                                sourceCell.SetCellStatus(CellStatus.Have.ToString());
                                                await _cellRepository.UpdateAsync(sourceCell);
                                                Log.Information($"HCkmjhFinish: 已将容器 {containerBox2.StorageBoxBarcode} 从92-4-2换绑到92-3-2库位（WMS和RCS都已更新）");
                                            }
                                            else
                                            {
                                                Log.Information("HCkmjhFinish: 92-4-2库位上没有容器，无需处理");
                                            }
                                        }
                                        else
                                        {
                                            Log.Warning("HCkmjhFinish: 库位92-4-2不存在");
                                        }
                                    }
                                    else
                                    {
                                        Log.Warning($"HCkmjhFinish: 目标库位 {entity.ManageLaneWay} 不存在");
                                    }
                                }
                                else
                                {
                                    Log.Warning($"HCkmjhFinish: StockTask的ManageLaneWay字段为空，无法更新料箱位置");
                                }
                                
                                
                            }
                            else
                            {
                                Log.Information("HCkmjhFinish: 92-3-2库位上没有容器，无需处理");
                            }
                        }
                        else
                        {
                            Log.Warning("HCkmjhFinish: 库位92-3-2不存在");
                        }

                        // 根据StockTask中的料箱编号查询PreCallTask表中状态为执行中且容器编号一致的任务，设置为已完成
                        if (!string.IsNullOrWhiteSpace(entity.StockBarcode))
                        {
                            var executingPreCallTasks = await _preCallTaskRepository.GetListAsync(
                                predicate: x => x.TaskStatus == PreCallTaskStatus.Executing
                                    && x.ContainerCode == entity.StockBarcode,
                                includeDetails: false
                            );

                            if (executingPreCallTasks != null && executingPreCallTasks.Count > 0)
                            {
                                foreach (var preCallTask in executingPreCallTasks)
                                {
                                    try
                                    {
                                        await _preCallTaskManager.SetAsCompletedAsync(preCallTask.Id);
                                        Log.Information($"HCkmjhFinish: 已将PreCallTask Id:{preCallTask.Id} 设置为已完成，容器编号:{entity.StockBarcode}");
                                    }
                                    catch (Exception ex)
                                    {
                                        Log.Error(ex, $"HCkmjhFinish: 设置PreCallTask Id:{preCallTask.Id} 为已完成时出错，容器编号:{entity.StockBarcode}");
                                    }
                                }
                            }
                            else
                            {
                                Log.Debug($"HCkmjhFinish: 未找到状态为执行中且容器编号为 {entity.StockBarcode} 的PreCallTask");
                            }
                        }
                        // 解锁ManageLaneWay字段指定的库位（如果被锁定）
                        if (!string.IsNullOrEmpty(entity.ManageLaneWay))
                        {
                            var manageLaneWayCell = await _cellRepository.FindByCodeAsync(entity.ManageLaneWay);
                            if (manageLaneWayCell != null && manageLaneWayCell.RunStatus == CellRunStatus.Selected)
                            {
                                await _cellManager.SetAsEnableAsync(manageLaneWayCell.CellCode);
                                Log.Information($"HCkmjhFinish: 已解锁ManageLaneWay指定的库位: {entity.ManageLaneWay}");
                            }
                            else if (manageLaneWayCell == null)
                            {
                                Log.Warning($"HCkmjhFinish: ManageLaneWay指定的库位不存在: {entity.ManageLaneWay}");
                            }
                        }
                        
                        // 解锁92-3-2库位（如果被锁定）
                        var cell9232 = await _cellRepository.FindByCodeAsync("92-3-2");
                        if (cell9232 != null && cell9232.RunStatus == CellRunStatus.Selected)
                        {
                            await _cellManager.SetAsEnableAsync(cell9232.CellCode);
                            Log.Information($"HCkmjhFinish: 已解锁92-3-2库位");
                        }
                        else if (cell9232 == null)
                        {
                            Log.Warning($"HCkmjhFinish: 92-3-2库位不存在");
                        }
                    }
                    
                    await _stockTaskManager.AssignDelayCTUStockOutAsync();
                    return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
                }
                catch (Exception e)
                {
                    Log.Error($"HCkmjhFinish回调错误{e.Message}", e);
                    return new ResultAgvTaskDto("1", e.Message, input.ReqCode, "");

                }

            }

            else if (input.Method == "SSXtaskStart")
            {
                try
                {
                    var agvTask = await _agvTaskManagement.SetAsTaskStart(Convert.ToInt32(input.TaskCode));
                    //设置stockTask任务状态
                    await _stockTaskManager.SetAsStatusAsync(agvTask.StockTaskId, ManageStatus.CTUTaskStart);
                    return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
                }
                catch (Exception e)
                {
                    Log.Error($"回调错误{e.Message}");
                    return new ResultAgvTaskDto("1", e.Message, input.ReqCode, "");
                }

            }
            else if (input.Method == "SSXcellOut")
            {
                try
                {
                    //设置库位为可用
                    var agvTask = await _agvTaskManagement.SetAsCellOut(Convert.ToInt32(input.TaskCode));
                    //设置stockTask任务状态
                    await _stockTaskManager.SetAsStatusAsync(agvTask.StockTaskId, ManageStatus.CTUCellOut);
                    return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
                }
                catch (Exception e)
                {
                    Log.Error($"回调错误{e.Message}");
                    return new ResultAgvTaskDto("1", e.Message, input.ReqCode, "");
                }

            }
            else if (input.Method == "SSXtaskFinish")
            {
                try
                {
                    //设置库位为可用
                    //var entity = await _agvTaskManagement.SetAsTaskCompletedAsync(input.TaskCode, input.StgBinCode);
                    var agvTask = await _agvTaskManagement.SetAsCompletedAsync(Convert.ToInt32(input.TaskCode));
                    await _stockTaskManager.SetAsCompletedAsync(agvTask.StockTaskId);
                    await _stockTaskManager.AssignDelayCTUStockOutAsync();
                    return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
                }
                catch (Exception e)
                {
                    Log.Error($"回调错误{e.Message}");
                    return new ResultAgvTaskDto("1", e.Message, input.ReqCode, "");

                }

            }
            //新增任代码  先解绑3容器 类型  再绑定1的容器类型
            else if (input.Method == "SSXtaskFinishNEW")
            {
                try
                {
                    //设置库位为可用
                    //var entity = await _agvTaskManagement.SetAsTaskCompletedAsync(input.TaskCode, input.StgBinCode);
                    var agvTask = await _agvTaskManagement.SetAsCompletedAsync(Convert.ToInt32(input.TaskCode));
                    await _stockTaskManager.SetAsCompletedAsync(agvTask.StockTaskId);
                    await _stockTaskManager.AssignDelayCTUStockOutAsync();

                    //更新容器类型为1   -任
                    await _agvTaskManagement.BindCtnrAndBinAsync(agvTask.EndPositionCode, agvTask.CtnrTyp, agvTask.BoxCode, "1", "0");
                    await _agvTaskManagement.BindCtnrAndBinAsync(agvTask.EndPositionCode, "1", agvTask.BoxCode, "1", "1");
                    //更新容器类型为1   -任

                    return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
                }
                catch (Exception e)
                {
                    Log.Error($"回调错误{e.Message}");
                    return new ResultAgvTaskDto("1", e.Message, input.ReqCode, "");

                }

            }
            else if (input.Method == "SSXoutTaskFinish")
            {
                try
                {
                    //设置库位为可用
                    var agvTask = await _agvTaskManagement.SetAsCompletedAsync(Convert.ToInt32(input.TaskCode));
                    await _stockTaskManager.SetAsCompletedAsync(agvTask.StockTaskId);
                    //解绑仓位
                    await _agvTaskManagement.BindCtnrAndBinAsync(agvTask.EndPositionCode, agvTask.CtnrTyp, agvTask.BoxCode, "1", "0");
                    //设置库位状态
                    var cell = await _cellRepository.FindByNameAsync(agvTask.EndPositionCode);
                    if (cell == null)
                        throw new UserFriendlyException(message: "库位不存在");
                    cell.SetCellStatus(CellStatus.Nohave.ToString());
                    //更新料箱的库位状态
                    var box = await _storageBoxManager.UpdateStockCellAsync(agvTask.BoxCode, 0);
                    await _stockTaskManager.AssignDelayCTUStockOutAsync();
                    return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
                }
                catch (Exception e)
                {
                    Log.Error($"回调错误{e.Message}");
                    return new ResultAgvTaskDto("1", e.Message, input.ReqCode, "");

                }

            }
            else if (input.Method == "transferTaskFinish")
            {
                try
                {
                    Log.Information($"CTU移库任务完成回调开始, TaskCode:{input.TaskCode}");
                    
                    // 1. 完成AgvTask
                    var agvTask = await _agvTaskManagement.SetAsCompletedAsync(Convert.ToInt32(input.TaskCode));
                    Log.Information($"AgvTask已完成, AgvTaskId:{agvTask.Id}, BoxCode:{agvTask.BoxCode}");
                    
                    // 2. 获取起始和目标库位
                    var startCell = await _cellRepository.FindByNameAsync(agvTask.StartPositionCode);
                    var endCell = await _cellRepository.FindByNameAsync(agvTask.EndPositionCode);
                    
                    if (startCell == null)
                        throw new UserFriendlyException(message: $"起始库位{agvTask.StartPositionCode}不存在");
                    if (endCell == null)
                        throw new UserFriendlyException(message: $"目标库位{agvTask.EndPositionCode}不存在");
                    
                    // 3. 换绑容器到新库位
                    var box = await _storageBoxManager.UpdateStockCellAsync(agvTask.BoxCode, endCell.Id);
                    Log.Information($"容器已换绑, BoxCode:{agvTask.BoxCode}, 从{startCell.CellName}到{endCell.CellName}");
                    
                    // 4. 更新库位状态：起始库位设为无货，并解锁
                    startCell.SetCellStatus(CellStatus.Nohave.ToString());
                    await _cellRepository.UpdateAsync(startCell);
                    await _cellManager.SetAsEnableAsync(startCell.CellCode);
                    Log.Information($"起始库位已设为无货并解锁, CellName:{startCell.CellName}");
                    
                    // 5. 更新库位状态：目标库位设为有货，并解锁
                    endCell.SetCellStatus(CellStatus.Have.ToString());
                    await _cellRepository.UpdateAsync(endCell);
                    await _cellManager.SetAsEnableAsync(endCell.CellCode);
                    Log.Information($"目标库位已设为有货并解锁, CellName:{endCell.CellName}");
                    
                    // 6. 完成StockTask
                    await _stockTaskManager.SetAsCompletedAsync(agvTask.StockTaskId);
                    Log.Information($"StockTask已完成, StockTaskId:{agvTask.StockTaskId}");
                    
                    // 7. 处理PreCallTask任务完成（学习HCkmjhFinish的逻辑）
                    var entity = await _stockTaskManager.FindByIdAsync(agvTask.StockTaskId);
                    if (entity != null && !string.IsNullOrWhiteSpace(entity.StockBarcode))
                    {
                        // 根据StockTask中的料箱编号查询PreCallTask表中状态为执行中且容器编号一致的任务，设置为已完成
                        var executingPreCallTasks = await _preCallTaskRepository.GetListAsync(
                            predicate: x => x.TaskStatus == PreCallTaskStatus.Executing
                                && x.ContainerCode == entity.StockBarcode,
                            includeDetails: false
                        );

                        if (executingPreCallTasks != null && executingPreCallTasks.Count > 0)
                        {
                            foreach (var preCallTask in executingPreCallTasks)
                            {
                                try
                                {
                                    await _preCallTaskManager.SetAsCompletedAsync(preCallTask.Id);
                                    Log.Information($"transferTaskFinish: 已将PreCallTask Id:{preCallTask.Id} 设置为已完成，容器编号:{entity.StockBarcode}");
                                }
                                catch (Exception ex)
                                {
                                    Log.Error(ex, $"transferTaskFinish: 设置PreCallTask Id:{preCallTask.Id} 为已完成时出错，容器编号:{entity.StockBarcode}");
                                }
                            }
                        }
                        else
                        {
                            Log.Debug($"transferTaskFinish: 未找到状态为执行中且容器编号为 {entity.StockBarcode} 的PreCallTask");
                        }

                        // 8. 地面 precalltaskground：执行中且容器一致 → 已完成（与 PreCallTask 对称）
                        var executingGroundTasks = await _preCallTaskGroundRepository.GetListAsync(
                            predicate: x => x.TaskStatus == PreCallTaskStatus.Executing
                                && x.ContainerCode == entity.StockBarcode,
                            includeDetails: false
                        );

                        if (executingGroundTasks != null && executingGroundTasks.Count > 0)
                        {
                            foreach (var groundTask in executingGroundTasks)
                            {
                                try
                                {
                                    await _preCallTaskGroundManager.SetAsCompletedAsync(groundTask.Id);
                                    Log.Information($"transferTaskFinish: 已将 PreCallTaskGround Id:{groundTask.Id} 设置为已完成，容器编号:{entity.StockBarcode}");
                                }
                                catch (Exception ex)
                                {
                                    Log.Error(ex, $"transferTaskFinish: 设置 PreCallTaskGround Id:{groundTask.Id} 为已完成时出错，容器编号:{entity.StockBarcode}");
                                }
                            }
                        }
                        else
                        {
                            Log.Debug($"transferTaskFinish: 未找到状态为执行中且容器编号为 {entity.StockBarcode} 的 PreCallTaskGround");
                        }
                    }
                    
                    Log.Information($"CTU移库任务完成回调结束, BoxCode:{agvTask.BoxCode}");
                    return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
                }
                catch (Exception e)
                {
                    Log.Error($"移库回调错误: {e.Message}", e);
                    return new ResultAgvTaskDto("1", e.Message, input.ReqCode, "");
                }
            }
      
            else if (input.Method == "kxtohcFinish")
            {
                try
                {
                    Log.Information($"F015任务完成回调开始, TaskCode:{input.TaskCode}");
                    
                    // 1. 完成AgvTask和StockTask（与taskFinish类似）
                    var agvTask = await _agvTaskManagement.SetAsCompletedAsync(Convert.ToInt32(input.TaskCode));
                    await _stockTaskManager.SetAsCompletedAsync(agvTask.StockTaskId);
                    
                    Log.Information($"F015任务完成, AgvTaskId:{agvTask.Id}, BoxCode:{agvTask.BoxCode}, EndPosition:{agvTask.EndPositionCode}");
                    
                    // 2. 开启线程，根据92-3-2和92-4-2的可用性决定绑定位置并下发缓存线空箱入仓库任务
                    var boxCode = agvTask.BoxCode; // 保存料箱编码，避免闭包问题
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            // 先延迟一下，确保主请求完成
                            Log.Information($"[后台线程] F015任务完成，准备检查92-3-2和92-4-2库位状态, BoxCode:{boxCode}");
                            await Task.Delay(500);
                            
                            using (var scope = _sp.CreateScope())
                            {
                                var cellRepository = scope.ServiceProvider.GetRequiredService<ICellRepository>();
                                var storageBoxManager = scope.ServiceProvider.GetRequiredService<StorageBoxManager>();
                                var cellManager = scope.ServiceProvider.GetRequiredService<CellManager>();
                                var agvTaskManager = scope.ServiceProvider.GetRequiredService<AgvTaskManager>();
                                
                                // 获取容器信息（用于RCS绑定）
                                var storageBox = await storageBoxManager.GetByBoxCodeAsync(boxCode);
                                string ctnrTyp = "1"; // 默认容器类型为1
                                if (storageBox != null && !string.IsNullOrEmpty(storageBox.CtnrTyp))
                                {
                                    ctnrTyp = storageBox.CtnrTyp;
                                }
                                
                                // 检查92-3-2库位是否可用（优先使用）
                                var cell9232 = await cellRepository.FindByCodeAsync("92-3-2");
                                Cell targetCell = null;
                                string startCellCode = null;
                                
                                if (cell9232 != null && cell9232.RunStatus == CellRunStatus.Enable && cell9232.CellStatus == CellStatus.Nohave)
                                {
                                    // 92-3-2可用，优先使用92-3-2
                                    targetCell = cell9232;
                                    startCellCode = "92-3-2";
                                    Log.Information($"[后台线程] 92-3-2库位可用，将绑定容器到92-3-2, BoxCode:{boxCode}");
                                    
                                    // 解绑92-4-2库位（RCS + WMS）
                                    var oldCell = await cellRepository.FindByCodeAsync("92-4-2");
                                    if (oldCell != null)
                                    {
                                        // 解绑92-4-2库位（RCS）
                                        try
                                        {
                                            await agvTaskManager.BindCtnrAndBinAsync(oldCell.CellName, ctnrTyp, boxCode, "1", "0");
                                            Log.Information($"[后台线程] RCS解绑92-4-2库位成功, BoxCode:{boxCode}");
                                        }
                                        catch (Exception ex)
                                        {
                                            Log.Warning($"[后台线程] RCS解绑92-4-2库位失败: {ex.Message}，继续执行, BoxCode:{boxCode}");
                                        }
                                        
                                        await cellManager.SetAsStockOutAsync(oldCell.Id);
                                        Log.Information($"[后台线程] 92-4-2库位已设置为无货, BoxCode:{boxCode}");
                                    }
                                }
                                else
                                {
                                    // 92-3-2不可用，使用92-4-2
                                    var cell9242 = await cellRepository.FindByCodeAsync("92-4-2");
                                    if (cell9242 != null && cell9242.RunStatus == CellRunStatus.Enable)
                                    {
                                        targetCell = cell9242;
                                        startCellCode = "92-4-2";
                                        Log.Information($"[后台线程] 92-3-2库位不可用（RunStatus:{cell9232?.RunStatus}, CellStatus:{cell9232?.CellStatus}），将绑定容器到92-4-2, BoxCode:{boxCode}");
                                    }
                                    else
                                    {
                                        Log.Error($"[后台线程] 92-3-2和92-4-2都不可用，无法绑定容器, BoxCode:{boxCode}");
                                        return; // 无法绑定，退出
                                    }
                                }
                                
                                if (targetCell != null && !string.IsNullOrEmpty(startCellCode))
                                {
                                    // 绑定容器到目标库位（WMS）
                                    await storageBoxManager.UpdateStockCellAsync(boxCode, targetCell.Id);
                                    
                                    // 绑定目标库位（RCS）
                                    try
                                    {
                                        await agvTaskManager.BindCtnrAndBinAsync(targetCell.CellName, ctnrTyp, boxCode, "1", "1");
                                        Log.Information($"[后台线程] RCS绑定{startCellCode}库位成功, BoxCode:{boxCode}");
                                    }
                                    catch (Exception ex)
                                    {
                                        Log.Warning($"[后台线程] RCS绑定{startCellCode}库位失败: {ex.Message}，继续执行, BoxCode:{boxCode}");
                                    }
                                    
                                    // 更新目标库位状态为有货
                                    targetCell.SetCellStatus(CellStatus.Have.ToString());
                                    await cellRepository.UpdateAsync(targetCell);
                                    
                                    Log.Information($"[后台线程] 容器已绑定到{startCellCode}库位（WMS和RCS都已更新）, BoxCode:{boxCode}, CellId:{targetCell.Id}");
                                    
                                    // 创建缓存线空箱入仓库任务
                                    using (var taskScope = _sp.CreateScope())
                                    {
                                        var stockTaskAppService = taskScope.ServiceProvider.GetRequiredService<IStockTaskAppService>();
                                        
                                        var createTaskInput = new CreateStockTaskDto
                                        {
                                            StockBarcode = boxCode,
                                            StartCellCode = startCellCode,
                                            EndCellId = 0, // 由系统自动分配
                                        };
                                        
                                        Log.Information($"[后台线程] 正在创建缓存线空箱入仓库任务, BoxCode:{boxCode}, StartCellCode:{startCellCode}");
                                        var newStockTask = await stockTaskAppService.CreateCacheLineEmptyBoxInAsync(createTaskInput);
                                        Log.Information($"[后台线程] 缓存线空箱入仓库任务已成功下发! StockTaskId:{newStockTask.Id}, BoxCode:{boxCode}, StartCellCode:{startCellCode}");
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Error($"[后台线程] 处理F015任务完成并绑定容器时发生严重错误, BoxCode:{boxCode}, Error:{ex.Message}", ex);
                        }
                    });
                    
                    return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
                }
                catch (Exception e)
                {
                    Log.Error($"kxtohcFinish回调错误:{e.Message}", e);
                    return new ResultAgvTaskDto("1", e.Message, input.ReqCode, "");
                }
            }
            else if (input.Method == "taskCancel")
            {
                try
                {
                    var agvTask = await _agvTaskManagement.SetAsCancelAsync(Convert.ToInt32(input.TaskCode),true);
                    await _stockTaskManager.SetAsCancelAsync(agvTask.StockTaskId);
                    
                    // 如果是HCKMTransfer任务取消，需要解锁相关库位
                    var entity = await _stockTaskManager.FindByIdAsync(agvTask.StockTaskId);
                    if (entity != null && entity.ManageTypeCode == ManageType.HCKMTransfer)
                    {
                        Log.Information($"taskCancel: HCKMTransfer任务取消，开始解锁相关库位");
                        
                        // 解锁ManageLaneWay字段指定的库位（如果被锁定）
                        if (!string.IsNullOrEmpty(entity.ManageLaneWay))
                        {
                            var manageLaneWayCell = await _cellRepository.FindByCodeAsync(entity.ManageLaneWay);
                            if (manageLaneWayCell != null && manageLaneWayCell.RunStatus == CellRunStatus.Selected)
                            {
                                await _cellManager.SetAsEnableAsync(manageLaneWayCell.CellCode);
                                Log.Information($"taskCancel: 已解锁ManageLaneWay指定的库位: {entity.ManageLaneWay}");
                            }
                            else if (manageLaneWayCell == null)
                            {
                                Log.Warning($"taskCancel: ManageLaneWay指定的库位不存在: {entity.ManageLaneWay}");
                            }
                        }
                        
                        // 解锁92-3-2库位（如果被锁定）
                        var cell9232 = await _cellRepository.FindByCodeAsync("92-3-2");
                        if (cell9232 != null && cell9232.RunStatus == CellRunStatus.Selected)
                        {
                            await _cellManager.SetAsEnableAsync(cell9232.CellCode);
                            Log.Information($"taskCancel: 已解锁92-3-2库位");
                        }
                        else if (cell9232 == null)
                        {
                            Log.Warning($"taskCancel: 92-3-2库位不存在");
                        }
                    }
                    
                    return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
                }
                catch (Exception e)
                {
                    Log.Error($"回调错误{e.Message}");
                    return new ResultAgvTaskDto("1", e.Message, input.ReqCode, "");
                }
            }
            else
            {
                return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
            }
        }
        public async Task CreateCTUStockInAsync(string boxCode, string startCellCode)
        {
            await _agvTaskManagement.CreateCTUStockInAsync(boxCode, startCellCode);
        }
        public async Task CreateCTUStockOutAsync(string boxCode, string endCellCode)
        {
            await _agvTaskManagement.CreateCTUStockOutAsync(boxCode, endCellCode);
        }
        //public async Task CreateCTUStockInAsync(string boxCode)
        //{
        //     await _agvTaskManagement.CreateCTUStockInAsync(boxCode);
        //}

        public async Task FinishCTUStockInAsync(IdIntInput input)
        {
            await _agvTaskManagement.FinishCTUStockInAsync(input.Id);
        }

        public async Task AssignCTUStockInAsync(string reqCode)
        {
            await _agvTaskManagement.AssignCTUStockInAsync(reqCode);
        }

        public async Task ExcuteCTUStockInAsync(string reqCode)
        {
            await _agvTaskManagement.ExcuteCTUStockInAsync(reqCode);
        }
        public async Task SetAsCompletedAsync(int taskId)
        {
            await _agvTaskManagement.SetAsCompletedAsync(taskId);
        }
        public async Task SetAsCancelAsync(int taskId , bool isSync)
        {
            await _agvTaskManagement.SetAsCancelAsync(taskId,isSync);
        }
        public async Task<AgvTaskDto> GetByTaskIdAsync(IdIntInput input)
        {
            try
            {
                var agvTask = await _agvTaskRepository.GetAsync(f => f.StockTaskId == input.Id);
                return base.ObjectMapper.Map<AgvTask, AgvTaskDto>(agvTask);
            }
            catch (Exception)
            {

                throw new UserFriendlyException(message: "AGV任务不存在"); ;
            }

        }
        public async Task SetAsExecutingAsync(int taskId)
        {
            await _agvTaskManagement.SetAsExecutingAsync(taskId);
        }
        [AllowAnonymous]
        public async Task<ResultAgvStatusDto> QueryAgvStatusAsync(string mapCode)
        {
            string reqCode = Guid.NewGuid().ToString("N");
            return await _rcsApiManager.QueryAgvStatusAsync(reqCode, mapCode);
        }
        public async Task<ResultAgvTaskDto> BindCtnrAndBinAsync(BindCtnrAndBinDto input)
        {
            return await _rcsApiManager.BindCtnrAndBinAsync(input.ReqCode, input.StgBinCode, input.CtnrTyp, input.CtnrCode, input.CtnrNum, input.IndBind);
        }

    }
}
