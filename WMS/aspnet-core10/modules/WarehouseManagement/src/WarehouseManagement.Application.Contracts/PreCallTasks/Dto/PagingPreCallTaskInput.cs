using System;
using Lion.AbpPro.Extension.Customs.Dtos;
using WarehouseManagement.PreCallTasks;

namespace WarehouseManagement.PreCallTasks.Dto
{
    /// <summary>
    /// 分页查询预叫料任务输入
    /// </summary>
    public class PagingPreCallTaskInput : PagingBase
    {
        /// <summary>
        /// 批次号
        /// </summary>
        public string BatchNo { get; set; }

        /// <summary>
        /// 料号
        /// </summary>
        public string MaterialCode { get; set; }

        /// <summary>
        /// 容器编号
        /// </summary>
        public string ContainerCode { get; set; }

        /// <summary>
        /// 任务状态
        /// </summary>
        public PreCallTaskStatus? TaskStatus { get; set; }

        /// <summary>
        /// 开始创建时间
        /// </summary>
        public DateTime? StartCreationTime { get; set; }

        /// <summary>
        /// 结束创建时间
        /// </summary>
        public DateTime? EndCreationTime { get; set; }
    }
}

