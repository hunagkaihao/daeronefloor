using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.Shelfs
{
    public enum ShelfStatus
    {
        /// <summary>
        /// 可用
        /// </summary>
        Enable,
        /// <summary>
        /// 禁用
        /// </summary>
        Disable,
        /// <summary>
        /// 移动中
        /// </summary>
        Moving,
        /// <summary>
        /// 被锁定
        /// </summary>
        Selected,
    }
}
