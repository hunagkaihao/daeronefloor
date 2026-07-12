using Lion.AbpPro.Extension.Customs.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace WarehouseManagement.AgvTasks.Dto
{
    public class PagingAgvTaskListInput : PagingBase
    {
        /// <summary>
        /// 关键字
        /// </summary>
        public string Filter { get; set; }
        public DateTime StartCreationTime { get; set; }

        public DateTime EndCreationTime { get; set; }
        /// <summary>
        /// 任务类型
        /// </summary>
        public string AgvTaskStatus { get; set; }
    }
}
