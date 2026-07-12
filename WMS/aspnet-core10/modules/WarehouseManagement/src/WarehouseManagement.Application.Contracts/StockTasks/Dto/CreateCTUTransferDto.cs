using System;
using System.Collections.Generic;
using System.Text;

namespace WarehouseManagement.StockTasks.Dto
{
    /// <summary>
    /// 创建CTU移库任务DTO
    /// </summary>
    public class CreateCTUTransferDto
    {
        /// <summary>
        /// 容器条码（必填）
        /// </summary>
        public string BoxCode { get; set; }
        
        /// <summary>
        /// 空箱编号（可选，用于空满交换任务）
        /// </summary>
        public string EmptyBoxCode { get; set; }
    }
}

