using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.StockTasks
{
    //达尔物料工序
    public enum ProcessStatus
    {
        //来料
        Incoming,
        //热处理
        HeatTreatment,
        //基准面
        ReferencePlane,
    }
}
