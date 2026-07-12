using System.Collections.Generic;

namespace WarehouseManagement.StockTasks.Dto
{
    /// <summary>
    /// 点位任务存在情况-响应DTO
    /// </summary>
    public class CellTaskExistResultDto
    {
        /// <summary>
        /// 点位编码
        /// </summary>
        public string CellCode { get; set; }

        /// <summary>
        /// 是否存在任务
        /// </summary>
        public bool HasTask { get; set; }

        /// <summary>
        /// 作为起始点位的任务数量
        /// </summary>
        public int StartCellTaskCount { get; set; }

        /// <summary>
        /// 作为结束点位的任务数量
        /// </summary>
        public int EndCellTaskCount { get; set; }

        /// <summary>
        /// 总任务数量
        /// </summary>
        public int TotalTaskCount { get; set; }

        /// <summary>
        /// 任务列表（简要信息）
        /// </summary>
        public List<TaskBriefInfo> Tasks { get; set; }

        public CellTaskExistResultDto()
        {
            Tasks = new List<TaskBriefInfo>();
        }
    }

    /// <summary>
    /// 任务简要信息
    /// </summary>
    public class TaskBriefInfo
    {
        /// <summary>
        /// 任务ID
        /// </summary>
        public int TaskId { get; set; }

        /// <summary>
        /// 任务类型
        /// </summary>
        public string ManageTypeCode { get; set; }

        /// <summary>
        /// 任务状态
        /// </summary>
        public string ManageStatus { get; set; }

        /// <summary>
        /// 托盘条码
        /// </summary>
        public string StockBarcode { get; set; }

        /// <summary>
        /// 开始点位编码
        /// </summary>
        public string StartCellCode { get; set; }

        /// <summary>
        /// 结束点位编码
        /// </summary>
        public string EndCellCode { get; set; }

        /// <summary>
        /// 该点位在任务中的角色（StartCell=起始点位, EndCell=结束点位）
        /// </summary>
        public string CellRole { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public string CreationTime { get; set; }
    }
}

