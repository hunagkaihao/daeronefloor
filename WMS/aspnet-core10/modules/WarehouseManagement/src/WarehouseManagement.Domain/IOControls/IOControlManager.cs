using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using WarehouseManagement.IOControls;
using WarehouseManagement.StockTasks;
using WarehouseManagement.StockTasks.Aggregates;

namespace WarehouseManagement.IOControls
{
    public class IOControlManager : IOControlDomainService
    {
        private readonly IIOControlRepository _iOControlRepository;
        private readonly StockTaskManager _stockTaskManager;
        //private readonly IDistributedCache<IOControl> _cache;//设置缓存

        //    public IOControlManager(
        //IIOControlRepository IOControlRepository,
        //IDistributedCache<IOControlDto> cache)
        //    {
        //        _IOControlRepository = IOControlRepository;
        //        _cache = cache;
        //    }

        public IOControlManager(
            IIOControlRepository iOControlRepository, StockTaskManager stockTaskManager)
        {
            _iOControlRepository = iOControlRepository;
            _stockTaskManager= stockTaskManager;
        }

        /// <summary>
        /// 创建字典类型
        /// </summary>
        /// <param name="code"></param>
        /// <param name="displayText"></param>
        /// <param name="description"></param>
        public Task<IOControl> CreateAsync(StockTask stockTask, string startCellCode, string endCellCode)
        {
            var entity = new IOControl(stockTask, startCellCode, endCellCode);
            return _iOControlRepository.InsertAsync(entity);
        }


        public async Task DeleteAsync(int iOControlId)
        {
            var entity = await _iOControlRepository.FindByIdAsync(iOControlId);
            if (entity == null)
                throw new UserFriendlyException(message: "物品不存在");
            await _iOControlRepository.DeleteAsync(entity);
        }

        public async Task DeleteByTaskIdAsync(int stockTaskId)
        {
            var entity = await _iOControlRepository.FindAsync(i=>i.ManageId== stockTaskId);
            if (entity == null)
            {
                return;
                //throw new UserFriendlyException(message: "控制任务不存在");
            }
            await _iOControlRepository.DeleteAsync(entity);
        }
        public async Task CancelDeleteByTaskIdAsync(int stockTaskId,StockTask stockTask)
        {
            var entity = await _iOControlRepository.FindAsync(i => i.ManageId == stockTaskId);
            if (entity == null)
            {
                return;
                //throw new UserFriendlyException(message: "控制任务不存在");
            }
            //只有任务未执行时，状态为7，才能进行任务取消
            if (entity.ControlStatus == ControlStatus.Control_Readed)
            {
                //给wcs发送任务取消申请
                entity.ControlStatus = ControlStatus.TaskDeleteRequest;
                await _iOControlRepository.UpdateAsync(entity);

                //stockTask.ManageStatus = ManageStatus.TaskDeleteRequest;
                //this._manageMainRepository.Update(manage);
                await _stockTaskManager.SetAsStatusAsync(stockTaskId, ManageStatus.TaskDeleteRequest);
                return;
                ////记录日志
                //_logger.Warn("用户:" + _userManager.GetUserById(_session.GetUserId()).UserName + "  进行了WCS任务取消申请，任务ID：" + mainId.ToString() + "  方法名:" + System.Reflection.MethodBase.GetCurrentMethod().Name);
                //return true;
            }
            else
            {
                throw new UserFriendlyException("操作失败", "任务" + stockTaskId.ToString() + "任务已经下发给WCS,请先处理WCS任务!");
            }
            await _iOControlRepository.DeleteAsync(entity);
        }
        public async Task<IOControl> UpdateAsync(int id, string iOControlCode, string iOControlType)
        {
            var entity = await _iOControlRepository.FindByIdAsync(id);
            if (entity == null)
                throw new UserFriendlyException(message: "物品不存在");
            entity.Update(iOControlCode, iOControlType);
            return await _iOControlRepository.UpdateAsync(entity);
        }


