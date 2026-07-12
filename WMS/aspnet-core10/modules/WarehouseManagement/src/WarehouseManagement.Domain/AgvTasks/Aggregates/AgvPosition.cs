using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;


namespace WarehouseManagement.AgvTasks.Aggregates
{
    public class AgvPosition :  Entity<int>
    {
        /// <summary>
        /// 出入库任务表
        /// </summary>
        private AgvPosition()
        {

        }
        public AgvPosition(int agvTaskId, string _positionCode, string _type)
        {
            AgvTaskId=agvTaskId;
            positionCode=_positionCode;
            type= _type;
        }
        public int AgvTaskId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string positionCode { get; set; }
        /// <summary>
        /// 位置类型
        /// </summary>
        public string type { get; set; }

    }
}
