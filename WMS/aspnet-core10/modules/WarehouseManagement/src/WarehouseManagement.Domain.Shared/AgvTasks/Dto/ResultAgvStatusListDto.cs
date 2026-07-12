using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WarehouseManagement.AgvTasks.Dto
{
    public class ResultAgvStatusListDto
    {
        public ResultAgvStatusListDto()
        {

        }
        //public ResultAgvStatusListDto(string code, string message, string reqCode)
        //{
        //    Code = code;
        //    Message = message;
        //    ReqCode = reqCode;
        //}
        /// <summary>
        /// 机器人编号
        /// </summary>
        public string RobotCode { get; set; }
        /// <summary>
        /// 机器人方向
        /// </summary>
        public string RobotDir { get; set; }
        /// <summary>
        /// 机器人IP
        /// </summary>
        public string RobotIp { get; set; }
        /// <summary>
        /// 机器人电量, 范围: 0-100
        /// </summary>
        public string Battery { get; set; }
        /// <summary>
        /// 机器人 x 坐标
        /// </summary>
        public string PosX { get; set; }
        /// <summary>
        /// 机器人 y 坐标
        /// </summary>
        public string PosY { get; set; }
        /// <summary>
        /// 机器人所在地图
        /// </summary>
        public string MapCode { get; set; }
        /// <summary>
        /// 机器人当前速度, 单位:        mm/s
        /// </summary>
        public string Speed { get; set; }
        /// <summary>
        /// 机器人状态
        /// </summary>
        public string Status { get; set; }
        /// <summary>
        /// 是否已被排除，被排除        后不接受新任务（ 1-排除， 0-正常）
        /// </summary>
        public string ExclType { get; set; }
        /// <summary>
        /// 是否暂停 0-否 1-是
        /// </summary>
        public string Stop { get; set; }
        /// <summary>
        /// 是否在线
        /// </summary>
        public string Online { get; set; }
        /// <summary>
        /// 背货架的编号
        /// </summary>
        public string PodCode { get; set; }
        /// <summary>
        /// 背货架的方向
        /// </summary>
        public string PodDir { get; set; }
        /// <summary>
        /// 执行路径,单位是毫米
        /// </summary>
        public string[] Path { get; set; }
        /// <summary>
        /// 时间戳
        /// </summary>
        public string Timestamp { get; set; }

    }
}
