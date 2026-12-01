using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Uow;
using WarehouseManagement.Cells;
using WarehouseManagement.ERPApis.Dto;
using WarehouseManagement.Goodss;
using WarehouseManagement.Goodss.Aggregates;
using WarehouseManagement.Plans;
using WarehouseManagement.Plans.Aggregates;
using WarehouseManagement.Shelfs;
using WarehouseManagement.StockTasks;
using WarehouseManagement.StockTasks.Aggregates;
using WarehouseManagement.StorageBoxs.Aggregates;
using WarehouseManagement.TestSites;

namespace WarehouseManagement.StorageBoxs
{
    public class StorageBoxManager : StorageBoxDomainService
    {
        private readonly IStorageBoxRepository _storageBoxRepository;
        private readonly IStorageBoxDetailRepository _storageBoxDetailRepository;
        private readonly IContainerTypeRepository _containerTypeRepository;
        private readonly GoodsManager _goodsManager;
        private readonly CellManager _cellManager;
        //private readonly IDistributedCache<StorageBox> _cache;//设置缓存

        //    public StorageBoxManager(
        //IStorageBoxRepository StorageBoxRepository,
        //IDistributedCache<StorageBoxDto> cache)
        //    {
        //        _StorageBoxRepository = StorageBoxRepository;
        //        _cache = cache;
        //    }

        public StorageBoxManager(
            IStorageBoxRepository storageBoxRepository,
            IStorageBoxDetailRepository storageBoxDetailRepository,
            IContainerTypeRepository containerTypeRepository,
            ShelfManager shelfManager,
            CellManager cellManager,
            GoodsManager goodsManager
            )
        {
            _storageBoxRepository = storageBoxRepository;
            _storageBoxDetailRepository = storageBoxDetailRepository;
            _containerTypeRepository = containerTypeRepository;
            _goodsManager = goodsManager;
            _cellManager = cellManager;
        }

        /// <summary>
        /// 创建容器
        /// </summary>
        /// <param name="code"></param>
        /// <param name="displayText"></param>
        /// <param name="description"></param>
        public async Task<StorageBox> CreateAsync(string storageBoxName, string ctnrTyp = "1")
        {
            if (await IsExistCode(storageBoxName))
            {
                throw new UserFriendlyException(message: "料箱编码已存在");
            }
            var entity = new StorageBox(storageBoxName, ctnrTyp);
            return await _storageBoxRepository.InsertAsync(entity);
        }

        public async Task<bool> IsExistCode(string boxCode)
        {
            var box = await _storageBoxRepository.FindByBarcodeAsync(boxCode);
            if (box != null)
                return true;
            return false;
        }
        /// <summary>
        /// 批量创建
        /// </summary>
        /// <param name="storageBoxNames"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        [UnitOfWork]
        public async Task CreateManyAsync(List<string> storageBoxNames)
        {
            var existingStorageBox = await _storageBoxRepository.GetListAsync(f => storageBoxNames.Contains(f.StorageBoxBarcode));
            if (existingStorageBox.Count > 0)
            {
                throw new UserFriendlyException(message: "创建料盒/托盘失败，存在重复条码");
            }
            List<StorageBox> storageBoxes = new List<StorageBox>();
            for (int i = 0; i < storageBoxNames.Count; i++)
            {
                if (storageBoxes.Any(f => f.StorageBoxBarcode == storageBoxNames[i]))
                    throw new UserFriendlyException(message: "创建料盒/托盘失败，导入数据中存在重复条码");
                var entity = new StorageBox(storageBoxNames[i]);
                storageBoxes.Add(entity);
            }
            await _storageBoxRepository.InsertManyAsync(storageBoxes);
        }



