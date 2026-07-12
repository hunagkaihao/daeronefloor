using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Uow;
using WarehouseManagement.Cells;
using WarehouseManagement.StorageBoxs.Aggregates;
using System.Net.Http;
using Lion.AbpPro.Extension.Customs.Http;
using Serilog;
using WarehouseManagement.ERPApis.Dto;
using WarehouseManagement.Goodss;
using WarehouseManagement.TestSites;
using WarehouseManagement.Plans;
using WarehouseManagement.StorageBoxs;

namespace WarehouseManagement.ERPApis
{
    public class ERPApiManager : ERPApiDomainService
    {
        private readonly GoodsManager _goodsManager;
        private readonly PlanManager _planManager;
        private readonly StorageBoxManager _storageBoxManager;
        private readonly CellManager _cellManager;


        //private readonly IDistributedCache<AgvTask> _cache;//设置缓存

        //    public AgvTaskManager(
        //IAgvTaskRepository AgvTaskRepository,
        //IDistributedCache<AgvTaskDto> cache)
        //    {
        //        _AgvTaskRepository = AgvTaskRepository;
        //        _cache = cache;
        //    }

        public ERPApiManager(
            GoodsManager goodsManager,
            StorageBoxManager storageBoxManager,
            CellManager cellManager,
            PlanManager planManager)
        {
            _goodsManager = goodsManager;
            _planManager = planManager;
            _storageBoxManager = storageBoxManager;
            _cellManager = cellManager;
        }
        /// <summary>
        /// 获取WMS中的物料库存
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<List<WMSGoodsOutDto>> GetWMSStocksAsync(List<WMSGoodsDto> input)
        {
            var goodsCodes = input.Select(s=>s.GoodsCode).ToList();
            var goodsList = await _goodsManager.GetByCodeListAsync(goodsCodes);
            var goodsIds = goodsList.Select(s => s.Id).ToList();
            var goodsStocks= await _storageBoxManager.GetBoxDetailsByGoodsIdListAsync(goodsIds);
            var boxIds = goodsStocks.Select(s => s.StorageBoxId).Distinct().ToList();
            var boxs = await _storageBoxManager.GetListByIdsAsync(boxIds);
            var cellIds = boxs.Select(s => s.CellId).Distinct().ToList();
            var cells = await _cellManager.GetListByIdsAsync(cellIds);
            var queryResult = from boxDetail in goodsStocks
                    join goods in goodsList on boxDetail.GoodsId equals goods.Id
                    join box in boxs on boxDetail.StorageBoxId equals box.Id
                    join cellTemp in cells on box.CellId equals cellTemp.Id into sc
                    from cell in sc.DefaultIfEmpty()
                    select new { boxDetail, goods, box, cell };
            var wmsGoodsOuts = queryResult.Select(x =>
            {
                var wmsGoodsOutDtos = new WMSGoodsOutDto();
                wmsGoodsOutDtos.GoodsCode = x.goods.GoodsCode;
                wmsGoodsOutDtos.GoodsName= x.goods.GoodsName;
                wmsGoodsOutDtos.GoodsBatchNo =x.boxDetail.GoodsBatchNo;
                wmsGoodsOutDtos.BoxCode = x.box.StorageBoxBarcode;
                wmsGoodsOutDtos.Quantity = x.boxDetail.Quantity;
                wmsGoodsOutDtos.CellCode = x.cell?.CellCode ;
                return wmsGoodsOutDtos;
            }).ToList();
            return wmsGoodsOuts;
        }
        /// <summary>
        /// 申请WMS出库
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task ApplyStockOutAsync(ApplyStockOutInput input)
        {
            await _planManager.CreateAsync(input.PlanTypeCode, input.PlanBillNo,input.PlanBillDate,input.PlanCreater
                ,input.PlanPriority,input.PlanExecuteType,input.PlanRemark,input.Goodss);
           
        }
        /// <summary>
        /// 申请WMS入库
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task ApplyStockInAsync(ApplyStockInInput input)
        {
            return Task.CompletedTask;
        }





    }
}
