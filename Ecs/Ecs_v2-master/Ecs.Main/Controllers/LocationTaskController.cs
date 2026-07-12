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
        /// 获取未完成任务列表（最多 10 条，按创建时间倒序）
        /// </summary>
        [HttpGet("incomplete")]
        public async Task<ActionResult<List<LocationTask>>> GetIncompleteTasksAsync()
        {
            var list = await _dbContext.LocationTasks
                .AsNoTracking()
                .Where(t => t.TaskStatus != "已完成")
                .OrderByDescending(t => t.CreatedAt)
                .Take(10)
                .ToListAsync();

            return list;
        }
    }
}