        public async Task DeleteAsync(int storageBoxId)
        {
            var entity = await _storageBoxRepository.FindByIdAsync(storageBoxId);
            if (entity == null)
                throw new UserFriendlyException(message: "物料盒不存在");
            await _storageBoxRepository.DeleteAsync(entity);
        }
        public async Task<StorageBox> UpdateAsync(int id, string storageBoxName)
        {
            var entity = await _storageBoxRepository.FindByIdAsync(id);
            if (entity == null)
                throw new UserFriendlyException(message: "物料盒不存在");
            entity.Update(storageBoxName);
            return await _storageBoxRepository.UpdateAsync(entity);
        }
        /// <summary>
        /// 更新库存库位
        /// </summary>
        /// <param name="id"></param>
        /// <param name="storageBoxName"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        public async Task<StorageBox> UpdateStockCellAsync(string storageBoxBarcode, int cellId)
        {
            var entity = await _storageBoxRepository.FindByBarcodeAsync(storageBoxBarcode);
            if (entity == null)
                throw new UserFriendlyException(message: "物料盒不存在");
            entity.SetCell(cellId);
            return await _storageBoxRepository.UpdateAsync(entity);
        }

        public async Task<StorageBox> UpdateOutStockCellAsync(string storageBoxBarcode, int cellId, List<StockTaskDetail> stockTaskDetails)
        {
            var entity = await _storageBoxRepository.FindByBarcodeAsync(storageBoxBarcode);
            if (entity == null)
                throw new UserFriendlyException(message: "物料盒不存在");
            if (entity.CellId == 0)
            {
                entity.SetCell(cellId);
                //Log.Warning($"绑定托盘:{storageBoxBarcode}的库位为：{cellId}。方法名：{System.Reflection.MethodBase.GetCurrentMethod().Name}");
            }
            else if (entity.CellId == cellId)
            {
                entity.SetCell(0);
                //Log.Warning($"绑定托盘:{storageBoxBarcode}的库位为空。方法名：{System.Reflection.MethodBase.GetCurrentMethod().Name}");
            }
            else
            { }
            //更新库位库存
            foreach (var item in stockTaskDetails)
            {
                decimal qty = entity.Details.Find(f => f.Id == item.StorageBoxDetailId).Quantity - item.ManageListQuantity;
                if (qty > 0)
                {
                    entity.Details.Find(f => f.Id == item.StorageBoxDetailId).Quantity = qty;
                }
                else
                {
                    entity.Details.RemoveAll(f => f.Id == item.StorageBoxDetailId);
                }

            }
            return await _storageBoxRepository.UpdateAsync(entity);
        }

        public async Task<StorageBox> CreateDetailAsync(int storageBoxId,
     int goodsId, decimal quantity, string goodsBatchNo, int planListId, string goodsProperty1, string remark)
        {
            var entity = await _storageBoxRepository.FindByIdAsync(storageBoxId);
            if (entity == null)
                //throw new DataDictionaryDomainException(message: "数据字典不存在");
                throw new UserFriendlyException(message: "物料盒不存在");
            //if (entity.Details.Any(e => e.Id == storageBoxDetailId))
            //{
            //    //throw new DataDictionaryDomainException(message: $"字典项{code}已存在");
            //    throw new UserFriendlyException(message: "物料盒明细项不存在");
            //}
            entity.AddDetail(goodsId, quantity, goodsBatchNo, planListId, goodsProperty1, remark);
            return await _storageBoxRepository.UpdateAsync(entity);
        }
        //更新物料
        public async Task<bool> UpdateDetailStatusAsync(int storageBoxDetailId, int storageBoxId, string materStatus, string processStatus)
        {
            var entity = await _storageBoxRepository.FindByIdAsync(storageBoxId);
            if (entity == null)
                throw new UserFriendlyException(message: "物料盒不存在");
            var detail = entity.Details.FirstOrDefault(e => e.Id == storageBoxDetailId);
            if (null == detail)
            {
                throw new UserFriendlyException(message: "物料盒明细不存在");
            }
            detail.UpdateDetailforStatus(materStatus, processStatus);
            await _storageBoxRepository.UpdateAsync(entity);
            return true;
        }

