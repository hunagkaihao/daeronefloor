using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.StockTasks
{
    //达尔物料状态
    public enum MaterialStatus
    {
        //待检
        WaiCheck,
        //合格
        CheckOK,
        //让步接收
        Concession,
        //异常
        Abnormal,
        //退货
        Rejected,
        //热处理完工
        HeatTreatmentComplete,
        //基准面完工
        ReferencePlaneComplete,
    }
}
