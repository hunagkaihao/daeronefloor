using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseManagement.StorageBoxs.Aggregates;

namespace WarehouseManagement.EntityFrameworkCore.StorageBoxs
{
    public static class StorageBoxEfCoreQueryableExtensions
    {
        public static IQueryable<StorageBox> IncludeDetails(this IQueryable<StorageBox> queryable,
            bool include = true)
        {
            if (!include)
            {
                return queryable;
            }

            return queryable.Include(x => x.Details)
                            .Include(x=>x.Goodss);//leixd 主要针对明细表，一对多对象
        }
    }
}