        public async Task<StorageBox> CreateDetailByBarcodeAsync(string storageBoxBarcode,
int goodsId, decimal quantity, string goodsBatchNo, int planListId, string goodsProperty1, string remark = null)
        {
            var entity = await _storageBoxRepository.FindByBarcodeAsync(storageBoxBarcode);
            if (entity == null)
                //throw new DataDictionaryDomainException(message: "数据字典不存在");
                throw new UserFriendlyException(message: "物料盒不存在");
            //if (entity.Details.Any(e => e.Id == storageBoxDetailId))
            //{
            //    //throw new DataDictionaryDomainException(message: $"字典项{code}已存在");
            //    throw new UserFriendlyException(message: "物料盒明细项不存在");
            //}
            entity.AddDetail(goodsId, quantity, goodsBatchNo, planListId, goodsProperty1, remark);
            return await _storageBoxRepository.UpdateAsync(entity);
        }

        public async Task<StorageBox> MergeDetail(int storageBoxId)
        {
            var entity = await _storageBoxRepository.FindByIdAsync(storageBoxId);
            if (entity == null)
                throw new UserFriendlyException(message: "物料容器不存在");
            foreach (var item in entity.Details)
            {
                if (item.StorageListStatus == 0)
                {
                    entity.MergeDetail(item);
                    await _storageBoxRepository.UpdateAsync(entity, true);
                }
            }
            return entity;
        }

        public async Task<StorageBox> CreateGoodsAsync(int storageBoxId,
int goodsId, decimal quantity, string remark)
        {
            var entity = await _storageBoxRepository.FindByIdAsync(storageBoxId);
            if (entity == null)
                //throw new DataDictionaryDomainException(message: "数据字典不存在");
                throw new UserFriendlyException(message: "物料盒不存在");
            //if (entity.Details.Any(e => e.Id == storageBoxDetailId))
            //{
            //    //throw new DataDictionaryDomainException(message: $"字典项{code}已存在");
            //    throw new UserFriendlyException(message: "物料盒明细项不存在");
            //}
            entity.AddGoods(storageBoxId, goodsId, quantity, remark);
            return await _storageBoxRepository.UpdateAsync(entity);
        }
        public async Task DeleteDetailAsync(int storageBoxId, int storageBoxDetailId, string storageBoxCode)
        {

            StorageBox entity = null;
            if (storageBoxId != 0)
            {
                entity = await _storageBoxRepository.FindByIdAsync(storageBoxId, true);
            }
            else
            {
                entity = await _storageBoxRepository.FindByBarcodeAsync(storageBoxCode, true);
            }
            if (entity == null)
                throw new UserFriendlyException(message: "物料盒不存在");
            var detail = entity.Details.FirstOrDefault(e => e.Id == storageBoxDetailId);
            if (null == detail)
            {
                throw new UserFriendlyException(message: "物料盒明细不存在");
            }

            entity.Details.Remove(detail);
            await _storageBoxRepository.UpdateAsync(entity);
        }

        public async Task DeleteAllDetailAsync(int storageBoxId, string storageBoxCode)
        {

            StorageBox entity = null;
            if (storageBoxId != 0)
            {
                entity = await _storageBoxRepository.FindByIdAsync(storageBoxId, true);
            }
            else
            {
                entity = await _storageBoxRepository.FindByBarcodeAsync(storageBoxCode, true);
            }
            if (entity == null)
                throw new UserFriendlyException(message: "物料盒不存在");

            entity.Details.RemoveAll(f => f.StorageBoxId == storageBoxId);
            await _storageBoxRepository.UpdateAsync(entity);
        }

