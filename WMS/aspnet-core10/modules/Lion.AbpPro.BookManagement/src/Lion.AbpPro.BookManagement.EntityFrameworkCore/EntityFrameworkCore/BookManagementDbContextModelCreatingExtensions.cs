using Lion.AbpPro.BookManagement.Books;
using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace Lion.AbpPro.BookManagement.EntityFrameworkCore;

public static class BookManagementDbContextModelCreatingExtensions
{
    public static void ConfigureBookManagement(
        this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        /* Configure all entities here. Example:

        builder.Entity<Question>(b =>
        {
            //Configure table & schema name
            b.ToTable(BookManagementDbProperties.DbTablePrefix + "Questions", BookManagementDbProperties.DbSchema);

            b.ConfigureByConvention();

            //Properties
            b.Property(q => q.Title).IsRequired().HasMaxLength(QuestionConsts.MaxTitleLength);

            //Relations
            b.HasMany(question => question.Tags).WithOne().HasForeignKey(qt => qt.QuestionId);

            //Indexes
            b.HasIndex(q => q.CreationTime);
        });
        */
        builder.Entity<Book>(b =>
        {
            b.ToTable(BookManagementDbProperties.DbTablePrefix + nameof(Book), BookManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.ConfigureByConvention();
        });
    }
}
