using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WarehouseManagement.AgvTasks.Dto
{
    public class CreateAgvTaskDto
    {
        /// <summary>
        /// 任务请求编号，唯一
        /// </summary>
        public string ReqCode { get; set; }
        /// <summary>
        /// 请求时间截 格式: “yyyy-MM-dd HH:mm:ss”。
        /// </summary>
        public string ReqTime { get; set; }
        /// <summary>
        /// 客户端编号，如PDA，HCWMS等。 由RCS-2000告知上层系统
        /// </summary>
        public string ClientCode { get; set; }
        /// <summary>
        /// 令 牌 号 , 由 调 度 系 统 颁 发 。 由RCS-2000 告知上层系统
        /// </summary>
        public string TokenCode { get; set; }

        /// <summary>
        /// 任务类型，与在 RCS-2000 端配置的主任务类型编号一致。
        /// 
        /// </summary>
        public string TaskTyp { get; set; }
        /// <summary>
        /// 工作位，一般为机台或工作台位置，
        /// 与 RCS-2000 端配置的位置名称一
        /// 致, 位置名称为字母\数字\或组合, 不超过 32 位。        /// 
        /// </summary>
        public string WbCode { get; set; }
        /// <summary>
        /// 货架号
        /// </summary>
        public string PodCode { get; set; }
        /// <summary>
        /// 物料批次或货架上的物料唯一编码,生成任务单时,货架与物料直接绑定时使用. 
        /// （通过同时传 podCode 和materialLot 来 绑 定 或 通 过positionCode 找到位置上的货架和materialLot 来绑定）
        /// </summary>
        public string MaterialLot { get; set; }
        /// <summary>
        /// 站点集合
        /// </summary>
        public string[] UserCallCodePath { get; set; }


    }
}
