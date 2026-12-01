using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Moq;
using Shouldly;
using Volo.Abp;
using Volo.Abp.Data;
using WarehouseManagement.Cells;
using WarehouseManagement.Plans;
using WarehouseManagement.StockTasks.Aggregates;
using WarehouseManagement.StorageBoxs;
using WarehouseManagement.StorageBoxs.Aggregates;
using Xunit;

namespace WarehouseManagement.StockTasks;

/// <summary>验证输送线重复扫码在分配目标库位前得到处理。</summary>
public class ConveyorStockInTests
{
    private const string BoxCode = "5599";
    private const string StartCellCode = "92-1-1";
    private const int StartCellId = 668;
    private const int StoredCellId = 410;
    private const string TaskType = nameof(ManageType.SSXCTUNPFullStockIn);

    /// <summary>已入库的料箱不能通过旧扫码请求从原起点再入库。</summary>
    [Fact]
    public async Task RejectsScanAfterBoxHasReachedAnotherCell()
    {
        var box = new StorageBox(BoxCode);
        box.SetCell(StoredCellId);
        var manager = CreateManager(box, Array.Empty<StockTask>(), out var boxes);

        var error = await Should.ThrowAsync<ConveyorStockInLocationException>(() => CreateStockInAsync(manager));

        error.HttpStatusCode.ShouldBe((int)HttpStatusCode.UnprocessableEntity);
        boxes.Verify(repo => repo.SaveConveyorStockInVersionAsync(box, It.IsAny<CancellationToken>()), Times.Never);
    }

    /// <summary>同箱、同起点的活动输送线任务复用现有任务，保持建单接口的成功响应。</summary>
    [Fact]
    public async Task AcknowledgesRetryOfActiveTaskAtSameStart()
    {
        var box = new StorageBox(BoxCode);
        var activeTask = new StockTask(TaskType, BoxCode, StartCellId, StoredCellId, StartCellCode, "3-16-4");
        var manager = CreateManager(box, new[] { activeTask }, out var boxes);

        (await CreateStockInAsync(manager)).ShouldBeNull();

        boxes.Verify(repo => repo.SaveConveyorStockInVersionAsync(box, It.IsAny<CancellationToken>()), Times.Never);
    }

    /// <summary>其他起点的活动任务保持冲突处理，不能确认本次输送线建单。</summary>
    [Fact]
    public async Task DoesNotAcknowledgeTaskAtDifferentStart()
    {
        var box = new StorageBox(BoxCode);
        var activeTask = new StockTask(TaskType, BoxCode, 669, StoredCellId, "92-1-2", "3-16-4");
        var manager = CreateManager(box, new[] { activeTask }, out var boxes);

        var error = await Should.ThrowAsync<UserFriendlyException>(() => CreateStockInAsync(manager));

        error.Message.ShouldBe("托盘已存在出入库任务");
        boxes.Verify(repo => repo.SaveConveyorStockInVersionAsync(box, It.IsAny<CancellationToken>()), Times.Never);
    }

    /// <summary>料箱版本落后时，建单在目标库位分配前终止。</summary>
    [Fact]
    public async Task StopsBeforeAllocationWhenBoxVersionHasChanged()
    {
        var box = new StorageBox(BoxCode);
        var manager = CreateManager(box, Array.Empty<StockTask>(), out var boxes);
        boxes.Setup(repo => repo.SaveConveyorStockInVersionAsync(box, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new AbpDbConcurrencyException("料箱版本已变更"));

        await Should.ThrowAsync<AbpDbConcurrencyException>(() => CreateStockInAsync(manager));
    }

    /// <summary>按现场输送线的原始参数提交建单。</summary>
    private static Task<StockTask> CreateStockInAsync(PlanManager manager)
    {
        return manager.CreateSSXStockInAsync(TaskType, BoxCode, null, StartCellCode, 0, "", "");
    }

    /// <summary>配置扫码起点、料箱和活动任务。仅允许测试进入分配库位前的流程。</summary>
    private static PlanManager CreateManager(StorageBox box, IReadOnlyCollection<StockTask> tasks,
        out Mock<IStorageBoxRepository> boxes)
    {
        boxes = new Mock<IStorageBoxRepository>();
        boxes.Setup(repo => repo.FindByBarcodeAsync(BoxCode, true, It.IsAny<CancellationToken>()))
            .ReturnsAsync(box);
        var storageBoxManager = new StorageBoxManager(boxes.Object, null, null, null, null, null);

        var stockTasks = new Mock<IStockTaskRepository>();
        stockTasks.Setup(repo => repo.GetListAsync(It.IsAny<Expression<Func<StockTask, bool>>>(), false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Expression<Func<StockTask, bool>> predicate, bool _, CancellationToken _) =>
                tasks.Where(predicate.Compile()).ToList());
        var stockTaskManager = new StockTaskManager(null, stockTasks.Object, null, null, null,
            storageBoxManager, null, null, null, null, null, null, null, null, Mock.Of<IHost>());

        var cells = new Mock<ICellRepository>();
        cells.Setup(repo => repo.FindByCodeAsync(StartCellCode, It.IsAny<bool>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ConveyorStartCell());
        return new PlanManager(null, null, cells.Object, null, null, storageBoxManager, stockTaskManager, null, null);
    }

    /// <summary>提供固定库位 ID 的输送线起点。</summary>
    private sealed class ConveyorStartCell : Cell
    {
        public ConveyorStartCell() : base(StartCellCode, "CTUCell", StartCellCode)
        {
            Id = StartCellId;
        }
    }
}
