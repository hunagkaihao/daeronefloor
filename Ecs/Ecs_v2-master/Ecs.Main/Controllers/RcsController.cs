using Ecs.Domain.DaerSsx.Models;
using Ecs.Main.Dto;
using Ecs.Main.Services;
using Ecs.EfCore.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Ecs.BgJob;

namespace Ecs.Main.Controllers
{
    [Route("Ecs/Rcs")]
    [ApiController]
    public class RcsController : ControllerBase
    {
        private readonly RcsService _rcsService;
        private readonly EcsDbContext _dbContext;

        public RcsController(RcsService rcsService, EcsDbContext dbContext)
        {
            _rcsService = rcsService;
            _dbContext = dbContext;
        }

        /// <summary>
        /// 更新库位状态
        /// </summary>
        /// <param name="locationCode">库位编号</param>
        /// <param name="status">状态：Have=有货，NoHave=空闲</param>
        private async Task UpdateLocationStatusAsync(string locationCode, string status)
        {
            try
            {
                var location = await _dbContext.StockLocations
                    .FirstOrDefaultAsync(l => l.LocationCode == locationCode);
                
                if (location != null)
                {
                    location.LocationStatus = status;
                    location.UpdatedAt = DateTime.UtcNow;
                    await _dbContext.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                // 记录错误但不影响主流程
                Console.WriteLine($"更新库位状态失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 创建CTU任务-空满交换
        /// </summary>
        /// <param name="request">任务请求</param>
        /// <returns></returns>
        [HttpPost("CreateCTUTask")]
        public async Task<ResultAgvTaskDto> CreateCTUTaskAsync([FromBody] CreateCTUTaskDto request)
        {
            // 生成请求编号
            string reqCode = Guid.NewGuid().ToString("N");
            string ctnrTyp = "3"; // 容器类型默认为3
            
            return await _rcsService.CreateCTUTaskAsync(reqCode, request.TaskTyp, ctnrTyp, request.UserCallCodePath, request.TaskCode, request.CtnrCode);
        }

        /// <summary>
        /// 解绑和绑定料箱和仓位
        /// </summary>
        /// <param name="request">绑定/解绑请求</param>
        /// <returns></returns>
        [HttpPost("BindCtnrAndBin")]
        public async Task<ResultAgvTaskDto> BindCtnrAndBinAsync([FromBody] BindCtnrAndBinDto request)
        {
            return await _rcsService.BindCtnrAndBinAsync(request);
        }

        /// <summary>
        /// 取消 RCS 任务（转发至 CMSServer/rcms/services/rest/hikRpcService/cancelTask）；
        /// RCS 返回成功时同步删除本系统 LocationTasks 中 TaskCode 相同的记录。
        /// 若任务仍处于「待下发」（尚未进入 RCS），则本地直接删除并复位起点，不再调用 RCS。
        /// </summary>
        /// <param name="request">TaskCode 为 RCS 侧任务单号（本系统常为 AGV 任务主键 Id 字符串）</param>
        [HttpPost("CancelTask")]
        public async Task<ResultAgvTaskDto> CancelTaskAsync([FromBody] CancelRcsTaskRequestDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.TaskCode))
            {
                return new ResultAgvTaskDto("1", "TaskCode 不能为空", string.Empty, string.Empty);
            }

            string taskCode = request.TaskCode.Trim();

            // 待下发任务尚未进入 RCS，本地删除并复位起点即可
            var localTask = await _dbContext.LocationTasks
                .FirstOrDefaultAsync(t => t.TaskCode == taskCode);
            if (localTask != null && localTask.TaskStatus == "待下发")
            {
                string sourceCode = localTask.PointA ?? string.Empty;
                // AGV 任务硬删除
                //_dbContext.LocationTasks.Remove(localTask);

                // AGV 任务软删除
                localTask.TaskStatus = "已取消";
                localTask.UpdatedAt = DateTime.UtcNow;

                // 更新点位状态
                if (!string.IsNullOrEmpty(sourceCode))
                {
                    var source = await _dbContext.StockLocations
                        .FirstOrDefaultAsync(l => l.LocationCode == sourceCode);
                    if (source != null)
                    {
                        source.RunStatus = "enable";
                        source.LocationStatus = "NoHave";
                        source.UpdatedAt = DateTime.UtcNow;
                    }
                }

                await _dbContext.SaveChangesAsync();
                Console.WriteLine($"待下发任务本地取消: {taskCode}, 起点 {sourceCode} 已复位");
                return new ResultAgvTaskDto("0", "待下发任务已取消", string.Empty, string.Empty);
            }

            string reqCode = Guid.NewGuid().ToString("N");
            var result = await _rcsService.CancelTaskAsync(reqCode, taskCode);

            if (result.Code == "0")
            {
                await DeleteLocationTaskIfExistsAsync(taskCode);
            }

            return result;
        }

        /// <summary>
        /// 创建滑道/巷道搬运任务（只写库为「待下发」，不立即调用 RCS）。
        /// 校验规则：
        ///  1) 库位存在且 RunStatus=enable；
        ///  2) LocationStatus 必须为 Have（已确认有货）；
        ///  3) 巷道内层库位要求其所有外侧库位 LocationStatus=NoHave（顺序校验，只看货位状态）；
        ///  4) 同一库位不允许存在「待下发/执行中」的在途任务。
        /// 目标点位默认取配置 SSXXCode（双层线下层入口），也可由请求指定 Destination。
        /// 实际下发由后台任务 SlideTaskDispatchJob 按创建时间 FIFO 完成。
        /// </summary>
        [HttpPost("CreateTask")]
        public async Task<ResultDto> CreateSlideTaskAsync([FromBody] CreateSlideTaskRequestDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.LocationCode))
            {
                return new ResultDto { success = false, message = "LocationCode 不能为空" };
            }

            var code = request.LocationCode.Trim();
            var location = await _dbContext.StockLocations
                .FirstOrDefaultAsync(l => l.LocationCode == code);
            if (location == null)
            {
                return new ResultDto { success = false, message = $"未找到库位: {code}" };
            }
            if (location.RunStatus != "enable")
            {
                return new ResultDto { success = false, message = $"库位 {code} 为搬运状态，无法创建任务" };
            }
            if (location.LocationStatus != "Have")
            {
                return new ResultDto { success = false, message = $"库位 {code} 尚未确认有货，请先点击「确认有货」" };
            }

            var outerCodes = SlideLaneConfig.GetOuterCodes(code);
            if (outerCodes.Count > 0)
            {
                var blocked = await _dbContext.StockLocations
                    .Where(l => outerCodes.Contains(l.LocationCode) && l.LocationStatus == "Have" && l.RunStatus == "enable")
                    .Select(l => l.LocationCode)
                    .ToListAsync();
                if (blocked.Count > 0)
                {
                    return new ResultDto { success = false, message = $"外层库位 {string.Join("、", blocked)} 仍有货，无法创建巷道内任务" };
                }
            }

            bool exists = await _dbContext.LocationTasks
                .AnyAsync(t => t.PointA == code && (t.TaskStatus == "待下发" || t.TaskStatus == "执行中"));
            if (exists)
            {
                return new ResultDto { success = false, message = $"库位 {code} 已有在途任务，请勿重复创建" };
            }

            string destination = string.IsNullOrWhiteSpace(request.Destination)
                ? Shared.Config.Settings.ConfigData.SSXXCode
                : request.Destination.Trim();

            var task = new LocationTask
            {
                TaskCode = Guid.NewGuid().ToString("N"),
                PointA = code,
                PointD = destination,
                TaskStatus = "待下发",
                CreatedAt = DateTime.UtcNow
            };
            _dbContext.LocationTasks.Add(task);

            // 任务已创建，起点立即置为 select（搬运），界面刷新即生效
            location.RunStatus = "select";
            location.UpdatedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();

            return new ResultDto { success = true, message = $"任务已创建（{task.TaskCode}），等待后台下发 RCS" };
        }

