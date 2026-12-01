using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using Shouldly;
using Volo.Abp.Linq;
using WarehouseManagement.Cells;
using WarehouseManagement.Cells.Dto;
using Xunit;

namespace WarehouseManagement;

/// <summary>
/// 验证货架容量统计独立于分页，并排除特殊点位及不可分配状态。
/// </summary>
public class CellAvailableRackCountTests
{
    /// <summary>
    /// 筛选结果为空时仍返回全仓统计；仓库为 0 时统计全部仓库。
    /// </summary>
    [Theory]
    [InlineData(0, 16, 18, 4)]
    [InlineData(1, 12, 16, 2)]
    [InlineData(2, 4, 2, 2)]
    [InlineData(3, 0, 0, 0)]
    public async Task CountOnlyAvailableEmptyRackCells(int warehouseId, long expectedCount,
        long expectedIncomingCount, long expectedHeatTreatmentCount)
    {
        var cells = new List<Cell>();
        for (var index = 1; index <= 14; index++)
        {
            cells.Add(CreateCell($"1-{index}-1", warehouseId: index <= 12 ? 1 : 2));
        }

        // 输送线、备料点以及 91 排基准面、热处理、委外等工位均不能计入货架。
        cells.Add(CreateCell("92-3-1"));
        cells.Add(CreateCell("93-1-1"));
        cells.Add(CreateCell("91-1-1", cellType: "WallCell"));
        cells.Add(CreateCell("91-2-1", cellType: "WallCell"));
        cells.Add(CreateCell("91-3-1", cellType: "WallCell"));
        cells.Add(CreateCell("2-1-1", cellType: "Cell"));
        // 区域统计按排号划分，两种货架类型都计入，验证范围端点及范围外排号。
        cells.Add(CreateCell("6-1-1", cellType: "Cell"));
        cells.Add(CreateCell("7-1-1", cellType: "Cell"));
        cells.Add(CreateCell("8-1-1", cellType: "Cell"));
        cells.Add(CreateCell("9-1-1", cellType: "Cell"));
        cells.Add(CreateCell("15-1-1", cellType: "Cell"));
        cells.Add(CreateCell("9-2-1", warehouseId: 2));
        cells.Add(CreateCell("15-2-1", warehouseId: 2));
        foreach (var row in new[] { 0, 16 })
        {
            cells.Add(CreateCell($"{row}-1-1", cellType: "Cell"));
        }
        cells.Add(CreateCell("6-2-1", cellType: "WallCell"));
        cells.Add(CreateCell("9-3-1", cellType: "WallCell"));
        foreach (var status in new[] { "Full", "Have", "Pallet", "Exception", "Forbiden" })
        {
            cells.Add(CreateCell("3-1-1", cellStatus: status));
            cells.Add(CreateCell("10-1-1", cellType: "Cell", cellStatus: status));
        }
        foreach (var status in new[] { "Disable", "Run", "Selected" })
        {
            cells.Add(CreateCell("4-1-1", runStatus: status));
            cells.Add(CreateCell("11-1-1", cellType: "Cell", runStatus: status));
        }

        var repository = new Mock<ICellRepository>();
        repository.Setup(repo => repo.GetQueryableAsync()).ReturnsAsync(cells.AsQueryable());
        var executer = new Mock<IAsyncQueryableExecuter>();
        executer.Setup(query => query.CountAsync(It.IsAny<IQueryable<Cell>>(), It.IsAny<Expression<Func<Cell, bool>>>(), It.IsAny<CancellationToken>()))
            .Returns<IQueryable<Cell>, Expression<Func<Cell, bool>>, CancellationToken>((query, predicate, _) =>
                Task.FromResult(query.Count(predicate)));
        executer.Setup(query => query.CountAsync(It.IsAny<IQueryable<Cell>>(), It.IsAny<CancellationToken>()))
            .Returns<IQueryable<Cell>, CancellationToken>((query, _) => Task.FromResult(query.Count()));
        repository.SetupGet(repo => repo.AsyncExecuter).Returns(executer.Object);
        repository.Setup(repo => repo.GetPagingCountAsync("未匹配的名称", warehouseId, null, "未匹配的编码", It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);
        var service = new CellAppService(repository.Object, null);

        var result = await service.GetPagingListAsync(new PagingCellListInput
        {
            WarehouseId = warehouseId,
            Filter = "未匹配的名称",
            CellCode = "未匹配的编码",
            PageIndex = 2,
            PageSize = 10
        });

        result.AvailableRackCount.ShouldBe(expectedCount);
        result.IncomingAvailableRackCount.ShouldBe(expectedIncomingCount);
        result.HeatTreatmentAvailableRackCount.ShouldBe(expectedHeatTreatmentCount);
        result.TotalCount.ShouldBe(0);
        result.Items.ShouldBeEmpty();
    }

    /// <summary>
    /// 创建具有指定分类、仓库和状态的库位，不访问数据库。
    /// </summary>
    private static Cell CreateCell(string code, int warehouseId = 1, string cellType = "CTUCell",
        string cellStatus = "Nohave", string runStatus = "Enable")
    {
        var cell = new Cell(code, cellType, code, warehouseId);
        cell.SetCellStatus(cellStatus);
        cell.SetRunStatus(runStatus);
        return cell;
    }
}