        /// <summary>
        /// 按容器条码清空库存（组盘明细 + 绑定物料），不删除容器本身；删除原因写入 Serilog。
        /// </summary>
        public async Task DeleteAllInventoryByBarcodeAsync(
            string storageBoxBarcode,
            string deleteReason,
            Guid? operatorUserId,
            string operatorUserName)
        {
            if (string.IsNullOrWhiteSpace(storageBoxBarcode))
                throw new UserFriendlyException(message: "容器编号不能为空");
            if (string.IsNullOrWhiteSpace(deleteReason))
                throw new UserFriendlyException(message: "删除原因不能为空");

            var barcode = storageBoxBarcode.Trim();
            var reason = deleteReason.Trim();

            var entity = await _storageBoxRepository.FindByBarcodeAsync(barcode, true);
            if (entity == null)
                throw new UserFriendlyException(message: "物料盒不存在");

            var detailCount = entity.Details.Count;
            var goodsCount = entity.Goodss.Count;

            Log.Information(
                "库存删除 容器={StorageBoxBarcode} 原因={DeleteReason} 组盘明细数={DetailCount} 绑定物料数={GoodsCount} 操作人Id={OperatorUserId} 操作人={OperatorUserName}",
                entity.StorageBoxBarcode,
                reason,
                detailCount,
                goodsCount,
                operatorUserId,
                operatorUserName ?? string.Empty);

            if (detailCount == 0 && goodsCount == 0)
            {
                return;
            }

            entity.Details.Clear();
            entity.Goodss.Clear();
            await _storageBoxRepository.UpdateAsync(entity);
        }

        public async Task DeleteGoodsAsync(int storageBoxId, int goodsId)
        {
            var entity = await _storageBoxRepository.FindByIdAsync(storageBoxId, true);
            if (entity == null)
                throw new UserFriendlyException(message: "物料盒不存在");
            var goods = entity.Goodss.FirstOrDefault(e => e.StorageBoxId == storageBoxId & e.GoodsId == goodsId);
            if (null == goods)
            {
                throw new UserFriendlyException(message: "物料盒明细不存在");
            }

            entity.Goodss.Remove(goods);
            await _storageBoxRepository.UpdateAsync(entity);
        }

        public async Task<StorageBox> UpdateDetailAsync(
          int storageBoxId,
          int storageBoxDetailId,
          int goodsId,
          decimal quantity,
          string goodsBatchNo,
          string testBeforeOrderNO, string testAfterOrderNO,
          string remark)
        {
            var entity = await _storageBoxRepository.FindByIdAsync(storageBoxId, true);
            if (entity == null)
                //throw new DataDictionaryDomainException(message: "数据字典不存在");
                throw new UserFriendlyException(message: "物料盒不存在");
            var detail = entity.Details.FirstOrDefault(e => e.Id == storageBoxDetailId);
            if (null == detail)
            {
                throw new UserFriendlyException(message: "物料盒明细不存在");
            }

            detail.UpdateDetail(storageBoxId, goodsId, quantity, goodsBatchNo, testBeforeOrderNO, testAfterOrderNO, remark);
            return await _storageBoxRepository.UpdateAsync(entity);
        }

        public async Task<StorageBox> UpdateGoodsAsync(
                   int storageBoxId,
                   int goodsId,
                   decimal quantity,
                   string remark)
        {
            var entity = await _storageBoxRepository.FindByIdAsync(storageBoxId, true);
            if (entity == null)
                //throw new DataDictionaryDomainException(message: "数据字典不存在");
                throw new UserFriendlyException(message: "物料盒不存在");
            var goods = entity.Goodss.FirstOrDefault(e => e.StorageBoxId == storageBoxId & e.GoodsId == goodsId);
            if (null == goods)
            {
                throw new UserFriendlyException(message: "物料盒明细不存在");
            }

            goods.Update(storageBoxId, goodsId, quantity, remark);
            return await _storageBoxRepository.UpdateAsync(entity);
        }

