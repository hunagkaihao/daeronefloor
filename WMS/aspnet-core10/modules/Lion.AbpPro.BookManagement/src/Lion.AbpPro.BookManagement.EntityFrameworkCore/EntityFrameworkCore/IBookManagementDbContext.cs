using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace Lion.AbpPro.BookManagement.EntityFrameworkCore;

[ConnectionStringName(BookManagementDbProperties.ConnectionStringName)]
public interface IBookManagementDbContext : IEfCoreDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * DbSet<Question> Questions { get; }
     */
}
