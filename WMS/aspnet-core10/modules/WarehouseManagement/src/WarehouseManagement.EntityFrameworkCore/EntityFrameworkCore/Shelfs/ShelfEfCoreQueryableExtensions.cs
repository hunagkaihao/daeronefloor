using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseManagement.Shelfs.Aggregates;

namespace WarehouseManagement.EntityFrameworkCore.Shelfs
{
    public static class ShelfEfCoreQueryableExtensions
    {
        public static IQueryable<Shelf> IncludeDetails(this IQueryable<Shelf> queryable,
            bool include = true)
        {
            if (!include)
            {
                return queryable;
            }

            return queryable.Include(x => x.Details);
        }
    }
}
