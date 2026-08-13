using Ecs.BgJob;
using Ecs.Domain.DaerSsx.Models;
using Ecs.EfCore.Repositories;
using Ecs.Main.Dto;
using Ecs.Main.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace Ecs.Main.Controllers
{
    [Route("Ecs/StockLocation")]
    [ApiController]
    public class StockLocationController : ControllerBase
    {
        private readonly EcsDbContext _dbContext;
        private readonly RcsService _rcsService;

        public StockLocationController(EcsDbContext dbContext, RcsService rcsService)
        {
            _dbContext = dbContext;
            _rcsService = rcsService;
        }

        /// <summary>
        /// 获取点位信息（全部 StockLocations）
        /// </summary>
        [HttpGet("list")]
        public async Task<ActionResult<List<StockLocation>>> GetLocationsAsync()
        {
            var list = await _dbContext.StockLocations
                .AsNoTracking()
                .OrderBy(l => l.Id) // 原是按点位码排序 l => l.LocationCode，现改为根据 Id 排序、、
                .ToListAsync();
            return list;
        }

        /// <summary>
        /// 点位复位：按 LocationCode 将 LocationStatus 置为 NoHave，RunStatus 置为 enable；
        /// 成功后尝试调用 RCS bindCtnrAndBin 对该库位解绑（容器类型 3，IndBind=0）；
        /// RCS 解绑失败不影响库位复位结果，仅在返回 message 中提示。
        /// </summary>
        [HttpPost("reset")]
        public async Task<ResultDto> ResetLocationAsync([FromBody] ResetStockLocationDto request)
        {
            if (string.IsNullOrWhiteSpace(request.LocationCode))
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

            location.LocationStatus = "NoHave";
            location.RunStatus = "enable";
            location.UpdatedAt = DateTime.UtcNow;

            // 复位时删除该点位的「待下发」任务，避免后台再次下发
            var pendingTasks = await _dbContext.LocationTasks
                .Where(t => t.PointA == code && t.TaskStatus == "待下发")
                .ToListAsync();
            if (pendingTasks.Count > 0)
            {
                // 原硬删除 AGV 任务
                //_dbContext.LocationTasks.RemoveRange(pendingTasks);

                // 软删除 AGV 任务
                foreach (var t in pendingTasks)
                {
                    t.TaskStatus = "已取消";
                    t.UpdatedAt = DateTime.UtcNow;
                }
            }

            await _dbContext.SaveChangesAsync();

            string reqCode = Guid.NewGuid().ToString("N");

            // 清除绑定容器标志位
            SlideTaskDispatchJob.ClearBoundLocation(code);

            var rcsResult = await _rcsService.BindCtnrAndBinAsync(reqCode, code, "3", null, null, "0");
            if (rcsResult.Code != "0")
            {
                return new ResultDto
                {
                    success = true,
                    message = $"复位成功；RCS解绑未成功: {rcsResult.Message}"
                };
            }

            return new ResultDto { success = true, message = "复位成功" };
        }

        /// <summary>
        /// 确认有货：按 LocationCode 将 LocationStatus 置为 Have（不改 RunStatus）。
        /// </summary>
        [HttpPost("confirm")]
        public async Task<ResultDto> ConfirmLocationAsync([FromBody] ResetStockLocationDto request)
        {
            if (string.IsNullOrWhiteSpace(request.LocationCode))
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

            location.LocationStatus = "Have";
            location.UpdatedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();

            return new ResultDto { success = true, message = "已确认有货" };
        }

        /// <summary>
        /// 全部复位：所有库位 LocationStatus 置为 NoHave，RunStatus 置为 enable；
        /// 再按库位依次尝试 RCS 解绑（容器类型 3，IndBind=0）。RCS 失败不影响复位结果。
        /// </summary>
        [HttpPost("resetAll")]
        public async Task<ResultDto> ResetAllLocationsAsync()
        {
            var codes = await _dbContext.StockLocations
                .AsNoTracking()
                .Where(l => l.LocationCode != null && l.LocationCode != string.Empty)
                .OrderBy(l => l.LocationCode)
                .Select(l => l.LocationCode)
                .ToListAsync();

            var now = DateTime.UtcNow;
            var affected = await _dbContext.StockLocations.ExecuteUpdateAsync(setters => setters
                .SetProperty(l => l.LocationStatus, "NoHave")
                .SetProperty(l => l.RunStatus, "enable")
                .SetProperty(l => l.UpdatedAt, now));

            // 全部复位时一并清除所有「待下发」任务，避免后台再次下发
            var pendingTasks = await _dbContext.LocationTasks
                .Where(t => t.TaskStatus == "待下发")
                .ToListAsync();
            if (pendingTasks.Count > 0)
            {
                // 原硬删除 AGV 任务
                //_dbContext.LocationTasks.RemoveRange(pendingTasks);
                foreach (var t in pendingTasks)
                {
                    t.TaskStatus = " 已取消";
                    t.UpdatedAt = DateTime.UtcNow;
                    t.UpdatedAt = DateTime.UtcNow;
                }
                await _dbContext.SaveChangesAsync();
            }

            var rcsFailDetails = new List<string>();
            foreach (var code in codes)
            {
                var trimmed = code.Trim();
                if (trimmed.Length == 0)
                {
                    continue;
                }
                // 清除绑定容器标志位
                SlideTaskDispatchJob.ClearBoundLocation(trimmed);

                string reqCode = Guid.NewGuid().ToString("N");
                var rcsResult = await _rcsService.BindCtnrAndBinAsync(reqCode, trimmed, "3", null, null, "0");
                if (rcsResult.Code != "0")
                {
                    rcsFailDetails.Add($"{trimmed}: {rcsResult.Message}");
                }
            }

            var message = $"已全部复位，更新 {affected} 条";
            if (rcsFailDetails.Count > 0)
            {
                var sb = new StringBuilder(message);
                sb.Append($"；RCS解绑未成功 {rcsFailDetails.Count} 个");
                const int maxSamples = 8;
                if (rcsFailDetails.Count <= maxSamples)
                {
                    sb.Append("：").Append(string.Join("；", rcsFailDetails));
                }
                else
                {
                    sb.Append("（节选）：").Append(string.Join("；", rcsFailDetails.Take(maxSamples)));
                    sb.Append("；…");
                }

                message = sb.ToString();
            }

            return new ResultDto { success = true, message = message };
        }
    }
}