        /// <summary>
        /// 一键下发：按 外→内 顺序为整条巷道（滑道3/4）中已启用且无在途任务的点位批量创建待下发任务；
        /// 先将对应库位置为有货(Have)再创建，跳过未启用或有在途任务的点位。
        /// 不校验「外层无货」顺序（由后台按创建顺序 FIFO 逐个下发保证外层先清空再发内层）。
        /// 实际下发 RCS 前由 SlideTaskDispatchJob 等待称重位（输送线头下层）无物料。
        /// </summary>
        [HttpPost("CreateBatchTasks")]
        public async Task<ResultDto> CreateBatchTasksAsync([FromBody] CreateBatchSlideTaskRequestDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Lane))
            {
                return new ResultDto { success = false, message = "Lane 不能为空（3=滑道3，4=滑道4）" };
            }

            string[] laneCodes = request.Lane.Trim().ToUpperInvariant() switch
            {
                "3" or "LANE3" => SlideLaneConfig.Lane3Codes,
                "4" or "LANE4" => SlideLaneConfig.Lane4Codes,
                _ => Array.Empty<string>()
            };
            if (laneCodes.Length == 0)
            {
                return new ResultDto { success = false, message = $"未知滑道: {request.Lane}" };
            }

            var now = DateTime.UtcNow;
            var created = new List<string>();
            var skipped = new List<string>();

