using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;

namespace WarehouseManagement.AllocWall
{
    public class AllocWallChannel : Entity<int>
    {
        public int ChannelID { get; set; }          //通道连接ID
        public string ControllerIP { get; set; }    //控制器IP地址
        public int ChannelPort { get; set; }        //通道端口，一个通道IP，包含4001/4002/4003三个端口，4001/4002一般用于连接标签灯，4003用于控制器屏幕，声音和灯带的连接
        public int IsAvailable { get; set; }        //该通道是否可用，只有连接上的通道才能用  1：可用  0：不可用
    }
}
