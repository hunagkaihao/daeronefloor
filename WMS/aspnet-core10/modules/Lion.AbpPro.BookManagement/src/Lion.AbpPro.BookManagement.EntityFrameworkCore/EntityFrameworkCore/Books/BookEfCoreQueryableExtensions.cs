using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lion.AbpPro.BookManagement.Books
{
    public static class BookEfCoreQueryableExtensions
    {
        public static IQueryable<Book> IncludeDetails(this IQueryable<Book> queryable,
            bool include = true)
        {
            if (!include)
            {
                return queryable;
            }

            return queryable.Include(x => x.Name);//leixd 主要针对明细表，一对多对象
        }
    }
}
