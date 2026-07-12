using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.StockTasks.Dto
{
    public class ChangeMaterialStatusDto
    {
        //任务号
        //public string TaskId { get; set; }
        //料号
        public string GoodsCode { get; set; }
        //批号
        public string BatchNumber { get; set; }
        //供应商
        public string Supplier { get; set; }
        //工序状态
        public string ProcessStatus { get; set; }
        //物料状态
        public string MaterialStatus { get; set; }
    }
}
