using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.AgvTasks.Dto
{
    public class YongYouReqDto
    {
        public TransvouchDto transvouch { get; set; }

        public YongYouReqDto()
        {
            transvouch = new TransvouchDto();
        }
    }
}