        public async Task<Goods> GetGoodsByBoxCodeAsync(string storageBoxCode)
        {
            var box = await _storageBoxRepository.FindByBarcodeAsync(storageBoxCode);
            if (box == null)
                return null;
            return await _goodsManager.GetByIdAsync(box.Details[0].GoodsId);
        }

        /// <summary>
        /// 通过料箱条码获取料盒信息
        /// </summary>
        /// <param name="storageBoxCode"></param>
        /// <returns></returns>
        public async Task<StorageBox> GetByBoxCodeAsync(string storageBoxCode)
        {
            return await _storageBoxRepository.FindByBarcodeAsync(storageBoxCode, true);
        }

        /// <summary>
        /// 在建单事务中检查并更新料箱并发版本。若同一料箱已被其他请求建单或移库，
        /// 旧版本的请求会在分配库位和下发任务前失败。
        /// </summary>
        public Task SaveConveyorStockInVersionAsync(StorageBox storageBox)
        {
            return _storageBoxRepository.SaveConveyorStockInVersionAsync(storageBox);
        }

        public async Task<StorageBox> GetByBoxCodeAndCreateAsync(string storageBoxCode)
        {
            StorageBox storageBox = await _storageBoxRepository.FindByBarcodeAsync(storageBoxCode, true);
            if (storageBox == null)
            {
                storageBox = await CreateAsync(storageBoxCode);
            }
            return storageBox;
        }

        public async Task<StorageBox> GetByIdAsync(int storageBoxId)
        {
            return await _storageBoxRepository.FindByIdAsync(storageBoxId, true);
        }
        /// <summary>
        /// 通过ID获取料箱明细
        /// </summary>
        /// <param name="storageBoxIds"></param>
        /// <returns></returns>
        public async Task<List<StorageBox>> GetListByIdsAsync(List<int> storageBoxIds)
        {
            return await _storageBoxRepository.GetListAsync(f => storageBoxIds.Contains(f.Id));
        }
        public async Task<StorageBox> GetByCellIdAsync(int cellId)
        {
            try
            {
                //return await _storageBoxRepository.GetAsync(x => x.CellId == cellId, true);
                return await _storageBoxRepository.FindByCellIdAsync(cellId, true);

            }
            catch (Exception)
            {

                return null;
            }

        }

        [UnitOfWork]
        public async Task<PickAssignOutputDto> PickAssignAsync(int goodsId, decimal requestQty)
        {
            var findList = await _storageBoxDetailRepository.GetListAsync(f => f.GoodsId == goodsId);
            if (findList == null)
                throw new UserFriendlyException(message: "系统中不存在该物料");
            List<PickAssignDto> returnPickAssignDtos = new List<PickAssignDto>();
            PickAssignOutputDto pickAssignOutputDto = new PickAssignOutputDto();
            //先进先出策略
            findList = findList.OrderBy(f => f.CreationTime).ToList();
            decimal assignQty = 0;
            for (int i = 0; i < findList.Count; i++)
            {
                var storagebox = await _storageBoxRepository.FindByIdAsync(findList[i].StorageBoxId);
                if (storagebox.CellId == 0)
                {
                    continue;//如果托盘未入库则不创建出库任务
                }
                var cell = await _cellManager.GetByIdAsync(storagebox.CellId);
                if (cell == null)
                {
                    throw new UserFriendlyException(message: "容器错误");
                }
                if (findList[i].Quantity >= requestQty - assignQty)
                {
                    PickAssignDto pickAssignDto = new PickAssignDto(findList[i].GoodsId, findList[i].Id, findList[i].StorageBoxId, storagebox.StorageBoxBarcode, cell.CellCode, findList[i].CreationTime, requestQty - assignQty, findList[i].GoodsBatchNo);
                    returnPickAssignDtos.Add(pickAssignDto);
                    pickAssignOutputDto.PickAssignDtoList = returnPickAssignDtos;
                    pickAssignOutputDto.Sum = requestQty;
                    return await Task.FromResult(pickAssignOutputDto);
                }
                else
                {
                    PickAssignDto pickAssignDto = new PickAssignDto(findList[i].GoodsId, findList[i].Id, findList[i].StorageBoxId, storagebox.StorageBoxBarcode, cell.CellCode, findList[i].CreationTime, findList[i].Quantity, findList[i].GoodsBatchNo);
                    returnPickAssignDtos.Add(pickAssignDto);
                    assignQty += findList[i].Quantity;
                }

            }
            pickAssignOutputDto.PickAssignDtoList = returnPickAssignDtos;
            pickAssignOutputDto.Sum = assignQty;
            return await Task.FromResult(pickAssignOutputDto);
        }

