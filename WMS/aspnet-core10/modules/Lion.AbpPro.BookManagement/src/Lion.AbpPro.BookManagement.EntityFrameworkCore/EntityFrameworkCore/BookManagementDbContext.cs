using Lion.AbpPro.BookManagement.Books;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace Lion.AbpPro.BookManagement.EntityFrameworkCore;

[ConnectionStringName(BookManagementDbProperties.ConnectionStringName)]
public class BookManagementDbContext : AbpDbContext<BookManagementDbContext>, IBookManagementDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * public DbSet<Question> Questions { get; set; }
     */
    public DbSet<Book> Books { get; set; }
    public BookManagementDbContext(DbContextOptions<BookManagementDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureBookManagement();
    }
}
