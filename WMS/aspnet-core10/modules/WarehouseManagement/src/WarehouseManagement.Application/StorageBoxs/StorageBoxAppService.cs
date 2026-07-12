using WarehouseManagement.StorageBoxs.Dto;
using WarehouseManagement.Permissions;
using Lion.AbpPro.Extension.Customs.Dtos;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using WarehouseManagement.StorageBoxs.Aggregates;
using Lion.AbpPro.Extension.System;
using System.Linq;
using WarehouseManagement.Goodss;
using WarehouseManagement.Cells;
using Volo.Abp.Uow;
using WarehouseManagement.Plans;
using Serilog;
using Newtonsoft.Json;

namespace WarehouseManagement.StorageBoxs
{
    //[Authorize(WarehouseManagementPermissions.StorageBoxManagement.Default)]
    public class StorageBoxAppService : WarehouseManagementAppService,
         IStorageBoxAppService //implement the IStorageBoxAppService
    {
        //private readonly IRepository<StorageBox, Guid> _storageBoxRepository;
        /// <summary>
        ///  注意 为了快速直接注入仓库层 规范上是不允许的
        ///  这里注入仓储也只是为了查询分页
        ///  如果是其他的操作全部通过对应manger进行操作
        /// </summary>
        private readonly IStorageBoxRepository _storageBoxRepository;
        private readonly StorageBoxManager _storageBoxManagement;
        private readonly IStorageBoxDetailRepository _storageBoxDetailRepository;
        private readonly GoodsManager _goodsManager;
        private readonly PlanManager _planManager;
        private readonly IGoodsRepository _goodsRepository;
        private readonly ICellRepository _cellRepository;
        private readonly CellManager _cellManager;
        private readonly AgvTasks.AgvTaskManager _agvTaskManager;
        
        public StorageBoxAppService(IStorageBoxRepository storageBoxRepository, StorageBoxManager storageBoxManagement, IStorageBoxDetailRepository storageBoxDetailRepository,
            IGoodsRepository goodsRepository, GoodsManager goodsManager, PlanManager planManager, ICellRepository cellRepository,
            CellManager cellManager, AgvTasks.AgvTaskManager agvTaskManager)
        {
            _storageBoxRepository = storageBoxRepository;
            _storageBoxManagement = storageBoxManagement;
            _storageBoxDetailRepository = storageBoxDetailRepository;
            _goodsRepository = goodsRepository;
            _cellRepository = cellRepository;
            _goodsManager = goodsManager;
            _planManager = planManager;
            _cellManager = cellManager;
            _agvTaskManager = agvTaskManager;
        }
        //[Authorize(WarehouseManagementPermissions.StorageBoxManagement.Create)]
        public async Task<StorageBoxDto> CreateAsync(CreateStorageBoxDto input)
        {
            //var storageBoxEntity = base.ObjectMapper.Map<CreateStorageBoxDto, StorageBox>(input);
            //var storageBox=  await _storageBoxRepository.InsertAsync(storageBoxEntity);
            var storageBox = await _storageBoxManagement.CreateAsync(input.StorageBoxBarcode);
            return base.ObjectMapper.Map<StorageBox, StorageBoxDto>(storageBox);
        }
        //[Authorize(WarehouseManagementPermissions.StorageBoxManagement.Create)]
        public async Task CreateManyAsync(List<CreateStorageBoxDto> inputs)
        {
            List<string> boxCodes = inputs.Select(s => s.StorageBoxBarcode).ToList();
            //var storageBoxEntity = base.ObjectMapper.Map<CreateStorageBoxDto, StorageBox>(input);
            //var storageBox=  await _storageBoxRepository.InsertAsync(storageBoxEntity);
            await _storageBoxManagement.CreateManyAsync(boxCodes);
        }

        public async Task<PagedResultDto<StorageBoxDto>> GetPagingListAsync(PagingStorageBoxListInput input)
        {

            //var result = new PagedResultDto<StorageBoxDto>();
            //var totalCount = await _storageBoxRepository.GetPagingCountAsync(input.Filter);
            //result.TotalCount = totalCount;
            //if (totalCount <= 0) return result;

            //var entities = await _storageBoxRepository.GetPagingListAsync(input.Filter, input.PageSize,
            //    input.SkipCount, false);
            //result.Items = ObjectMapper.Map<List<StorageBox>, List<StorageBoxDto>>(entities);

            //return result;

            //Get the IQueryable<Book> from the repository
            var queryable = await _storageBoxRepository.GetQueryableAsync();

            var cellQueryable = await _cellRepository.GetQueryableAsync();
            var query = from storageBox in queryable
                        join celltemp in cellQueryable on storageBox.CellId equals celltemp.Id into sc
                        from cell in sc.DefaultIfEmpty()
                        select new { storageBox, cell };

            query = query
                .WhereIf(input.Filter.IsNotNullOrWhiteSpace(), x => x.storageBox.StorageBoxBarcode.Contains(input.Filter))
                .WhereIf(input.CellCode.IsNotNullOrWhiteSpace(), x => x.cell != null && x.cell.CellCode.Contains(input.CellCode));

            //Paging
            query = query
                //.OrderBy(NormalizeSorting(input.Sorting))
                .OrderBy(f => f.storageBox.Id)
                .Skip(input.SkipCount)
                .Take(1000);
            //.Take(input.MaxResultCount);

            //Execute the query and get a list
            var queryResult = await AsyncExecuter.ToListAsync(query);

            //Convert the query result to a list of BookDto objects
            var storageBoxDtos = queryResult.Select(x =>
            {
                var storageBoxDtos = ObjectMapper.Map<StorageBox, StorageBoxDto>(x.storageBox);
                storageBoxDtos.StorageBoxBarcode = x.storageBox.StorageBoxBarcode;
                storageBoxDtos.CellCode = x.cell?.CellCode;
                return storageBoxDtos;
            }).Take(input.PageSize).ToList();

            //Get the total count with another query
            //var totalCount = await _storageBoxDetailRepository.GetCountAsync();
            var totalCount = queryResult.Count() + input.SkipCount;

            return new PagedResultDto<StorageBoxDto>(
                totalCount,
                storageBoxDtos
            );
        }

        public async Task<PagedResultDto<StorageBoxDto>> GetPagingEmptyBoxListAsync(PagingStorageBoxListInput input)
        {
            var queryable = await _storageBoxRepository.GetQueryableAsync();

            //Prepare a query to join books and authors
            var query = from storageBox in queryable
                        join celltemp in await _cellRepository.GetQueryableAsync() on storageBox.CellId equals celltemp.Id into sc
                        from cell in sc.DefaultIfEmpty()
                        where storageBox.CellId > 0 & storageBox.Details.Count == 0 & cell.CellType == CellType.CTUCell & cell.RunStatus == CellRunStatus.Enable
                            & cell.CellCode != "92-3-2" & cell.CellCode != "92-4-2"
                        select new { storageBox, cell };

            //Paging
            query = query
                //.OrderBy(NormalizeSorting(input.Sorting))
                .OrderBy(f => f.storageBox.Id)
                .Skip(input.SkipCount)
                .Take(1000);
            //.Take(input.MaxResultCount);

            //Execute the query and get a list
            var queryResult = await AsyncExecuter.ToListAsync(query);

            //Convert the query result to a list of BookDto objects
            var storageBoxDtos = queryResult.Select(x =>
            {
                var storageBoxDtos = ObjectMapper.Map<StorageBox, StorageBoxDto>(x.storageBox);
                storageBoxDtos.StorageBoxBarcode = x.storageBox.StorageBoxBarcode;
                storageBoxDtos.CellCode = x.cell?.CellCode;
                return storageBoxDtos;
            }).ToList();

            //Get the total count with another query
            //var totalCount = await _storageBoxDetailRepository.GetCountAsync();
            var totalCount = queryResult.Count() + input.SkipCount;

            return new PagedResultDto<StorageBoxDto>(
                totalCount,
                storageBoxDtos
            );
        }
        public async Task<PagedResultDto<StorageBoxDetailDto>> GetPagingDetailListAsync(
    PagingStorageBoxDetailInput input)
        {
            //var entity = await _storageBoxRepository.FindByIdAsync(input.StorageBoxId,true);
            //if (null == entity)
            //{
            //    return new PagedResultDto<PagingStorageBoxDetailOutput>(0, null);
            //}
            //var details = entity.Details
            //    .WhereIf(input.Filter.IsNotNullOrWhiteSpace(), e => (e.StorageBoxDetailRemark.Contains(input.Filter)))
            //    .OrderBy(e => e.CreationTime)
            //    .Take(input.PageSize).Skip(input.SkipCount).ToList();
            //return new PagedResultDto<PagingStorageBoxDetailOutput>(
            //    entity.Details.Count,
            //    ObjectMapper.Map<List<StorageBoxDetail>, List<PagingStorageBoxDetailOutput>>(details));

            //Get the IQueryable<Book> from the repository
            var queryable = await _storageBoxDetailRepository.GetQueryableAsync();

            //Prepare a query to join books and authors
            var query = from storageBoxDetail in queryable
                        join goods in await _goodsRepository.GetQueryableAsync() on storageBoxDetail.GoodsId equals goods.Id
                        join storageBox in await _storageBoxRepository.GetQueryableAsync() on storageBoxDetail.StorageBoxId equals storageBox.Id
                        where storageBoxDetail.StorageBoxId == input.StorageBoxId
                        select new { storageBoxDetail, goods, storageBox };

            //Paging
            query = query
                //.OrderBy(NormalizeSorting(input.Sorting))
                .OrderBy(f => f.storageBoxDetail.Id)
                .Skip(input.SkipCount)
                .Take(1000);
            //.Take(input.MaxResultCount);

            //Execute the query and get a list
            var queryResult = await AsyncExecuter.ToListAsync(query);

            //Convert the query result to a list of BookDto objects
            var storageBoxDetailDtos = queryResult.Select(x =>
            {
                var storageBoxDetailDtos = ObjectMapper.Map<StorageBoxDetail, StorageBoxDetailDto>(x.storageBoxDetail);
                storageBoxDetailDtos.StorageBoxBarcode = x.storageBox.StorageBoxBarcode;
                storageBoxDetailDtos.GoodsCode = x.goods.GoodsCode;
                storageBoxDetailDtos.GoodsName = x.goods.GoodsName;
                storageBoxDetailDtos.GoodsSpec = x.goods.GoodsSpec;
                storageBoxDetailDtos.GoodsBand = x.goods.GoodsConstProperty1;//品牌
                storageBoxDetailDtos.GoodsUnits = x.goods.GoodsUnits;//单位
                return storageBoxDetailDtos;
            }).ToList();

            //Get the total count with another query
            //var totalCount = await _storageBoxDetailRepository.GetCountAsync();
            var totalCount = queryResult.Count() + input.SkipCount;

            return new PagedResultDto<StorageBoxDetailDto>(
                totalCount,
                storageBoxDetailDtos
            );

        }

        public async Task<PagedResultDto<PagingStorageBoxGoodsOutput>> GetPagingGoodsListAsync(
PagingStorageBoxGoodsInput input)
        {
            var entity = await _storageBoxRepository.FindByIdAsync(input.StorageBoxId, true);
            var goodss = entity.Goodss
                .WhereIf(input.Filter.IsNotNullOrWhiteSpace(), e => (e.StorageBoxDetailRemark.Contains(input.Filter)))
                .OrderBy(e => e.CreationTime)
                .Take(input.PageSize).Skip(input.SkipCount).ToList();
            return new PagedResultDto<PagingStorageBoxGoodsOutput>(
                entity.Goodss.Count,
                ObjectMapper.Map<List<StorageBoxGoods>, List<PagingStorageBoxGoodsOutput>>(goodss));
        }
        /// <summary>
        /// 更新用户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        //[Authorize(WarehouseManagementPermissions.StorageBoxManagement.Update)]
        public virtual async Task<StorageBoxDto> UpdateAsync(UpdateStorageBoxDto input)
        {
            var storageBox = await _storageBoxManagement.UpdateAsync(input.Id, input.StorageBoxBarcode);
            return base.ObjectMapper.Map<StorageBox, StorageBoxDto>(storageBox);
        }
        //[Authorize(WarehouseManagementPermissions.StorageBoxManagement.Update)]
        public async Task UpdateDetailAsync(UpdateStorageBoxDetailDto input)
        {
            await _storageBoxManagement.UpdateDetailAsync(input.StorageBoxId, input.Id, input.GoodsId, input.Quantity, input.GoodsBatchNo, input.TestBeforeOrderNO, input.TestAfterOrderNO, input.StorageBoxDetailRemark);
        }
        //[Authorize(WarehouseManagementPermissions.StorageBoxManagement.Update)]
        public async Task UpdateGoodsAsync(UpdateStorageBoxGoodsDto input)
        {
            await _storageBoxManagement.UpdateGoodsAsync(input.StorageBoxId, input.GoodsId, input.Quantity, input.StorageBoxDetailRemark);
        }
        /// <summary>
        /// 删除用户
        /// </summary>
        //[Authorize(WarehouseManagementPermissions.StorageBoxManagement.Delete)]
        public virtual async Task DeleteAsync(IdIntInput input)
        {
            await _storageBoxManagement.DeleteAsync(input.Id);
            //await _storageBoxRepository.DeleteAsync(input.Id);
        }
        //[Authorize(WarehouseManagementPermissions.StorageBoxManagement.Delete)]
        public async Task DeleteDetailAsync(DeleteStorageBoxDetailInput input)
        {
            await _storageBoxManagement.DeleteDetailAsync(input.StorageBoxId, input.Id, input.StorageBoxCode);
        }
        //[Authorize(WarehouseManagementPermissions.StorageBoxManagement.Delete)]
        public async Task DeleteGoodsAsync(DeleteStorageBoxGoodsInput input)
        {
            await _storageBoxManagement.DeleteGoodsAsync(input.StorageBoxId, input.GoodsId);
        }
        //[Authorize(WarehouseManagementPermissions.StorageBoxManagement.Create)]
        public async Task CreateDetailAsync(CreateStorageDetailInput input)
        {
            await _storageBoxManagement.CreateDetailAsync(input.StorageBoxId, input.GoodsId, input.Quantity, input.GoodsBatchNo, input.PlanListId, input.GoodsProperty1, input.StorageBoxDetailRemark);
        }
        //[Authorize(WarehouseManagementPermissions.StorageBoxManagement.Create)]
        public async Task CreateDetailByBarcodeAsync(CreateStorageDetailByBarcodeInput input)
        {
            await _storageBoxManagement.CreateDetailByBarcodeAsync(input.StorageBoxBarCode, input.GoodsId, input.Quantity, input.GoodsBatchNo, input.PlanListId, input.GoodsProperty1);
        }
        //[Authorize(WarehouseManagementPermissions.StorageBoxManagement.Create)]
        public async Task CreateGoodsAsync(CreateStorageGoodsInput input)
        {
            await _storageBoxManagement.CreateGoodsAsync(input.StorageBoxId, input.GoodsId, input.Quantity, input.StorageBoxDetailRemark);
        }


        //[Authorize(WarehouseManagementPermissions.StorageBoxManagement.Create)]
        public async Task<PagedResultDto<StorageBoxDetailDto>> GetPagingDetailListByBoxCodeAsync(
PagingStorageBoxDetailByCodeInput input)
        {

            //Get the IQueryable<Book> from the repository
            var queryable = await _storageBoxDetailRepository.GetQueryableAsync();

            //Prepare a query to join books and authors
            var query = from storageBoxDetail in queryable
                        join goods in await _goodsRepository.GetQueryableAsync() on storageBoxDetail.GoodsId equals goods.Id
                        join storageBox in await _storageBoxRepository.GetQueryableAsync() on storageBoxDetail.StorageBoxId equals storageBox.Id
                        where storageBox.StorageBoxBarcode == (string.IsNullOrEmpty(input.StorageBoxCode) ? "空数据" : input.StorageBoxCode)
                        select new { storageBoxDetail, goods, storageBox };

            //Paging
            query = query
                //.OrderBy(NormalizeSorting(input.Sorting))
                .OrderBy(f => f.storageBoxDetail.Id)
                .Skip(input.SkipCount)
                .Take(1000);
            //.Take(input.MaxResultCount);

            //Execute the query and get a list
            var queryResult = await AsyncExecuter.ToListAsync(query);

            //Convert the query result to a list of BookDto objects
            var storageBoxDetailDtos = queryResult.Select(x =>
            {
                var storageBoxDetailDtos = ObjectMapper.Map<StorageBoxDetail, StorageBoxDetailDto>(x.storageBoxDetail);
                storageBoxDetailDtos.StorageBoxBarcode = x.storageBox.StorageBoxBarcode;
                storageBoxDetailDtos.GoodsId = x.goods.Id;
                storageBoxDetailDtos.GoodsCode = x.goods.GoodsCode;
                storageBoxDetailDtos.GoodsName = x.goods.GoodsName;
                storageBoxDetailDtos.GoodsSpec = x.goods.GoodsSpec;
                storageBoxDetailDtos.GoodsBand = x.goods.GoodsConstProperty1;//品牌
                storageBoxDetailDtos.GoodsUnits = x.goods.GoodsUnits;//单位
                storageBoxDetailDtos.GoodsProperty1 = x.storageBoxDetail.GoodsProperty1;
                return storageBoxDetailDtos;
            }).ToList();

            //Get the total count with another query
            //var totalCount = await _storageBoxDetailRepository.GetCountAsync();
            //var totalCount = storageBoxDetailDtos.Count;
            var totalCount = queryResult.Count() + input.SkipCount;

            return new PagedResultDto<StorageBoxDetailDto>(
                totalCount,
                storageBoxDetailDtos
            );

        }
        public async Task<StorageBoxDto> GetByBoxCodeAsync(CreateStorageBoxDto input)
        {
            var storageBox = await _storageBoxManagement.GetByBoxCodeAsync(input.StorageBoxBarcode);
            if (storageBox == null)
                throw new UserFriendlyException(message: "料箱信息不存在");
            return base.ObjectMapper.Map<StorageBox, StorageBoxDto>(storageBox);
        }

        public async Task<List<GoodsInBox>> GetListByScanBoxCodeAsync(CreateStorageBoxDto input)
        {
            var storageBox = await _storageBoxManagement.GetByBoxCodeAsync(input.StorageBoxBarcode);
            if (storageBox == null)
                throw new UserFriendlyException(message: "料箱信息不存在");
            if (storageBox.Details.Count > 0)
            {
                var goodsIds = storageBox.Details.Select(s => s.GoodsId).Distinct().ToList();
                var goodsList = await _goodsManager.GetListByIdsAsync(goodsIds);
                var queryResult = from boxDetail in storageBox.Details
                                  join goods in goodsList on boxDetail.GoodsId equals goods.Id
                                  select new { boxDetail, goods };
                var goodsInBoxs = queryResult.Select(x =>
                {
                    var goodsInBox = new GoodsInBox();
                    goodsInBox.GoodsId = x.goods.Id;
                    goodsInBox.GoodsCode = x.goods.GoodsCode;
                    goodsInBox.GoodsName = x.goods.GoodsName;
                    goodsInBox.GoodsSpec = x.goods.GoodsSpec;
                    goodsInBox.GoodsUnits = x.goods.GoodsUnits;
                    goodsInBox.GoodsBatchNo = x.boxDetail.GoodsBatchNo;
                    goodsInBox.Quantity = x.boxDetail.Quantity;
                    goodsInBox.GoodsProperty1 = x.boxDetail.GoodsProperty1;
                    goodsInBox.GoodsProperty2 = x.boxDetail.GoodsProperty2;
                    goodsInBox.GoodsConstProperty1 = x.goods.GoodsConstProperty1;
                    return goodsInBox;
                }).ToList();
                return goodsInBoxs;
            } 
            return null;

        }
        public async Task<List<GoodsInBox>> GetListByScanGoodsCodeAsync(string goodsCode)
        {
            var goods = await _goodsManager.GetByCodeAsync(goodsCode);
            if (goods == null)
                throw new UserFriendlyException(message: "物料编码错误，物料不存在");
            GoodsInBox goodsInBox = new GoodsInBox()
            {
                GoodsId = goods.Id,
                GoodsCode = goods.GoodsCode,
                GoodsName = goods.GoodsName,
                GoodsSpec = goods.GoodsSpec,
                GoodsUnits = goods.GoodsUnits,
                GoodsBatchNo = "",
                Quantity = 1,
                GoodsConstProperty1 = goods.GoodsConstProperty1
            };
            List<GoodsInBox> goodsInBoxes = new List<GoodsInBox>();
            goodsInBoxes.Add(goodsInBox);
            return goodsInBoxes;

        }

     
        //[Authorize(WarehouseManagementPermissions.StorageBoxManagement.Create)]
        [UnitOfWork]
        public async Task BindGoodssAsync(BindGoodssInput input)
        {
            Log.Information($"Box:{input.StorageBoxBarCode} BindGoodss start ");
            Log.Information($"Box:{input.StorageBoxBarCode} BindGoodss input data:" + JsonConvert.SerializeObject(input));
            await _planManager.BindGoodssAsync(input.StorageBoxBarCode, input.GoodsList
                //,input.MaterialStatus,input.ProcessStatus
                );
            Log.Information($"Box:{input.StorageBoxBarCode} BindGoodss end ");
        }
        //[Authorize(WarehouseManagementPermissions.StorageBoxManagement.Create)]
        [UnitOfWork]
        public async Task<PickAssignOutputDto> PickAssignAsync(PickAssignInputDto input)
        {
            return await _storageBoxManagement.PickAssignAsync(input.GoodsId, input.RequestQty);
        }
        [AllowAnonymous]
        public async Task<WaterLevelChartDto> GetWaterLevelChartAsync()
        {
            var cells = await _cellRepository.GetListAsync(f => f.CellStorageType == "CTUCell");
            List<int> cellIds = cells.Select(c => c.Id).ToList();
            //var boxs = await _storageBoxRepository.GetListAsync(f => f.CellId != 0);
            //boxs = boxs.FindAll(f => cellIds.Contains(f.CellId));
            var boxs = cells.FindAll(f => f.CellStatus == CellStatus.Have);
            WaterLevelChartDto waterLevelChartDto = new WaterLevelChartDto();
            waterLevelChartDto.TotalCount = cells.Count;
            waterLevelChartDto.StockedCount = boxs.Count;
            return waterLevelChartDto;
        }

        /// <summary>
        /// 容器换绑库位（解绑旧库位，绑定新库位，同时通知RCS）
        /// </summary>
        /// <param name="input">换绑请求DTO</param>
        /// <returns>换绑结果</returns>
        [UnitOfWork]
        public async Task<RebindStorageBoxCellResultDto> RebindStorageBoxCellAsync(RebindStorageBoxCellDto input)
        {
            var result = new RebindStorageBoxCellResultDto
            {
                StorageBoxBarcode = input.StorageBoxBarcode,
                Success = false
            };

            try
            {
                Log.Information($"开始容器换绑：容器={input.StorageBoxBarcode}, 新库位={input.NewCellName}");

                // 1. 查找容器信息
                var storageBox = await _storageBoxRepository.FindByBarcodeAsync(input.StorageBoxBarcode);
                if (storageBox == null)
                {
                    result.Message = $"容器 {input.StorageBoxBarcode} 不存在";
                    Log.Error(result.Message);
                    throw new UserFriendlyException(message: result.Message);
                }

                // 获取容器类型
                string ctnrTyp = string.IsNullOrEmpty(input.CtnrTyp) ? storageBox.CtnrTyp : input.CtnrTyp;
                if (string.IsNullOrEmpty(ctnrTyp))
                {
                    ctnrTyp = "1"; // 默认值
                }

                // 2. 查找新库位
                var newCell = await _cellManager.GetByCodeAsync(input.NewCellName);
                if (newCell == null)
                {
                    result.Message = $"新库位 {input.NewCellName} 不存在";
                    Log.Error(result.Message);
                    throw new UserFriendlyException(message: result.Message);
                }

                result.NewCellId = newCell.Id;
                result.NewCellCode = newCell.CellCode;
                result.NewCellName = newCell.CellName;

                // 3. 获取旧库位信息
                Cells.Cell oldCell = null;
                if (storageBox.CellId > 0)
                {
                    oldCell = await _cellManager.GetByIdAsync(storageBox.CellId);
                    if (oldCell != null)
                    {
                        result.OldCellId = oldCell.Id;
                        result.OldCellCode = oldCell.CellCode;
                        result.OldCellName = oldCell.CellName;

                        // 4. 调用RCS解绑旧库位
                        try
                        {
                            Log.Information($"调用RCS解绑：库位={oldCell.CellName}, 容器={input.StorageBoxBarcode}");
                            await _agvTaskManager.BindCtnrAndBinAsync(
                                oldCell.CellName,           // 旧库位名称
                                ctnrTyp,                    // 容器类型
                                input.StorageBoxBarcode,    // 容器编码
                                "1",                        // 容器数量
                                "0"                         // IndBind="0" 表示解绑
                            );
                            result.RcsUnbindResult = "RCS解绑成功";
                            Log.Information($"RCS解绑成功：库位={oldCell.CellName}");
                        }
                        catch (Exception ex)
                        {
                            result.RcsUnbindResult = $"RCS解绑失败: {ex.Message}";
                            Log.Error($"RCS解绑失败: {ex.Message}", ex);
                            // 继续执行，不中断流程
                        }

                        // 5. 更新旧库位状态为无货
                        oldCell.SetCellStatus(CellStatus.Nohave.ToString());
                        await _cellRepository.UpdateAsync(oldCell);
                        Log.Information($"旧库位状态已更新为无货：{oldCell.CellName}");
                    }
                }
                else
                {
                    result.OldCellId = 0;
                    result.OldCellCode = "";
                    result.OldCellName = "无";
                    result.RcsUnbindResult = "容器原本未绑定库位，无需解绑";
                    Log.Information("容器原本未绑定库位");
                }

                // 6. 更新WMS内部绑定关系
                await _storageBoxManagement.UpdateStockCellAsync(input.StorageBoxBarcode, newCell.Id);
                Log.Information($"WMS内部绑定已更新：容器={input.StorageBoxBarcode} -> 库位={newCell.CellName}");

                // 7. 调用RCS绑定新库位
                try
                {
                    Log.Information($"调用RCS绑定：库位={newCell.CellName}, 容器={input.StorageBoxBarcode}");
                    await _agvTaskManager.BindCtnrAndBinAsync(
                        newCell.CellName,               // 新库位名称
                        ctnrTyp,                        // 容器类型
                        input.StorageBoxBarcode,        // 容器编码
                        "1",                            // 容器数量
                        "1"                             // IndBind="1" 表示绑定
                    );
                    result.RcsBindResult = "RCS绑定成功";
                    Log.Information($"RCS绑定成功：库位={newCell.CellName}");
                }
                catch (Exception ex)
                {
                    result.RcsBindResult = $"RCS绑定失败: {ex.Message}";
                    Log.Error($"RCS绑定失败: {ex.Message}", ex);
                    // 继续执行，不中断流程
                }

                // 8. 更新新库位状态为有货
                newCell.SetCellStatus(CellStatus.Have.ToString());
                await _cellRepository.UpdateAsync(newCell);
                Log.Information($"新库位状态已更新为有货：{newCell.CellName}");

                result.Success = true;
                result.Message = "容器换绑成功";
                Log.Information($"容器换绑完成：{input.StorageBoxBarcode} 从 {result.OldCellName} 换绑到 {result.NewCellName}");

                return result;
            }
            catch (UserFriendlyException)
            {
                throw;
            }
            catch (Exception ex)
            {
                result.Message = $"容器换绑失败: {ex.Message}";
                Log.Error($"容器换绑失败: {ex.Message}", ex);
                throw new UserFriendlyException(message: result.Message);
            }
        }

        /// <summary>
        /// 容器解绑库位：与换绑接口中的解绑段一致，并清除 WMS 中容器 CellId。
        /// </summary>
        [UnitOfWork]
        public async Task<UnbindStorageBoxCellResultDto> UnbindStorageBoxCellAsync(UnbindStorageBoxCellDto input)
        {
            var result = new UnbindStorageBoxCellResultDto
            {
                StorageBoxBarcode = input.StorageBoxBarcode,
                Success = false
            };

            try
            {
                Log.Information($"开始容器解绑：容器={input.StorageBoxBarcode}");

                var storageBox = await _storageBoxRepository.FindByBarcodeAsync(input.StorageBoxBarcode);
                if (storageBox == null)
                {
                    result.Message = $"容器 {input.StorageBoxBarcode} 不存在";
                    Log.Error(result.Message);
                    throw new UserFriendlyException(message: result.Message);
                }

                string ctnrTyp = string.IsNullOrEmpty(input.CtnrTyp) ? storageBox.CtnrTyp : input.CtnrTyp;
                if (string.IsNullOrEmpty(ctnrTyp))
                {
                    ctnrTyp = "1";
                }

                if (storageBox.CellId <= 0)
                {
                    result.OldCellId = 0;
                    result.OldCellCode = "";
                    result.OldCellName = "无";
                    result.RcsUnbindResult = "容器未绑定库位，无需解绑";
                    result.Success = true;
                    result.Message = "容器当前未绑定库位";
                    Log.Information(result.Message);
                    return result;
                }

                var oldCell = await _cellManager.GetByIdAsync(storageBox.CellId);
                if (oldCell != null)
                {
                    result.OldCellId = oldCell.Id;
                    result.OldCellCode = oldCell.CellCode;
                    result.OldCellName = oldCell.CellName;

                    try
                    {
                        Log.Information($"调用RCS解绑：库位={oldCell.CellName}, 容器={input.StorageBoxBarcode}");
                        await _agvTaskManager.BindCtnrAndBinAsync(
                            oldCell.CellName,
                            ctnrTyp,
                            input.StorageBoxBarcode,
                            "1",
                            "0");
                        result.RcsUnbindResult = "RCS解绑成功";
                        Log.Information($"RCS解绑成功：库位={oldCell.CellName}");
                    }
                    catch (Exception ex)
                    {
                        result.RcsUnbindResult = $"RCS解绑失败: {ex.Message}";
                        Log.Error($"RCS解绑失败: {ex.Message}", ex);
                    }

                    oldCell.SetCellStatus(CellStatus.Nohave.ToString());
                    await _cellRepository.UpdateAsync(oldCell);
                    Log.Information($"旧库位状态已更新为无货：{oldCell.CellName}");
                }
                else
                {
                    result.OldCellId = storageBox.CellId;
                    result.OldCellCode = "";
                    result.OldCellName = "记录不存在";
                    result.RcsUnbindResult = "原库位记录不存在，已跳过RCS解绑";
                    Log.Warning($"容器 {input.StorageBoxBarcode} 的 CellId={storageBox.CellId} 对应库位不存在");
                }

                await _storageBoxManagement.UpdateStockCellAsync(input.StorageBoxBarcode, 0);
                Log.Information($"WMS容器已解除库位绑定：{input.StorageBoxBarcode}");

                result.Success = true;
                result.Message = "容器解绑成功";
                Log.Information($"容器解绑完成：{input.StorageBoxBarcode}");
                return result;
            }
            catch (UserFriendlyException)
            {
                throw;
            }
            catch (Exception ex)
            {
                result.Message = $"容器解绑失败: {ex.Message}";
                Log.Error($"容器解绑失败: {ex.Message}", ex);
                throw new UserFriendlyException(message: result.Message);
            }
        }

        /// <summary>
        /// 容器绑定库位：与换绑接口中的绑定段一致；要求容器 CellId 为 0（未绑定）。
        /// </summary>
        [UnitOfWork]
        public async Task<RebindStorageBoxCellResultDto> BindStorageBoxCellAsync(RebindStorageBoxCellDto input)
        {
            var result = new RebindStorageBoxCellResultDto
            {
                StorageBoxBarcode = input.StorageBoxBarcode,
                Success = false,
                OldCellId = 0,
                OldCellCode = "",
                OldCellName = "无",
                RcsUnbindResult = "仅绑定，无需解绑"
            };

            try
            {
                Log.Information($"开始容器绑定：容器={input.StorageBoxBarcode}, 库位={input.NewCellName}");

                var storageBox = await _storageBoxRepository.FindByBarcodeAsync(input.StorageBoxBarcode);
                if (storageBox == null)
                {
                    result.Message = $"容器 {input.StorageBoxBarcode} 不存在";
                    Log.Error(result.Message);
                    throw new UserFriendlyException(message: result.Message);
                }

                if (storageBox.CellId != 0)
                {
                    result.Message = "容器已绑定库位，请先调用解绑接口或换绑接口";
                    Log.Error(result.Message);
                    throw new UserFriendlyException(message: result.Message);
                }

                string ctnrTyp = string.IsNullOrEmpty(input.CtnrTyp) ? storageBox.CtnrTyp : input.CtnrTyp;
                if (string.IsNullOrEmpty(ctnrTyp))
                {
                    ctnrTyp = "1";
                }

                var newCell = await _cellManager.GetByCodeAsync(input.NewCellName);
                if (newCell == null)
                {
                    result.Message = $"库位 {input.NewCellName} 不存在";
                    Log.Error(result.Message);
                    throw new UserFriendlyException(message: result.Message);
                }

                result.NewCellId = newCell.Id;
                result.NewCellCode = newCell.CellCode;
                result.NewCellName = newCell.CellName;

                await _storageBoxManagement.UpdateStockCellAsync(input.StorageBoxBarcode, newCell.Id);
                Log.Information($"WMS内部绑定已更新：容器={input.StorageBoxBarcode} -> 库位={newCell.CellName}");

                try
                {
                    Log.Information($"调用RCS绑定：库位={newCell.CellName}, 容器={input.StorageBoxBarcode}");
                    await _agvTaskManager.BindCtnrAndBinAsync(
                        newCell.CellName,
                        ctnrTyp,
                        input.StorageBoxBarcode,
                        "1",
                        "1");
                    result.RcsBindResult = "RCS绑定成功";
                    Log.Information($"RCS绑定成功：库位={newCell.CellName}");
                }
                catch (Exception ex)
                {
                    result.RcsBindResult = $"RCS绑定失败: {ex.Message}";
                    Log.Error($"RCS绑定失败: {ex.Message}", ex);
                }

                newCell.SetCellStatus(CellStatus.Have.ToString());
                await _cellRepository.UpdateAsync(newCell);
                Log.Information($"新库位状态已更新为有货：{newCell.CellName}");

                result.Success = true;
                result.Message = "容器绑定成功";
                Log.Information($"容器绑定完成：{input.StorageBoxBarcode} -> {result.NewCellName}");

                return result;
            }
            catch (UserFriendlyException)
            {
                throw;
            }
            catch (Exception ex)
            {
                result.Message = $"容器绑定失败: {ex.Message}";
                Log.Error($"容器绑定失败: {ex.Message}", ex);
                throw new UserFriendlyException(message: result.Message);
            }
        }

        /// <inheritdoc />
        [UnitOfWork]
        public virtual async Task DeleteInventoryByBoxCodeAsync(DeleteInventoryByBoxCodeInput input)
        {
            await _storageBoxManagement.DeleteAllInventoryByBarcodeAsync(
                input.StorageBoxBarcode,
                input.DeleteReason,
                CurrentUser.Id,
                CurrentUser.UserName);
        }

    }
}
