using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.PreCallTasks
{
    /// <summary>
    /// 预叫料任务状态
    /// </summary>
    public enum PreCallTaskStatus
    {
        /// <summary>
        /// 待执行
        /// </summary>
        WaitingExecute = 0,
        /// <summary>
        /// 执行中
        /// </summary>
        Executing = 1,
        /// <summary>
        /// 已完成
        /// </summary>
        Completed = 2
    }
}

