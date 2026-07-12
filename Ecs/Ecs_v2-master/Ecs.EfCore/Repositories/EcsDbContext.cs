
using Ecs.Domain.Plcs.Models;
using Shared.Config;
using Microsoft.EntityFrameworkCore;
using Ecs.Domain.Alloting.Models;
using Ecs.Domain.DaerSsx.Models;

namespace Ecs.EfCore.Repositories
{
    public class EcsDbContext : DbContext
    {
        //string connstr = "Server=localhost;user id=root;password=123456;database=cashhouse_ecs_db;charset=utf8;port=3306;";
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseMySql(Settings.ConfigData.EcsDbConnString, ServerVersion.AutoDetect(Settings.ConfigData.EcsDbConnString));
        //=> options.UseMySql(connstr, ServerVersion.AutoDetect(connstr));

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
 /*           //MonitorItems
            modelBuilder.Entity<MonitorItem>().HasKey(m => m.Id);
            modelBuilder.Entity<MonitorItem>().Property(m => m.PlcName)
                .IsRequired()
                .HasMaxLength(50);
            modelBuilder.Entity<MonitorItem>().Property(m => m.TagName)
                .IsRequired()
                .HasMaxLength(50);
            modelBuilder.Entity<MonitorItem>().Property(m => m.MonitorName)
                .IsRequired()
                .HasMaxLength(50);
            modelBuilder.Entity<MonitorItem>().Property(m => m.Describe)
                .HasMaxLength(200);   

            //DispatchJobs
            
            
            

            modelBuilder.Entity<EmptyTray>(c => {
                c.ToTable("emptytrays");
                c.HasKey(o => o.Id);
                c.Property(o => o.TrayCode).HasMaxLength(50);
            });

            modelBuilder.Entity<CallCash>(c => {
                c.ToTable("callcashs");
                c.HasKey(o => o.Id);
                c.Property(o => o.Post).HasMaxLength(50);
                c.Property(o => o.Money).HasMaxLength(50);
            });

            modelBuilder.Entity<ExistingTray>(c => {
                c.ToTable("existingtrays");
                c.HasKey(o => o.Id);
                c.Property(o => o.Post).HasMaxLength(50);
                c.Property(o => o.TrayCode).HasMaxLength(50);
            });*/

            modelBuilder.Entity<OutBoxTask>(c => {
                c.ToTable("OutBoxTasks");
                c.HasKey(o => o.Id);
                // Task 类的其他属性配置  
            });

            modelBuilder.Entity<BoxRecord>(c => {
                c.ToTable("BoxRecords");
                c.HasKey(o => o.Id);
                // 移除外键约束，TaskId 只是普通字段，不强制关联
                c.Ignore(o => o.Task); // 忽略导航属性，避免自动创建外键
                // BoxRecord 类的其他属性配置  
            });

            modelBuilder.Entity<StockLocation>(c => {
                c.ToTable("StockLocations");
                c.HasKey(o => o.Id);
                c.Property(o => o.LocationCode).HasMaxLength(50).IsRequired();
                c.Property(o => o.LocationStatus).HasMaxLength(20);
                c.Property(o => o.RunStatus).HasMaxLength(20);
                c.Property(o => o.Remark).HasMaxLength(500);
            });

            modelBuilder.Entity<LocationTask>(c => {
                c.ToTable("LocationTasks");
                c.HasKey(o => o.Id);
                c.Property(o => o.TaskCode).HasMaxLength(50).IsRequired();
                c.Property(o => o.PointA).HasMaxLength(50);
                c.Property(o => o.PointD).HasMaxLength(50);
                c.Property(o => o.TaskStatus).HasMaxLength(20);
            });

            modelBuilder.Entity<PuAsnListDetail>(c => {
                c.ToTable("PuAsnListDetails");
                c.HasKey(o => o.Id);
                c.Property(o => o.Ccode).HasMaxLength(64).IsRequired();
                c.Property(o => o.COrderCode).HasMaxLength(64);
                c.Property(o => o.CInvCode).HasMaxLength(64);
                c.Property(o => o.CInvName).HasMaxLength(500);
                c.Property(o => o.CBatch).HasMaxLength(64);
                c.Property(o => o.IpoQuantity).HasPrecision(18, 4);
                c.Property(o => o.OverQuantity).HasPrecision(18, 4);
                c.Property(o => o.Status).HasMaxLength(16).IsRequired();
                c.HasIndex(o => o.Ccode);
                c.HasIndex(o => o.CreatedAt);
            });


        }


        public DbSet<MonitorItem>? MonitorItems { get; set; }
        
        
        //无用
        public DbSet<EmptyTray>? EmptyTrays { get; set; }
        public DbSet<CallCash>? CallCashs { get; set; }
        public DbSet<ExistingTray>? ExistingTrays { get; set; }

        //达尔
        public DbSet<OutBoxTask> OutBoxTasks { get; set; }
        public DbSet<BoxRecord> BoxRecords { get; set; }

        //库位和任务
        public DbSet<StockLocation> StockLocations { get; set; }
        public DbSet<LocationTask> LocationTasks { get; set; }

        public DbSet<PuAsnListDetail> PuAsnListDetails { get; set; }


    }
}
