using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Auditing;

namespace WarehouseManagement.AllocWall
{
    public class AllocWallTask : AuditedEntity<int>
    {
        public AllocWallTask()
        {

        }
        public AllocWallTask(byte lightPosition, LightColor lightColor, int idNumL3
            ,int idNumH3, string errInfo, bool isTurnOn, bool isTurnOff,string controllerIP, string channelPort)
        {
            LightPosition = lightPosition;
            LightColor = lightColor;
            IdNumL3 = idNumL3;
            IdNumH3 = idNumH3;
            ErrInfo = errInfo;
            IsTurnOn = isTurnOn;
            IsTurnOff = isTurnOff;
            ControllerIP = controllerIP;
            ChannelPort = channelPort;
        }
        /// <summary>
        /// 灯ID
        /// </summary>
        public byte LightPosition { get; set; }
        /// <summary>
        /// 灯的颜色
        /// </summary>
        public LightColor LightColor { get; set; }
        /// <summary>
        /// 低位数字
        /// </summary>
        public int IdNumL3 { get; set; }
        /// <summary>
        /// 高位数字
        /// </summary>
        public int IdNumH3 { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrInfo { get; set; }
        /// <summary>
        /// 是否已亮灯
        /// </summary>
        public bool IsTurnOn { get; set; }
        /// <summary>
        /// 是否已拍灯
        /// </summary>
        public bool IsTurnOff { get; set; }
        /// <summary>
        /// 分拨墙控制器IP
        /// </summary>
        public string ControllerIP { get; set; }
        /// <summary>
        /// 分拨墙控制器端口
        /// </summary>
        public string ChannelPort { get; set; }


    }
}
