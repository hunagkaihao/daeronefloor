using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore.Modeling;
using WarehouseManagement.AgvTasks.Aggregates;
using WarehouseManagement.AllocWall;
using WarehouseManagement.Cells;
using WarehouseManagement.Checks.Aggregates;
using WarehouseManagement.Goodss.Aggregates;
using WarehouseManagement.IOControls;
using WarehouseManagement.Plans.Aggregates;
using WarehouseManagement.ReceiveRestApis;
using WarehouseManagement.SendRestApis;
using WarehouseManagement.Shelfs.Aggregates;
using WarehouseManagement.StockTasks.Aggregates;
using WarehouseManagement.StorageBoxs.Aggregates;
using WarehouseManagement.TaskHiss.Aggregates;
using WarehouseManagement.TestSites;
using WarehouseManagement.Warehouses.Aggregates;
using WarehouseManagement.PreCallTasks.Aggregates;
using Check = WarehouseManagement.Checks.Aggregates.Check;

namespace WarehouseManagement.EntityFrameworkCore;

public static class WarehouseManagementDbContextModelCreatingExtensions
{
    public static void ConfigureWarehouseManagement(
        this ModelBuilder builder)
    {
        Volo.Abp.Check.NotNull(builder, nameof(builder));

        /* Configure all entities here. Example:

        builder.Entity<Question>(b =>
        {
            //Configure table & schema name
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + "Questions", WarehouseManagementDbProperties.DbSchema);

            b.ConfigureByConvention();

            //Properties
            b.Property(q => q.Title).IsRequired().HasMaxLength(QuestionConsts.MaxTitleLength);

            //Relations
            b.HasMany(question => question.Tags).WithOne().HasForeignKey(qt => qt.QuestionId);

            //Indexes
            b.HasIndex(q => q.CreationTime);
        });
        */
        builder.Entity<Goods>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(Goods), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.ConfigureByConvention();
        });
        builder.Entity<GoodsClass>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(GoodsClass), WarehouseManagementDbProperties.DbSchema);
            b.ConfigureByConvention();
        });
        builder.Entity<GoodsType>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(GoodsType), WarehouseManagementDbProperties.DbSchema);
            b.ConfigureByConvention();
        });
        builder.Entity<StorageBox>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(StorageBox), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.HasMany(u => u.Goodss).WithOne().HasForeignKey(ur => ur.StorageBoxId).IsRequired();
            b.ConfigureByConvention();
        });
        builder.Entity<StorageBoxDetail>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(StorageBoxDetail), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.ConfigureByConvention();
        });
        builder.Entity<StorageBoxGoods>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(StorageBoxGoods), WarehouseManagementDbProperties.DbSchema);

            b.ConfigureByConvention();

            b.HasKey(sg => new { sg.StorageBoxId, sg.GoodsId });

            b.HasOne<Goods>().WithMany().HasForeignKey(sg => sg.GoodsId).IsRequired();
            b.HasOne<StorageBox>().WithMany(s => s.Goodss).HasForeignKey(sg => sg.StorageBoxId).IsRequired();

            b.HasIndex(sg => new { sg.StorageBoxId, sg.GoodsId });

            b.ApplyObjectExtensionMappings();
        });
        builder.Entity<Cell>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(Cell), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.Property(b => b.CellType).HasColumnType("varchar(20)");
            b.Property(b => b.CellStatus).HasColumnType("varchar(20)");
            b.Property(b => b.RunStatus).HasColumnType("varchar(20)");
            b.ConfigureByConvention();
        });
        builder.Entity<StockTask>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(StockTask), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.Property(b => b.ManageTypeCode).HasColumnType("varchar(20)");
            b.Property(b => b.ManageStatus).HasColumnType("varchar(20)");
            //b.HasMany(u => u.Goodss).WithOne().HasForeignKey(ur => ur.StorageBoxId).IsRequired();
            b.ConfigureByConvention();
        });
        builder.Entity<StockTaskDetail>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(StockTaskDetail), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.ConfigureByConvention();
        });
        builder.Entity<StockTaskType>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(StockTaskType), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.ManageTypeCode);
            b.ConfigureByConvention();
        });
        builder.Entity<TaskHis>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(TaskHis), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.Property(b => b.ManageTypeCode).HasColumnType("varchar(20)");
            b.Property(b => b.ManageStatus).HasColumnType("varchar(20)");
            //b.HasMany(u => u.Goodss).WithOne().HasForeignKey(ur => ur.StorageBoxId).IsRequired();
            b.ConfigureByConvention();
        });
        builder.Entity<TaskHisDetail>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(TaskHisDetail), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.ConfigureByConvention();
        });
        builder.Entity<IOControl>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(IOControl), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.ConfigureByConvention();
        });
        builder.Entity<IOControlApply>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(IOControlApply), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.ConfigureByConvention();
        });
        builder.Entity<Shelf>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(Shelf), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.ConfigureByConvention();
        });
        builder.Entity<ShelfDetail>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(ShelfDetail), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.ConfigureByConvention();
        });
        builder.Entity<AgvTask>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(AgvTask), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            //b.HasMany(u => u.Goodss).WithOne().HasForeignKey(ur => ur.StorageBoxId).IsRequired();
            b.ConfigureByConvention();
        });
        builder.Entity<AgvPosition>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(AgvPosition), WarehouseManagementDbProperties.DbSchema);
            //b.HasIndex(q => q.CreationTime);
            b.ConfigureByConvention();
        });
        builder.Entity<TestSite>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(TestSite), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.ConfigureByConvention();
        });
        builder.Entity<Plan>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(Plan), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.Property(b => b.PlanStatus).HasColumnType("varchar(20)");
            //b.HasMany(u => u.Goodss).WithOne().HasForeignKey(ur => ur.StorageBoxId).IsRequired();
            b.ConfigureByConvention();
        });
        builder.Entity<PlanList>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(PlanList), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.Property(b => b.PlanListStatus).HasColumnType("varchar(20)");
            b.ConfigureByConvention();
        });
        builder.Entity<PlanType>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(PlanType), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.PlanTypeCode);
            b.ConfigureByConvention();
        });
        builder.Entity<Check>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(Check), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.Property(b => b.CheckType).HasColumnType("varchar(20)");
            b.Property(b => b.CheckStatus).HasColumnType("varchar(20)");
            //b.HasMany(u => u.Goodss).WithOne().HasForeignKey(ur => ur.StorageBoxId).IsRequired();
            b.ConfigureByConvention();
        });
        builder.Entity<CheckDetail>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(CheckDetail), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.ConfigureByConvention();
        });
        builder.Entity<Warehouse>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(Warehouse), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.Property(b => b.WarehouseType).HasColumnType("varchar(20)");
            b.ConfigureByConvention();
        });
        builder.Entity<WarehouseArea>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(WarehouseArea), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.Property(b => b.WarehouseAreaType).HasColumnType("varchar(20)");
            b.ConfigureByConvention();
        });
        builder.Entity<LogicArea>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(LogicArea), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.ConfigureByConvention();
        });
        builder.Entity<AllocWallTask>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(AllocWallTask), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.ConfigureByConvention();
        });
        builder.Entity<ContainerType>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(ContainerType), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.ConfigureByConvention();
        });
        builder.Entity<ReceiveRestApi>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(ReceiveRestApi), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.ConfigureByConvention();
        });
        builder.Entity<SendRestApi>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(SendRestApi), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.ConfigureByConvention();
        });

        builder.Entity<YyPush>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(YyPush), WarehouseManagementDbProperties.DbSchema);
            b.ConfigureByConvention();
        });

        builder.Entity<DefaultLocation>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(DefaultLocation), WarehouseManagementDbProperties.DbSchema);
            b.ConfigureByConvention();
        });

        builder.Entity<PreCallTask>(b =>
        {
            b.ToTable(WarehouseManagementDbProperties.DbTablePrefix + nameof(PreCallTask), WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.HasIndex(q => q.BatchNo);
            b.HasIndex(q => q.MaterialCode);
            b.HasIndex(q => q.ContainerCode);
            b.Property(b => b.TaskStatus).HasColumnType("int");
            b.ConfigureByConvention();
        });

        builder.Entity<PreCallTaskGround>(b =>
        {
            b.ToTable("precalltaskground", WarehouseManagementDbProperties.DbSchema);
            b.HasIndex(q => q.CreationTime);
            b.HasIndex(q => q.BatchNo);
            b.HasIndex(q => q.MaterialCode);
            b.HasIndex(q => q.ContainerCode);
            b.Property(b => b.TaskStatus).HasColumnType("int");
            b.ConfigureByConvention();
        });
    }
}