        /// <summary>
        /// 通过物料编码获取库存
        /// </summary>
        /// <param name="goodsCode"></param>
        /// <param name="goodsBatchNo"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        public async Task<List<StorageBoxDetail>> GetBoxDetailsByGoodsCodeAndBatchNoAsync(string goodsCode, string goodsBatchNo)
        {
            //获取物料基础信息
            var goods = await _goodsManager.GetByCodeAsync(goodsCode);
            if (goods == null)
                throw new UserFriendlyException(message: "物料不存在");
            //在库存表中查找物料
            return await _storageBoxDetailRepository.GetListAsync(f => f.GoodsId == goods.Id
            & f.GoodsBatchNo == goodsBatchNo);
        }
        /// <summary>
        /// 通过物料ID清单获取库存
        /// </summary>
        /// <param name="goodsIds"></param>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        public async Task<List<StorageBoxDetail>> GetBoxDetailsByGoodsIdListAsync(List<int> goodsIds)
        {
            //在库存表中查找物料
            return await _storageBoxDetailRepository.GetListAsync(f => goodsIds.Contains(f.GoodsId));
        }
        public async Task<StorageBox> UpdateAsync(StorageBox storageBox, bool autoSave = false)
        {
            //在库存表中查找物料
            return await _storageBoxRepository.UpdateAsync(storageBox, autoSave);
        }
        public async Task<StorageBoxDetail> UpdateDetailAsync(StorageBoxDetail storageBoxDetail)
        {
            //在库存表中查找物料
            return await _storageBoxDetailRepository.UpdateAsync(storageBoxDetail);
        }

        #region 容器类型相关
        public async Task<bool> IsExistCtnrTye(string ctnrCode)
        {
            var ctnr = await _containerTypeRepository.FindByCodeAsync(ctnrCode);
            if (ctnr != null)
                return true;
            return false;
        }
        /// <summary>
        /// 创建容器类型
        /// </summary>
        /// <param name="code"></param>
        /// <param name="displayText"></param>
        /// <param name="description"></param>
        public async Task<ContainerType> CreateContainerTypeAsync(string ctnrCode, string ctnrName, int length, int width, int depth)
        {
            if (await IsExistCtnrTye(ctnrCode))
            {
                throw new UserFriendlyException(message: "容器类型已存在");
            }
            var entity = new ContainerType(ctnrCode, ctnrName, length, width, depth);
            return await _containerTypeRepository.InsertAsync(entity);
        }


        public async Task<ContainerType> UpdateContainerTypeAsync(int id, string ctnrCode, string ctnrName, int length, int width, int depth)
        {
            var entity = await _containerTypeRepository.FindByIdAsync(id);
            if (entity == null)
                throw new UserFriendlyException(message: "容器类型不存在");
            entity.Update(ctnrCode, ctnrName, length, width, depth);
            return await _containerTypeRepository.UpdateAsync(entity);
        }
        public async Task DeleteContainerTypeAsync(int ctnrId)
        {
            var entity = await _containerTypeRepository.FindByIdAsync(ctnrId);
            if (entity == null)
                throw new UserFriendlyException(message: "容器类型不存在");
            await _containerTypeRepository.DeleteAsync(entity);
        }
        #endregion
    }
}