            foreach (var code in laneCodes)
            {
                var location = await _dbContext.StockLocations
                    .FirstOrDefaultAsync(l => l.LocationCode == code);
                if (location == null)
                {
                    skipped.Add($"{code}(不存在)");
                    continue;
                }
                if (location.RunStatus == "disable" || location.RunStatus == "Disable")
                {
                    skipped.Add($"{code}(未启用)");
                    continue;
                }
                if (location.LocationStatus != "Have")
                {
                    location.LocationStatus = "Have";
                }

                bool exists = await _dbContext.LocationTasks
                    .AnyAsync(t => t.PointA == code && (t.TaskStatus == "待下发" || t.TaskStatus == "执行中"));
                if (exists)
                {
                    skipped.Add($"{code}(已有在途任务)");
                    continue;
                }

                _dbContext.LocationTasks.Add(new LocationTask
                {
                    TaskCode = Guid.NewGuid().ToString("N"),
                    PointA = code,
                    PointD = Shared.Config.Settings.ConfigData.SSXXCode,
                    TaskStatus = "待下发",
                    CreatedAt = now
                });
                location.RunStatus = "select";
                location.UpdatedAt = now;
                created.Add(code);
            }

            await _dbContext.SaveChangesAsync();

            string message = created.Count > 0
                ? $"已创建 {created.Count} 个任务（由外到内）：{string.Join("、", created)}"
                : "未创建任务";
            if (skipped.Count > 0)
            {
                message += $"；跳过：{string.Join("、", skipped)}";
            }

