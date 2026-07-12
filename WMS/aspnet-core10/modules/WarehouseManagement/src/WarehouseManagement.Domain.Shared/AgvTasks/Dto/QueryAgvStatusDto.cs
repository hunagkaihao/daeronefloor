using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WarehouseManagement.AgvTasks.Dto
{
    public class QueryAgvStatusDto
    {
        public QueryAgvStatusDto(string reqCode, string mapCode)
        {
            ReqCode = reqCode;
            ReqTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            ClientCode = "TTWMS";
            MapCode = mapCode;
        }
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
        /// 地图编码
        /// </summary>
        public string MapCode { get; set; }



    }
}
