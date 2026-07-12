using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.AgvTasks.Dto
{
    public class YongYouLoginResDto
    {
        public string Errcode { get; set; }
        public string Errmsg { get; set; }
        public YongYouTokenDto Token { get; set; }
    }
}
