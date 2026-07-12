using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseManagement.StorageBoxs.Aggregates;

namespace WarehouseManagement.EntityFrameworkCore.StorageBoxDetails
{
    public static class StorageBoxDetailEfCoreQueryableExtensions
    {
        public static IQueryable<StorageBoxDetail> IncludeDetails(this IQueryable<StorageBoxDetail> queryable,
            bool include = true)
        {
            if (!include)
            {
                return queryable;
            }
            return queryable;
            //return queryable.Include(x => x.Details)
            //                .Include(x=>x.Goodss);//leixd 主要针对明细表，一对多对象
        }
    }
}
