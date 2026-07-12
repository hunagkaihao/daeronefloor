using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.IOControls
{
    public enum ControlStatus
    {
        /// <summary>
        /// 等待
        /// </summary>
        Wait = 0,
        /// <summary>
        /// 设备错误
        /// </summary>
        DeviceError = 3,
        /// <summary>
        /// 调度已经获取任务
        /// </summary>
        Control_Readed = 7,
        /// <summary>
        /// 开始运行
        /// </summary>
        Runing = 10,
        /// <summary>
        /// 堆垛机运行
        /// </summary>
        DeviceRuning = 11,
        /// <summary>
        /// 调度申请改道
        /// </summary>
        LterRouteApply = 30,
        /// <summary>
        /// 管理答复改道申请
        /// </summary>
        LterRouteReplay = 40,
        /// <summary>
        /// 站台柜门打开
        /// </summary>
        StationDoorOpen = 50,
        /// <summary>
        /// 站台柜门关闭
        /// </summary>
        StationDoorClose = 55,

        /// <summary>
        /// 密集柜OPEN任务下达等待
        /// </summary>
        CabinetWait = 60,
        /// <summary>
        /// 密集柜Open任务完成
        /// </summary>
        CabinetComplete = 65,
        /// <summary>
        /// 机械手取放货命令已下达
        /// </summary>
        RobotWait = 70,
        /// <summary>
        /// 机械手取放货命令已完成
        /// </summary>
        RobotComplete = 75,
        /// <summary>
        /// 请求分配库位
        /// </summary>
        ApplyAllocateCell = 100,
        /// <summary>
        /// 请求分配成功
        /// </summary>
        AllocateCellSuccess = 101,
        /// <summary>
        /// 请求分配失败
        /// </summary>
        AllocateCellFail = 102,

        /// <summary>
        /// 等待分配 存在出库任务
        /// </summary>
        AllocateCellWait = 103,


        /// <summary>
        /// 判断是否需要移库
        /// </summary>
        IsRearCellMove = 120,
        /// <summary>
        /// 直接出
        /// </summary>
        ImmediateOut = 121,
        /// <summary>
        /// 移库
        /// </summary>
        WaitNearCellMove = 122,

        /// <summary>
        /// 等待近叉出库任务先执行
        /// </summary>
        WaitNearCellOut = 123,
        /// <summary>
        /// 任务删除申请
        /// </summary>
        TaskDeleteRequest = 895,
        /// <summary>
        /// 任务被删除
        /// </summary>
        TaskDelete = 900,
        /// <summary>
        /// 堆垛机的取空处理
        /// </summary>
        EmptyOutPut = 980,
        /// <summary>
        /// 堆垛机的送货重需要改路径处理
        /// </summary>
        RepeatInput = 970,
        /// <summary>
        /// 异常完成
        /// </summary>
        TaskAbend = 990,
        /// <summary>
        /// 强制完成申请
        /// </summary>
        CompeleteRequest = 995,
        /// <summary>
        /// 任务错误
        /// </summary>
        TaskError = 998,
        /// <summary>
        /// 任务完成
        /// </summary>
        Finish = 999,


        Executing = 1000
    }
}
