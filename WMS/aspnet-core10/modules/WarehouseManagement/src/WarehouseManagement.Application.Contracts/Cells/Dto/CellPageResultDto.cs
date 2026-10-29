using Volo.Abp.Application.Dtos;

namespace WarehouseManagement.Cells.Dto
{
    /// <summary>
    /// 库位分页结果及当前仓库的货架可用容量。
    /// </summary>
    public class CellPageResultDto : PagedResultDto<CellDto>
    {
        /// <summary>
        /// 当前仓库无货且运行状态可用的 CTU 货架库位数量（个）。
        /// 排除输送线、备料点及生产工位，不受分页、编码或名称筛选影响；仓库 ID 为 0 时统计全部仓库。
        /// </summary>
        public long AvailableRackCount { get; set; }

        /// <summary>
        /// 当前仓库来料区域（1–8 排）无货且可用的普通及 CTU 货架库位数量（个）。
        /// 不受分页、编码、名称或类型筛选影响；仓库 ID 为 0 时统计全部仓库。
        /// </summary>
        public long IncomingAvailableRackCount { get; set; }

        /// <summary>
        /// 当前仓库热处理区域（9–15 排）无货且可用的普通及 CTU 货架库位数量（个）。
        /// 不受分页、编码、名称或类型筛选影响；仓库 ID 为 0 时统计全部仓库。
        /// </summary>
        public long HeatTreatmentAvailableRackCount { get; set; }
    }
}
