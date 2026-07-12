using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;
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

namespace WarehouseManagement.EntityFrameworkCore;

[ConnectionStringName(WarehouseManagementDbProperties.ConnectionStringName)]
public class WarehouseManagementDbContext : AbpDbContext<WarehouseManagementDbContext>, IWarehouseManagementDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * public DbSet<Question> Questions { get; set; }
     */
    public DbSet<Goods> Goodss { get; set; }
    public DbSet<GoodsClass> GoodsClasss { get; set; }

    public DbSet<GoodsType> GoodsTypes { get; set; }
    public DbSet<StorageBox> StorageBoxs { get; set; }

    public DbSet<StorageBoxDetail> StorageBoxDetails { get; set; }
    public DbSet<StorageBoxGoods> StorageBoxGoodss { get; set; }

    public DbSet<ContainerType> ContainerTypes { get; set; }

    public DbSet<StockTask> StockTasks { get; set; }
    public DbSet<StockTaskDetail> StockTaskDetails { get; set; }

    public DbSet<StockTaskType> StockTaskTypes { get; set; }

    public DbSet<TaskHis> TaskHiss { get; set; }

    public DbSet<TaskHisDetail> TaskHisDetails { get; set; }

    public DbSet<IOControl> IOControls { get; set; }

    public DbSet<IOControlApply> IOControlApplys { get; set; }

    public DbSet<Shelf> Shelfs { get; set; }

    public DbSet<ShelfDetail> ShelfDetails { get; set; }

    public DbSet<AgvTask> AgvTasks { get; set; }

    public DbSet<AgvPosition> AgvPositions { get; set; }

    public DbSet<Cell> Cells { get; set; }
    public DbSet<TestSite> TestSites { get; set; }
    public DbSet<Plan> Plans { get; set; }
    public DbSet<PlanList> PlanLists { get; set; }
    public DbSet<PlanType> PlanTypes { get; set; }
    public DbSet<Check> Checks { get; set; }

    public DbSet<CheckDetail> CheckDetails { get; set; }

    public DbSet<Warehouse> Warehouses { get; set; }
    public DbSet<WarehouseArea> WarehouseAreas { get; set; }
    public DbSet<LogicArea> LogicAreas { get; set; }

    public DbSet<AllocWallTask> AllocWallTasks { get; set; }

    public DbSet<ReceiveRestApi> ReceiveRestApis { get; set; }

    public DbSet<SendRestApi> SendRestApis { get; set; }

    public DbSet<YyPush> YyPushs { get; set; }

    public DbSet<DefaultLocation> DefaultLocations { get; set; }

    public DbSet<PreCallTask> PreCallTasks { get; set; }

    public DbSet<PreCallTaskGround> PreCallTaskGrounds { get; set; }

    public WarehouseManagementDbContext(DbContextOptions<WarehouseManagementDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureWarehouseManagement();
    }
}
