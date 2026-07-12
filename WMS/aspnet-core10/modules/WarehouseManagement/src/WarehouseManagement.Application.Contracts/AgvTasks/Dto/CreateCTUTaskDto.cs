using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WarehouseManagement.AgvTasks.Dto
{
    public class CreateCTUTaskDto
    {
        /// <summary>
        /// 任务类型
        /// </summary>
        public string TaskTyp { get; set; }
        /// <summary>
        /// 站点集合
        /// </summary>
        public string[] UserCallCodePath { get; set; }
        /// <summary>
        /// 任务单号
        /// </summary>
        public string TaskCode { get; set; }
        ///// <summary>
        ///// CTU料箱类型
        ///// </summary>
        //public string CtnrTyp { get; set; }
        /// <summary>
        /// CTU料箱编码
        /// </summary>
        public string CtnrCode { get; set; }
        /// <summary>
        /// 拣选数量
        /// </summary>
        public int PickNum { get; set; }
        


    }
}
