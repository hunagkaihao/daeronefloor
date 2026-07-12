using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WarehouseManagement.AllocWall.Dto
{
    public class ButtonPushedDto
    {

        public byte LightPos { get; set; }

        public string ControllerIP { get; set; }

        public int ChannelPort { get; set; }

    }
}
