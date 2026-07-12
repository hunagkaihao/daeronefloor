using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using WarehouseManagement.Checks.Aggregates;
using WarehouseManagement.StorageBoxs.Aggregates;
using WarehouseManagement.StockTasks.Aggregates;
using Check = WarehouseManagement.Checks.Aggregates.Check;
using Volo.Abp.Uow;
using WarehouseManagement.StockTasks;
using WarehouseManagement.Cells;
using WarehouseManagement.StorageBoxs;

namespace WarehouseManagement.Checks
{
    public class CheckManager : CheckDomainService
    {
        private readonly ICheckRepository _checkRepository;
        private readonly ICheckDetailRepository _checkDetailRepository;
        private readonly StockTaskManager _stockTaskManager;
        private readonly CellManager _cellManager;
        private readonly StorageBoxManager _storageBoxManager;

        //private readonly IDistributedCache<Check> _cache;//设置缓存

        //    public CheckManager(
        //ICheckRepository CheckRepository,
        //IDistributedCache<CheckDto> cache)
        //    {
        //        _CheckRepository = CheckRepository;
        //        _cache = cache;
        //    }

        public CheckManager(
            ICheckRepository checkRepository, StockTaskManager stockTaskManager, CellManager cellManager
            , StorageBoxManager storageBoxManager, ICheckDetailRepository checkDetailRepository)
        {
            _checkRepository = checkRepository;
            _stockTaskManager = stockTaskManager;
            _cellManager = cellManager;
            _storageBoxManager = storageBoxManager;
            _checkDetailRepository = checkDetailRepository;

        }

        /// <summary>
        /// 按区域创建盘点计划
        /// </summary>
        /// <param name="areaCode"></param>
        /// <returns></returns>
        public Task<Check> CreateByAreaCodeAsync(string areaCode)
        {
            var entity = new Check(areaCode);
            //foreach (var item in storageBoxDetails)
            //{
            //    entity.AddDetail(item.Id,item.GoodsId, item.Quantity, null);
            //}
            return _checkRepository.InsertAsync(entity);
        }

        /// <summary>
        /// 执行盘点计划
        /// </summary>
        /// <param name="checkId"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        [UnitOfWork]
        public async Task<bool> SetAsExecutingAsync(int checkId)
        {
            bool bResult = true;
            //?判断是否存在出入库任务
            if (await _stockTaskManager.ExistInOutManage())
            {
                throw new UserFriendlyException( "盘点计划下达过程中不允许有托盘的出入库任务!");
            }
            try
            {
                Check mCheckMain = await _checkRepository.FindByIdAsync(checkId);
                //20220422 避免同一盘点计划，多次下达。
                if (mCheckMain.CheckStatus != CheckStatus.Waiting)
                {
                    throw new UserFriendlyException("计划不能重复下达!");
                }
                if (mCheckMain.CheckType == CheckType.AnnualCheck)
                {
                    ////创建年度盘点明细 
                    //List<string> rfids = this.GetRfids(checkId);

                    //if (rfids.Count > 0)
                    //{
                    //    foreach (string rfid in rfids)
                    //    {

                    //        this.ManageCreateCheck(checkId, rfid);
                    //    }
                    //}

                    //mCheckMain.BeginTime = DateTime.Now.ToString();
                    //mCheckMain.CheckStatus = CheckStatus.Executing;
                    //await _checkRepository.UpdateAsync(mCheckMain);

                }
                else if (mCheckMain.CheckType == CheckType.AreaCodeAuto)
                {

                    //获取区域所在的库位列表
                    List<Cell> cells = await _cellManager.GetCellsByAreaCode(mCheckMain.AreaCode);
                    //创建盘点清单
                    //List<CheckDetail> checkDetails = new List<CheckDetail>();
                    Cell endCell = await _cellManager.GetByCodeAsync("12002");
                    
                    if (cells.Count > 0)
                    {
                        //foreach (int cId in cellids)
                        for (int i = 0; i < cells.Count; i++)
                        {
                            StorageBox box = await _storageBoxManager.GetByCellIdAsync(cells[i].Id);
                            if (box != null)
                            {
                                if (box.Details.Count > 0)
                                {
                                    await _stockTaskManager.CreateCheckOutAsync(checkId, box, cells[i].Id, endCell.Id, cells[i].CellCode,endCell.CellCode);
                                    foreach (StorageBoxDetail detail in box.Details)
                                    {
                                        CheckDetail checkDetail = new CheckDetail(checkId, box.StorageBoxBarcode, cells[i].CellName
                                            , detail.GoodsId, detail.Quantity);
                                        mCheckMain.Details.Add(checkDetail);
                                    }

                                }
                            }
                        }
                    }
                    mCheckMain.BeginTime = DateTime.Now.ToString();
                    mCheckMain.CheckStatus = CheckStatus.Executing;
                    await _checkRepository.UpdateAsync(mCheckMain,true);
                }
                ////20220423记录日志
                //_logger.Warn("用户:" + _userManager.GetUserById(_session.GetUserId()).UserName + "下达了盘点计划，ID:" + mCheckMain.Id.ToString() + "  方法名:" + System.Reflection.MethodBase.GetCurrentMethod().Name);
                return bResult;
            }
            catch (Exception ex)
            {
                var exceptionClassName = ex.GetType().ToString();
                //如果是自定义异常，则使用原抛出
                if (!exceptionClassName.Contains("UserFriendlyException"))
                {
                    throw new UserFriendlyException("下达任务失败!" + ex.ToString());
                }
                else
                {
                    throw;
                }
            }
        }

        /// <summary>
        /// 删除盘点计划
        /// </summary>
        /// <param name="checkId"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        [UnitOfWork]
        public async Task DeleteAsync(int checkId)
        {
            var entity = await _checkRepository.FindByIdAsync(checkId);
            if (entity == null)
                throw new UserFriendlyException(message: "盘点计划不存在");
            if (entity.CheckStatus == CheckStatus.Waiting)
            {
                await _checkRepository.DeleteAsync(entity);
            }
            if (entity.CheckStatus == CheckStatus.Executing)
            {
                if (entity.Details.Any(x => x.ManageId != 0))
                {
                    throw new UserFriendlyException(message: "盘点计划已执行，不能取消");                    
                }
                else
                {
                    await _checkDetailRepository.DeleteAsync(x=>x.CheckId== checkId);
                    await _checkRepository.DeleteAsync(entity, true);
                }
            }
            else
            {
                throw new UserFriendlyException(message: "当前状态不能取消");
            }
        }
        /// <summary>
        /// 更新实盘数量
        /// </summary>
        /// <param name="checkDetailId"></param>
        /// <param name="realAmount"></param>
        /// <returns></returns>
        public async Task UpdateRealAmountAsync(int checkDetailId,decimal realAmount,string checker)
        {
           CheckDetail checkDetail=await  _checkDetailRepository.FindAsync(x => x.Id == checkDetailId);
            checkDetail.RealAmount_1 = realAmount;
            checkDetail.ProfitLossAmount = checkDetail.Account - realAmount;
            checkDetail.Checker = checker;
            await _checkDetailRepository.UpdateAsync(checkDetail);
        }

    }
}
