using Ecs.Domain.DaerSsx.Models;
using Ecs.EfCore.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecs.Main.Controllers
{
    [Route("Ecs/LocationTask")]
    [ApiController]
    public class LocationTaskController : ControllerBase
    {
        private readonly EcsDbContext _dbContext;

        public LocationTaskController(EcsDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// 活到任务管理页面获取未完成任务列表（最多 28 条，按创建时间正序）
        /// </summary>
        [HttpGet("incomplete")]
        public async Task<ActionResult<List<LocationTask>>> GetIncompleteTasksAsync()
        {
            var list = await _dbContext.LocationTasks
                .AsNoTracking()
                .Where(t => t.TaskStatus != "已完成" && t.TaskStatus != "已取消")
                .OrderBy(t => t.CreatedAt)
                .Take(28)
                .ToListAsync();

            return list;
        }
    }
}