            return new ResultDto { success = created.Count > 0, message = message };
        }

        /// <summary>
        /// RCS 取消成功后删除本地任务记录（与 TaskCode 一致），并将起点库位复位为 enable
        /// </summary>
        private async Task DeleteLocationTaskIfExistsAsync(string taskCode)
        {
            try
            {
                var task = await _dbContext.LocationTasks
                    .FirstOrDefaultAsync(t => t.TaskCode == taskCode);
                if (task == null)
                {
                    return;
                }

                string sourceCode = task.PointA ?? string.Empty;
                // 原硬取消本地 AGV 任务数据
                //_dbContext.LocationTasks.Remove(task);

                task.TaskStatus = "已取消";
                task.UpdatedAt = DateTime.UtcNow;

                if (!string.IsNullOrEmpty(sourceCode))
                {
                    var source = await _dbContext.StockLocations
                        .FirstOrDefaultAsync(l => l.LocationCode == sourceCode);
                    if (source != null)
                    {
                        source.RunStatus = "enable";
                        source.LocationStatus = "NoHave";
                        source.UpdatedAt = DateTime.UtcNow;
                    }
                }

                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"RCS 取消成功但删除 LocationTask 失败 TaskCode={taskCode}: {ex.Message}");
            }
        }

        /// <summary>
        /// HdOneCode 绑定/解绑接口
        /// </summary>
        /// <param name="indBind">1=绑定，0=解绑</param>
        /// <returns></returns>
        [HttpPost("BindHdOne")]
        public async Task<ResultAgvTaskDto> BindHdOneAsync([FromBody] int indBind)
        {
            string reqCode = Guid.NewGuid().ToString("N");
            string containerType = "3";
            string containerNum = null;
            string stgBinCode = "DG10010750101";
            var result = await _rcsService.BindCtnrAndBinAsync(reqCode, stgBinCode, containerType, stgBinCode, containerNum, indBind.ToString());
            
            // 成功时更新数据库状态
            if (result.Code == "0")
            {
                string newStatus = indBind == 1 ? "Have" : "NoHave";
                await UpdateLocationStatusAsync(stgBinCode, newStatus);
            }
            
            return result;
        }

        /// <summary>
        /// HdTwoCode 绑定/解绑接口
        /// </summary>
        /// <param name="indBind">1=绑定，0=解绑</param>
        /// <returns></returns>
        [HttpPost("BindHdTwo")]
        public async Task<ResultAgvTaskDto> BindHdTwoAsync([FromBody] int indBind)
        {
            string reqCode = Guid.NewGuid().ToString("N");
            string containerType = "3";
            string containerNum = null;
            string stgBinCode = "DG10020750101";
            var result = await _rcsService.BindCtnrAndBinAsync(reqCode, stgBinCode, containerType, stgBinCode, containerNum, indBind.ToString());
            
            // 成功时更新数据库状态
            if (result.Code == "0")
            {
                string newStatus = indBind == 1 ? "Have" : "NoHave";
                await UpdateLocationStatusAsync(stgBinCode, newStatus);
            }
            
            return result;
        }

        /// <summary>
        /// HdThreeCode 绑定/解绑接口
        /// </summary>
        /// <param name="indBind">1=绑定，0=解绑</param>
        /// <returns></returns>
        [HttpPost("BindHdThree")]
        public async Task<ResultAgvTaskDto> BindHdThreeAsync([FromBody] int indBind)
        {
            string reqCode = Guid.NewGuid().ToString("N");
            string containerType = "3";
            string containerNum = null;
            string stgBinCode = "DG20010850101";
            var result = await _rcsService.BindCtnrAndBinAsync(reqCode, stgBinCode, containerType, stgBinCode, containerNum, indBind.ToString());
            
            // 成功时更新数据库状态
            if (result.Code == "0")
            {
                string newStatus = indBind == 1 ? "Have" : "NoHave";
                await UpdateLocationStatusAsync(stgBinCode, newStatus);
            }
            
            return result;
        }

        /// <summary>
        /// HdFourCode 绑定/解绑接口
        /// </summary>
        /// <param name="indBind">1=绑定，0=解绑</param>
        /// <returns></returns>
        [HttpPost("BindHdFour")]
        public async Task<ResultAgvTaskDto> BindHdFourAsync([FromBody] int indBind)
        {
            string reqCode = Guid.NewGuid().ToString("N");
            string containerType = "3";
            string containerNum = null;
            string stgBinCode = "DG20020850101";
            var result = await _rcsService.BindCtnrAndBinAsync(reqCode, stgBinCode, containerType, stgBinCode, containerNum, indBind.ToString());
            
            // 成功时更新数据库状态
            if (result.Code == "0")
            {
                string newStatus = indBind == 1 ? "Have" : "NoHave";
                await UpdateLocationStatusAsync(stgBinCode, newStatus);
            }
            
            return result;
        }

        /// <summary>
        /// SSXXCode 绑定/解绑接口
        /// </summary>
        /// <param name="indBind">1=绑定，0=解绑</param>
        /// <returns></returns>
        [HttpPost("BindSSXX")]
        public async Task<ResultAgvTaskDto> BindSSXXAsync([FromBody] int indBind)
        {
            string reqCode = Guid.NewGuid().ToString("N");
            string containerType = "3";
            string containerNum = null;
            string stgBinCode = "SSX0020650101";
            var result = await _rcsService.BindCtnrAndBinAsync(reqCode, stgBinCode, containerType, stgBinCode, containerNum, indBind.ToString());
            
            // 成功时更新数据库状态
            if (result.Code == "0")
            {
                string newStatus = indBind == 1 ? "Have" : "NoHave";
                await UpdateLocationStatusAsync(stgBinCode, newStatus);
            }
            
            return result;
        }

        /// <summary>
        /// SSXSCode 绑定/解绑接口
        /// </summary>
        /// <param name="indBind">1=绑定，0=解绑</param>
        /// <returns></returns>
        [HttpPost("BindSSXS")]
        public async Task<ResultAgvTaskDto> BindSSXSAsync([FromBody] int indBind)
        {
            string reqCode = Guid.NewGuid().ToString("N");
            string containerType = "3";
            string containerNum = null;
            string stgBinCode = "SSX0020650201";
            var result = await _rcsService.BindCtnrAndBinAsync(reqCode, stgBinCode, containerType, stgBinCode, containerNum, indBind.ToString());
            
            // 成功时更新数据库状态
            if (result.Code == "0")
            {
                string newStatus = indBind == 1 ? "Have" : "NoHave";
                await UpdateLocationStatusAsync(stgBinCode, newStatus);
            }
            
            return result;
        }

        /// <summary>
        /// CTU任务回调
        /// </summary>
        /// <param name="input">回调请求</param>
        /// <returns></returns>
        [HttpPost("CtuCallback")]
        public async Task<ResultAgvTaskDto> CtuCallbackAsync([FromBody] AgvCallBackRequest input)
        {
            try
            {
                Console.WriteLine($"RCS CTU回调开始，任务编号: {input.TaskCode}，方法: {input.Method}");

                // 根据TaskCode查找任务
                var task = await _dbContext.LocationTasks
                    .FirstOrDefaultAsync(t => t.TaskCode == input.TaskCode);

                if (task == null)
                {
                    Console.WriteLine($"未找到任务: {input.TaskCode}");
                    return new ResultAgvTaskDto("1", "未找到任务", input.ReqCode, "");
                }

                Console.WriteLine($"找到任务: PointA={task.PointA}, PointD={task.PointD}");

                // 更新任务状态
                if (input.Method == "taskFinish")
                {
                    task.TaskStatus = "已完成";
                    task.CompletedAt = DateTime.UtcNow;

                    // 获取任务的4个点
                    string pointA = task.PointA ?? string.Empty;
                    string pointD = task.PointD ?? string.Empty;
                    string ssxxCode = Shared.Config.Settings.ConfigData.SSXXCode ?? string.Empty;
                    string ssxsCode = Shared.Config.Settings.ConfigData.SSXSCode ?? string.Empty;

                    Console.WriteLine($"更新4个库位状态为enable: A={pointA}, B={ssxxCode}, C={ssxsCode}, D={pointD}");

                    // 更新4个库位状态为enable
                    var locations = await _dbContext.StockLocations
                        .Where(l => l.LocationCode == pointA || 
                                    l.LocationCode == pointD || 
                                    l.LocationCode == ssxxCode || 
                                    l.LocationCode == ssxsCode)
                        .ToListAsync();

                    foreach (var location in locations)
                    {
                        location.RunStatus = "enable";
                        location.LocationStatus = "NoHave";
                        location.UpdatedAt = DateTime.UtcNow;
                        Console.WriteLine($"更新库位状态为enable,更新库位货物为NoHave: {location.LocationCode}");
                    }

                    await _dbContext.SaveChangesAsync();

                    // 调用RCS仓位解锁接口（解绑）
                    Console.WriteLine("开始调用RCS仓位解锁接口");

                    // A点：不再调用RCS解绑，直接更新库位状态为NoHave
                    if (!string.IsNullOrEmpty(pointA))
                    {
                        Console.WriteLine("A点直接更新数据库为NoHave（不调用RCS解绑）");
                        await UpdateLocationStatusAsync(pointA, "NoHave");
                        SlideTaskDispatchJob.ClearBoundLocation(pointA);
                    }

                    // 解锁B点
                    if (!string.IsNullOrEmpty(ssxxCode))
                    {
                        string reqCodeB = Guid.NewGuid().ToString("N");
                        var resultB = await _rcsService.BindCtnrAndBinAsync(reqCodeB, ssxxCode, "3", null, null, "0");
                        Console.WriteLine($"解锁B点结果: {resultB.Message}");
                        // 更新B点库位状态为NoHave
                        if (resultB.Code == "0")
                        {
                            await UpdateLocationStatusAsync(ssxxCode, "NoHave");
                        }
                    }

                    // C点：不再调用RCS解绑，直接更新库位状态为NoHave
                    if (!string.IsNullOrEmpty(ssxsCode))
                    {
                        Console.WriteLine("C点直接更新数据库为NoHave（不调用RCS解绑）");
                        await UpdateLocationStatusAsync(ssxsCode, "NoHave");
                    }

                    // 解锁D点
                    if (!string.IsNullOrEmpty(pointD))
                    {
                        string reqCodeD = Guid.NewGuid().ToString("N");
                        var resultD = await _rcsService.BindCtnrAndBinAsync(reqCodeD, pointD, "3", null, null, "0");
                        Console.WriteLine($"解锁D点结果: {resultD.Message}");
                        // 更新D点库位状态为NoHave
                        if (resultD.Code == "0")
                        {
                            await UpdateLocationStatusAsync(pointD, "NoHave");
                        }
                    }

                    Console.WriteLine($"任务已完成，所有库位已解锁");
                    return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
                }

                // F015单向搬运任务回调处理（A->B两个点）
                if (input.Method == "taskFinishF015")
                {
                    task.TaskStatus = "已完成";
                    task.CompletedAt = DateTime.UtcNow;

                    // 获取任务的2个点（单向任务只有A->B）
                    string pointA = task.PointA ?? string.Empty;
                    string pointB = task.PointD ?? string.Empty; // F015任务中，PointD存储的是B点（终点）

                    Console.WriteLine($"F015单向任务完成，更新2个库位状态为enable: A={pointA}, B={pointB}");

                    // 更新A和B两个库位状态为enable
                    var locations = await _dbContext.StockLocations
                        .Where(l => l.LocationCode == pointA || l.LocationCode == pointB)
                        .ToListAsync();

                    foreach (var location in locations)
                    {
                        location.RunStatus = "enable";
                        location.UpdatedAt = DateTime.UtcNow;
                        Console.WriteLine($"更新库位状态为enable: {location.LocationCode}");
                    }

                    await _dbContext.SaveChangesAsync();

                    // 调用RCS仓位解锁接口（解绑）
                    Console.WriteLine("开始调用RCS仓位解锁接口（F015单向任务）");

                    // A点：不再调用RCS解绑，直接更新库位状态为NoHave
                    if (!string.IsNullOrEmpty(pointA))
                    {
                        Console.WriteLine("A点直接更新数据库为NoHave（不调用RCS解绑）");
                        await UpdateLocationStatusAsync(pointA, "NoHave");
                        SlideTaskDispatchJob.ClearBoundLocation(pointA);
                    }

                    // 解锁B点
                    if (!string.IsNullOrEmpty(pointB))
                    {
                        string reqCodeB = Guid.NewGuid().ToString("N");
                        var resultB = await _rcsService.BindCtnrAndBinAsync(reqCodeB, pointB, "3", null, null, "0");
                        Console.WriteLine($"解锁B点结果: {resultB.Message}");
                        // 更新B点库位状态为NoHave
                        if (resultB.Code == "0")
                        {
                            await UpdateLocationStatusAsync(pointB, "NoHave");
                        }
                    }

                    Console.WriteLine($"F015单向任务已完成，所有库位已解锁");
                    return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
                }

                // F017单向搬运（与 F015 相同：PointD 存终点，A->B 两点收尾）
                if (input.Method == "taskFinishF017")
                {
                    task.TaskStatus = "已完成";
                    task.CompletedAt = DateTime.UtcNow;

                    string pointA = task.PointA ?? string.Empty;
                    string pointB = task.PointD ?? string.Empty;

                    Console.WriteLine($"F017单向任务完成，更新2个库位状态为enable: A={pointA}, B={pointB}");

                    var locations = await _dbContext.StockLocations
                        .Where(l => l.LocationCode == pointA || l.LocationCode == pointB)
                        .ToListAsync();

                    foreach (var location in locations)
                    {
                        location.RunStatus = "enable";
                        location.UpdatedAt = DateTime.UtcNow;
                        Console.WriteLine($"更新库位状态为enable: {location.LocationCode}");
                    }

                    await _dbContext.SaveChangesAsync();

                    Console.WriteLine("开始调用RCS仓位解锁接口（F017单向任务）");

                    if (!string.IsNullOrEmpty(pointA))
                    {
                        Console.WriteLine("A点直接更新数据库为NoHave（不调用RCS解绑）");
                        await UpdateLocationStatusAsync(pointA, "NoHave");
                        SlideTaskDispatchJob.ClearBoundLocation(pointA);
                    }

                    if (!string.IsNullOrEmpty(pointB))
                    {
                        string reqCodeB = Guid.NewGuid().ToString("N");
                        var resultB = await _rcsService.BindCtnrAndBinAsync(reqCodeB, pointB, "3", null, null, "0");
                        Console.WriteLine($"解锁B点结果: {resultB.Message}");
                        if (resultB.Code == "0")
                        {
                            await UpdateLocationStatusAsync(pointB, "NoHave");
                        }
                    }

                    Console.WriteLine($"F017单向任务已完成，所有库位已解锁");
                    return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
                }

                return new ResultAgvTaskDto("0", "成功", input.ReqCode, "");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CTU回调处理失败: {ex.Message}");
                return new ResultAgvTaskDto("1", ex.Message, input.ReqCode, "");
            }
        }
    }
}

