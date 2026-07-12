using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseManagement.AgvTasks.Aggregates;

namespace WarehouseManagement.EntityFrameworkCore.AgvTasks
{
    public static class AgvTaskEfCoreQueryableExtensions
    {
        public static IQueryable<AgvTask> IncludeDetails(this IQueryable<AgvTask> queryable,
            bool include = true)
        {
            if (!include)
            {
                return queryable;
            }

            return queryable.Include(x => x.PositionCodePath);//leixd 主要针对明细表，一对多对象
        }
    }
}