        public async Task MonitorStatusAsync()
        {
            //sResult = string.Empty;

            List<IOControl> ioLists = null;
            try
            {
                ioLists = await this._iOControlRepository.GetListAsync();
            }
            catch
            {
                throw new UserFriendlyException("控制任务为空");
            }
            if (ioLists.Count == 0)
            {
                ////必须使用GetAllList()  使用getAll会报注入错误
                //List<PlanMain> plans = this._planMainRepository.GetAllList(x => x.PlanStatus == Enums.PLAN_MAIN_STATUS.Executing.ToString());
                //foreach (PlanMain plan in plans)
                //{
                //    plan.PlanStatus = Enums.PLAN_MAIN_STATUS.Finish.ToString();
                //    _planMainRepository.Update(plan);
                //}
            }
            //遍历所有控制任务
            foreach (IOControl mIO_CONTROL in ioLists)
            {
                //判断是否空值
                if (!String.IsNullOrEmpty(mIO_CONTROL.ControlStatus.ToString()))
                {
                    //获得任务状态 b
                    //ControlStatus enumControlStatus = (ControlStatus)System.Enum.Parse(typeof(ControlStatus), mIO_CONTROL.ControlStatus.ToString());
                    ControlStatus enumControlStatus=(ControlStatus)Enum.Parse(typeof(ControlStatus), mIO_CONTROL.ControlStatus.ToString());
                    ////获得管理任务编号
                    //ManageMain mMANAGE_MAIN = this._manageMainRepository.GetAllList(x => x.Id == mIO_CONTROL.ManageId).FirstOrDefault();

                    //if (mMANAGE_MAIN == null)
                    //    return;
                    //判断控制任务
                    switch (enumControlStatus)
                    {
                        case ControlStatus.Control_Readed:     //任务获取
                            ////设置管理任务状态为任务获取状态
                            ////boolResult = this._S_ManageService.CONTROL_CHANAGE_MANAGE_STATUS(mMANAGE_MAIN, Enum.MANAGE_STATUS.OrderCatched, mIO_CONTROL.ERROR_TEXT, out sResult);
                            //mMANAGE_MAIN.ManageStatus = Enums.MANAGE_STATUS.OrderCatched.ToString();
                            //this._manageMainRepository.Update(mMANAGE_MAIN);
                            break;

                        case ControlStatus.Runing:             //运行
                        case ControlStatus.DeviceRuning:       //堆垛机运行
                        case ControlStatus.LterRouteApply:     //申请改道
                            ////设置管理任务状态为运行状态
                            ////boolResult = this._S_ManageService.CONTROL_CHANAGE_MANAGE_STATUS(mMANAGE_MAIN, Enum.MANAGE_STATUS.Executing, mIO_CONTROL.ERROR_TEXT, out sResult);
                            //mMANAGE_MAIN.ManageStatus = Enums.MANAGE_STATUS.Executing.ToString();
                            //this._manageMainRepository.Update(mMANAGE_MAIN);
                            break;

                        case ControlStatus.TaskDelete:         //任务取消
                            //                                          //boolResult = this._S_ManageService.CONTROL_CHANAGE_MANAGE_STATUS(mMANAGE_MAIN, Enum.MANAGE_STATUS.Cancel, mIO_CONTROL.ERROR_TEXT, out sResult);
                            //                                          //mMANAGE_MAIN.ManageStatus = Enums.MANAGE_STATUS.Cancel.ToString();
                            //                                          //this._manageMainRepository.Update(mMANAGE_MAIN);
                            //                                          //进行任务取消删除
                            //this.ManageCancelIn(mIO_CONTROL.ManageId);
                            ////记录日志
                            //_logger.Warn("WCS更新任务:" + mIO_CONTROL.ManageId + "状态为： " + ControlStatus.TaskDelete.ToString());
                            break;

                        case ControlStatus.EmptyOutPut:        //堆垛机的取空处理
                        case ControlStatus.RepeatInput:        //堆垛机的送货重需要改路径处理
                        case ControlStatus.DeviceError:        //设备错误
                            //mMANAGE_MAIN.ManageStatus = Enums.MANAGE_STATUS.Error.ToString();
                            //mMANAGE_MAIN.ManageRemark = enumControlStatus.ToString() + mIO_CONTROL.ErrorText;
                            //this._manageMainRepository.Update(mMANAGE_MAIN);
                            ////记录日志
                            //_logger.Warn("WCS更新任务:" + mIO_CONTROL.ManageId + "状态为： " + ControlStatus.DeviceError.ToString());
                            break;

                        case ControlStatus.TaskAbend:          //异常完成
                            ////判断状态是否更改
                            //if (mMANAGE_MAIN.ManageStatus != Enums.MANAGE_STATUS.ExceptionComplete.ToString())
                            //{
                            //    //任务记录
                            //    mMANAGE_MAIN.ManageStatus = Enums.MANAGE_STATUS.ExceptionComplete.ToString();
                            //    mMANAGE_MAIN.ManageRemark = enumControlStatus.ToString() + mIO_CONTROL.ErrorText;
                            //    this._manageMainRepository.Update(mMANAGE_MAIN);
                            //    //记录日志
                            //    _logger.Warn("WCS更新任务:" + mIO_CONTROL.ManageId + "状态为： " + ControlStatus.TaskAbend.ToString());

                            //}
                            break;
                        case ControlStatus.TaskError:        //任务错误
                            break;
                        case ControlStatus.Finish:             //完成
                            ////完成任务
                            ////boolResult = this.CONTROL_FINISH(mIO_CONTROL.Id, out sResult);
                            ////mMANAGE_MAIN.ManageStatus = Enums.MANAGE_STATUS.Complete.ToString();
                            ////this._manageMainRepository.Update(mMANAGE_MAIN);
                            ////入库、出库 、移库分别如何处理
                            //this.ManageComplete(mIO_CONTROL.ManageId);
                            await _stockTaskManager.SetAsCompletedAsync(mIO_CONTROL.ManageId);
                            ////记录日志
                            //_logger.Warn("WCS更新任务:" + mIO_CONTROL.ManageId + "状态为： " + ControlStatus.Finish.ToString());
                            break;

                        case ControlStatus.Executing:   //正在执行
                            //if (mMANAGE_MAIN.ManageStatus != Enums.MANAGE_STATUS.Executing.ToString())
                            //{
                            //    mMANAGE_MAIN.ManageStatus = Enums.MANAGE_STATUS.Executing.ToString();
                            //    this._manageMainRepository.Update(mMANAGE_MAIN);
                            //    //记录日志
                            //    _logger.Warn("WCS更新任务:" + mIO_CONTROL.ManageId + "状态为： " + ControlStatus.Executing.ToString());
                            //}
                            break;
                        case ControlStatus.StationDoorOpen:   //站台柜门打开
                            //if (mMANAGE_MAIN.ManageStatus != Enums.MANAGE_STATUS.StationOpen.ToString())
                            //{
                            //    mMANAGE_MAIN.ManageStatus = Enums.MANAGE_STATUS.StationOpen.ToString();
                            //    this._manageMainRepository.Update(mMANAGE_MAIN);
                            //}
                            break;
                        case ControlStatus.StationDoorClose:   //站台柜门关闭
                            //if (mMANAGE_MAIN.ManageStatus != Enums.MANAGE_STATUS.StationClose.ToString())
                            //{
                            //    mMANAGE_MAIN.ManageStatus = Enums.MANAGE_STATUS.StationClose.ToString();
                            //    this._manageMainRepository.Update(mMANAGE_MAIN);
                            //}
                            break;
                        case ControlStatus.CabinetWait:   // 密集柜任务下达
                            //if (mMANAGE_MAIN.ManageStatus != Enums.MANAGE_STATUS.CabinetWait.ToString())
                            //{
                            //    mMANAGE_MAIN.ManageStatus = Enums.MANAGE_STATUS.CabinetWait.ToString();
                            //    this._manageMainRepository.Update(mMANAGE_MAIN);
                            //}
                            break;
                        case ControlStatus.CabinetComplete:   //密集柜任务完成
                            //if (mMANAGE_MAIN.ManageStatus != Enums.MANAGE_STATUS.CabinetComplete.ToString())
                            //{
                            //    mMANAGE_MAIN.ManageStatus = Enums.MANAGE_STATUS.CabinetComplete.ToString();
                            //    this._manageMainRepository.Update(mMANAGE_MAIN);
                            //}
                            break;
                        case ControlStatus.RobotWait:   //机械手任务下达
                            //if (mMANAGE_MAIN.ManageStatus != Enums.MANAGE_STATUS.RobotWait.ToString())
                            //{
                            //    mMANAGE_MAIN.ManageStatus = Enums.MANAGE_STATUS.RobotWait.ToString();
                            //    this._manageMainRepository.Update(mMANAGE_MAIN);
                            //}
                            break;
                        case ControlStatus.RobotComplete:   //机械手任务下达
                            //if (mMANAGE_MAIN.ManageStatus != Enums.MANAGE_STATUS.RobotComplete.ToString())
                            //{
                            //    mMANAGE_MAIN.ManageStatus = Enums.MANAGE_STATUS.RobotComplete.ToString();
                            //    this._manageMainRepository.Update(mMANAGE_MAIN);
                            //}
                            break;
                    }
                }
            }
            Console.WriteLine($"MonitorStatus 测试- {DateTime.Now}");
           //return Task.CompletedTask;
        }




    }
}
