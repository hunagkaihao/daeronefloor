using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Uow;
using WarehouseManagement.Cells;
using WarehouseManagement.Goodss;
using WarehouseManagement.Shelfs.Aggregates;
using WarehouseManagement.StorageBoxs;

namespace WarehouseManagement.Shelfs
{
    public class ShelfManager : ShelfDomainService
    {
        private readonly IShelfRepository _shelfRepository;
        //private readonly StorageBoxManager _storageBoxManager;
        private readonly IStorageBoxRepository _storageBoxRepository;
        private readonly ICellRepository _cellRepository;
        private readonly IGoodsRepository _goodsRepository;
        private readonly IShelfDetailRepository _shelfDetailRepository;
        //private readonly CellManager  _cellManager;
        //private readonly IDistributedCache<Shelf> _cache;//设置缓存

        //    public ShelfManager(
        //IShelfRepository ShelfRepository,
        //IDistributedCache<ShelfDto> cache)
        //    {
        //        _ShelfRepository = ShelfRepository;
        //        _cache = cache;
        //    }

        public ShelfManager(
            IShelfRepository shelfRepository, IStorageBoxRepository storageBoxRepository,
            IGoodsRepository goodsRepository
            , IShelfDetailRepository shelfDetailRepository
            //,            CellManager cellManager
            )
        {
            _shelfRepository = shelfRepository;
            _storageBoxRepository = storageBoxRepository;
            _goodsRepository = goodsRepository;
            _shelfDetailRepository = shelfDetailRepository;
            //_cellManager = cellManager;
        }

        /// <summary>
        /// 创建字典类型
        /// </summary>
        /// <param name="code"></param>
        /// <param name="displayText"></param>
        /// <param name="description"></param>
        public Task<Shelf> CreateAsync(string shelfCode, int maxLayerCount)
        {
            var entity = new Shelf(shelfCode, maxLayerCount);
            return _shelfRepository.InsertAsync(entity);
        }


        public async Task DeleteAsync(int shelfId)
        {
            var entity = await _shelfRepository.FindByIdAsync(shelfId);
            if (entity == null)
                throw new UserFriendlyException(message: "物料盒不存在");
            await _shelfRepository.DeleteAsync(entity);
        }
        public async Task<Shelf> UpdateAsync(int id, string shelfCode, int maxLayerCount)
        {
            var entity = await _shelfRepository.FindByIdAsync(id);
            if (entity == null)
                throw new UserFriendlyException(message: "物料盒不存在");
            entity.Update(shelfCode, maxLayerCount);
            return await _shelfRepository.UpdateAsync(entity);
        }

        [UnitOfWork]
        public async Task<Shelf> CreateDetailAsync(int shelfId,
     int stotageBoxId, string storageBoxBarcode, int layerNo)
        {
            var entity = await _shelfRepository.FindByIdAsync(shelfId);
            if (entity == null)
                //throw new DataDictionaryDomainException(message: "数据字典不存在");
                throw new UserFriendlyException(message: "料架不存在");
            var storageBoxEntity = await _storageBoxRepository.FindByBarcodeAsync(storageBoxBarcode);
            if (storageBoxEntity == null)
                throw new UserFriendlyException(message: "料箱编码错误，料箱不存在");
            if (storageBoxEntity.Details.Count > 0)
            {
                var goodsEntity = await _goodsRepository.FindByIdAsync(storageBoxEntity.Details[0].GoodsId);
                //goodsEntity.ShelfCode = entity.ShelfCode;
                await _goodsRepository.UpdateAsync(goodsEntity);
                //entity.SetTestDate(goodsEntity.Testdate.Value);
                //entity.InstrumentType = goodsEntity.InstrumentType.Value;
                entity.AddDetail(storageBoxEntity.Id, storageBoxBarcode, layerNo);
            }
            else
            {
                entity.AddDetail(storageBoxEntity.Id, storageBoxBarcode, layerNo);
            }
            return await _shelfRepository.UpdateAsync(entity);
        }
        [UnitOfWork]
        public async Task<Shelf> CreateDetailByBarcodeAsync(string shelfCode,
int stotageBoxId, string storageBoxBarcode, int layerNo)
        {
            var entity = await _shelfRepository.FindByBarcodeAsync(shelfCode);
            if (entity == null)
                //throw new DataDictionaryDomainException(message: "数据字典不存在");
                throw new UserFriendlyException(message: "料架不存在");
            var storageBoxEntity = await _storageBoxRepository.FindByBarcodeAsync(storageBoxBarcode);
            if (storageBoxEntity == null)
                throw new UserFriendlyException(message: "料箱编码错误，料箱不存在");
            if (storageBoxEntity.Details.Count > 0)
            {
                var goodsEntity = await _goodsRepository.FindByIdAsync(storageBoxEntity.Details[0].GoodsId);
                //goodsEntity.ShelfCode = entity.ShelfCode;
                await _goodsRepository.UpdateAsync(goodsEntity);
                //entity.SetTestDate(goodsEntity.Testdate.Value);
                //entity.InstrumentType = goodsEntity.InstrumentType.Value;
                entity.AddDetail(storageBoxEntity.Id, storageBoxBarcode, layerNo);
            }
            else
            {
                entity.AddDetail(storageBoxEntity.Id, storageBoxBarcode, layerNo);
            }
            return await _shelfRepository.UpdateAsync(entity);
        }

        public async Task DeleteDetailAsync(int shelfId, int shelfDetailId)
        {
            var entity = await _shelfRepository.FindByIdAsync(shelfId, true);
            if (entity == null)
                throw new UserFriendlyException(message: "料架不存在");
            var detail = entity.Details.FirstOrDefault(e => e.Id == shelfDetailId);
            if (null == detail)
            {
                throw new UserFriendlyException(message: "所选料箱不存在");
            }
            var storageBoxEntity = await _storageBoxRepository.FindByBarcodeAsync(detail.StorageBoxBarcode);
            if (storageBoxEntity == null)
                throw new UserFriendlyException(message: "料箱编码错误，料箱不存在");
            if (storageBoxEntity.Details.Count > 0)
            {
                var goodsEntity = await _goodsRepository.FindByIdAsync(storageBoxEntity.Details[0].GoodsId);
                //goodsEntity.ShelfCode = "";
                await _goodsRepository.UpdateAsync(goodsEntity);
                //entity.SetTestDate(goodsEntity.Testdate.Value);
                if (entity.Details.Count == 1)
                {
                    entity.InstrumentType = null;
                }
            }
            entity.Details.Remove(detail);
            entity.UpdateTestDate();
            await _shelfRepository.UpdateAsync(entity);
        }

        public async Task DeleteDetailByBoxCodeAsync(int shelfId, string boxCode)
        {
            var entity = await _shelfRepository.FindByIdAsync(shelfId, true);
            if (entity == null)
                throw new UserFriendlyException(message: "料架不存在");
            var detail = entity.Details.FirstOrDefault(e => e.StorageBoxBarcode == boxCode);
            if (null == detail)
            {
                throw new UserFriendlyException(message: "所选料箱不存在");
            }
            var storageBoxEntity = await _storageBoxRepository.FindByBarcodeAsync(detail.StorageBoxBarcode);
            if (storageBoxEntity == null)
                throw new UserFriendlyException(message: "料箱编码错误，料箱不存在");
            if (storageBoxEntity.Details.Count > 0)
            {
                var goodsEntity = await _goodsRepository.FindByIdAsync(storageBoxEntity.Details[0].GoodsId);
                //goodsEntity.ShelfCode = "";
                await _goodsRepository.UpdateAsync(goodsEntity);
                //entity.SetTestDate(goodsEntity.Testdate.Value);
                if (entity.Details.Count == 1)
                {
                    entity.InstrumentType = null;
                }
            }
            entity.Details.Remove(detail);
            entity.UpdateTestDate();
            await _shelfRepository.UpdateAsync(entity);
        }

        public async Task<Shelf> AllocationDestCellForCTUAsync(string cellsCodes, InstrumentType instrumentType, DateTime testDate)
        {
            //获取CTU库位的货架
            var entitys = await _shelfRepository.FindByCellCodesAsync(cellsCodes, true);
            if(entitys.Count==0)
                return null;
            //获取符合要求的库位
            //entitys[0].Details
            var entity = entitys.FindAll(e=>e.MinTestDate!=null).FindAll(e => e.InstrumentType == instrumentType & testDate <= e.MinTestDate.Value.AddDays(3)).FirstOrDefault();
            //为空时返回一个空料架
            if (null == entity)
            {
                entity = entitys.Find(e=>e.Details.Count==0);
                if (null == entity)
                return null;
            }
            
            return entity;
        }

        public async Task SetSelectedAsync(string shelfCode)
        {
            var shelf = await _shelfRepository.FindByBarcodeAsync(shelfCode);
            if (shelf == null)
                throw new UserFriendlyException(message: "库位不存在");
            shelf.SetAsSelected();
            await _shelfRepository.UpdateAsync(shelf);
        }

        public async Task SetAsEnableAsync(string shelfCode)
        {
            var shelf = await _shelfRepository.FindByBarcodeAsync(shelfCode);
            if (shelf == null)
                throw new UserFriendlyException(message: "库位不存在");
            shelf.SetAsEnable();
            await _shelfRepository.UpdateAsync(shelf);
        }
        //[UnitOfWork]
        public async Task BindToCellAsync(Cell cell, int shelfId, string shelfCode =null)
        {
            //获取货架
            Shelf shelf = null;
            if (shelfCode != null)
            {
                shelf = await _shelfRepository.FindByBarcodeAsync(shelfCode);
            }
            else
            {
                shelf = await _shelfRepository.FindByIdAsync(shelfId);
            }
            if (shelf == null)
                //throw new DataDictionaryDomainException(message: "数据字典不存在");
                throw new UserFriendlyException(message: "料架不存在");
            //更新库位状态
            //var cell= await _cellManager.UpdateShelfAsync(cellCode);
            shelf.SetCell(cell.Id, cell.CellCode);
            shelf.SetAsEnable();//更新货架状态
            await _shelfRepository.UpdateAsync(shelf);
        }
        //public async Task<Shelf> UpdateDetailAsync(
        //  int shelfId,
        //  int shelfDetailId,
        //  int goodsId,
        //  decimal quantity,
        //  string remark)
        //{
        //    var entity = await _shelfRepository.FindByIdAsync(shelfId,true);
        //    if (entity == null)
        //        //throw new DataDictionaryDomainException(message: "数据字典不存在");
        //        throw new UserFriendlyException(message: "物料盒不存在");
        //    var detail = entity.Details.FirstOrDefault(e => e.Id == shelfDetailId);
        //    if (null == detail)
        //    {
        //        throw new UserFriendlyException(message: "物料盒明细不存在");
        //    }

        //    detail.UpdateDetail(shelfId, goodsId, quantity, remark);
        //    return await _shelfRepository.UpdateAsync(entity);
        //}

        public async Task<Shelf> GetByBoxCode(string boxCode)
        {
           var shelfDetailEntity = await  _shelfDetailRepository.FindByBoxCodeAsync(boxCode);
            if (shelfDetailEntity == null)
            {
                return null;
            }
            else
            {
                return await _shelfRepository.FindByIdAsync(shelfDetailEntity.ShelfId);
            }
        }

    }
}
