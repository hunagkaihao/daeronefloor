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
using WarehouseManagement.StorageBoxs.Dto;
using WarehouseManagement.Goodss;
using System.Linq;
using System.Linq.Dynamic.Core;
using WarehouseManagement.Goodss.Aggregates;
using WarehouseManagement.Cells;
using WarehouseManagement.PreCallTasks;
using WarehouseManagement.PreCallTasks.Aggregates;
using WarehouseManagement.PreCallTasks.Dto;

namespace WarehouseManagement.StorageBoxs
{
    //[Authorize(WarehouseManagementPermissions.StorageBoxManagement.Default)]
    public class StorageBoxDetailAppService : WarehouseManagementAppService,
         IStorageBoxDetailAppService //implement the IStorageBoxDetailAppService
    {
        //private readonly IRepository<StorageBoxDetail, Guid> _storageBoxDetailRepository;
        /// <summary>
        ///  注意 为了快速直接注入仓库层 规范上是不允许的
        ///  这里注入仓储也只是为了查询分页
        ///  如果是其他的操作全部通过对应manger进行操作
        /// </summary>
        private readonly IStorageBoxDetailRepository _storageBoxDetailRepository;
        private readonly IGoodsRepository _goodsRepository;
        private readonly IStorageBoxRepository _storageBoxRepository;
        private readonly ICellRepository _cellRepository;
        private readonly PreCallTaskManager _preCallTaskManager;
        private readonly IPreCallTaskRepository _preCallTaskRepository;
        private readonly PreCallTaskGroundManager _preCallTaskGroundManager;
        private readonly IPreCallTaskGroundRepository _preCallTaskGroundRepository;
        //private readonly StorageBoxDetailManager _storageBoxDetailManagement;
        public StorageBoxDetailAppService(IStorageBoxDetailRepository storageBoxDetailRepository, IGoodsRepository goodsRepository,
            IStorageBoxRepository storageBoxRepository, StorageBoxDetailManager storageBoxDetailManagement, ICellRepository cellRepository,
            PreCallTaskManager preCallTaskManager, IPreCallTaskRepository preCallTaskRepository,
            PreCallTaskGroundManager preCallTaskGroundManager, IPreCallTaskGroundRepository preCallTaskGroundRepository)
        {
            _storageBoxDetailRepository = storageBoxDetailRepository;
            _goodsRepository = goodsRepository;
            _storageBoxRepository = storageBoxRepository;
            _cellRepository = cellRepository;
            _preCallTaskManager = preCallTaskManager;
            _preCallTaskRepository = preCallTaskRepository;
            _preCallTaskGroundManager = preCallTaskGroundManager;
            _preCallTaskGroundRepository = preCallTaskGroundRepository;
            //_storageBoxDetailManagement = storageBoxDetailManagement;
        }

        public async Task<PagedResultDto<StorageBoxDetailDto>> GetPagingListAsync(PagingStorageBoxDetailInput input)
        {
            //Get the IQueryable<Book> from the repository
            var queryable = await _storageBoxDetailRepository.GetQueryableAsync();

            //Prepare a query to join books and authors
            var query = from storageBoxDetail in queryable
                        join goods in await _goodsRepository.GetQueryableAsync() on storageBoxDetail.GoodsId equals goods.Id
                        join storageBox in await _storageBoxRepository.GetQueryableAsync() on storageBoxDetail.StorageBoxId equals storageBox.Id
                        join celltemp in await _cellRepository.GetQueryableAsync() on storageBox.CellId equals celltemp.Id into sc
                        from cell in sc.DefaultIfEmpty()
                        where (goods.GoodsCode.Contains(input.Filter.IsNullOrEmpty() ? "" : input.Filter.Trim())
                        & goods.GoodsName.Contains(input.Filter.IsNullOrEmpty() ? "" : input.Filter.Trim())
                        & goods.GoodsSpec.Contains(input.Goodspec.IsNullOrEmpty() ? "" : input.Goodspec.Trim()))
                        //select new { storageBoxDetail, goods };
                        select new { storageBoxDetail, goods, storageBox, cell };

            //Paging
            query = query
                //.OrderBy(NormalizeSorting(input.Sorting))
                .Skip(input.SkipCount)
                .Take(10000);
            //.Take(input.MaxResultCount);

            //Execute the query and get a list
            var queryResult = await AsyncExecuter.ToListAsync(query);

            //Convert the query result to a list of BookDto objects
            var storageBoxDetailDtos = queryResult.Select(x =>
            {
                var storageBoxDetailDtos = ObjectMapper.Map<StorageBoxDetail, StorageBoxDetailDto>(x.storageBoxDetail);
                storageBoxDetailDtos.StorageBoxBarcode = x.storageBox.StorageBoxBarcode;
                storageBoxDetailDtos.CellCode = x.cell?.CellCode;
                storageBoxDetailDtos.GoodsCode = x.goods.GoodsCode;
                storageBoxDetailDtos.GoodsName = x.goods.GoodsName;
                storageBoxDetailDtos.GoodsSpec = x.goods.GoodsSpec;
                storageBoxDetailDtos.GoodsProperty1 = x.storageBoxDetail.GoodsProperty1;
                return storageBoxDetailDtos;
            }).Take(input.PageSize).ToList();

            //Get the total count with another query
            //var totalCount = await _storageBoxDetailRepository.GetCountAsync();
            var totalCount = queryResult.Count + input.SkipCount;

            return new PagedResultDto<StorageBoxDetailDto>(
                totalCount,
                storageBoxDetailDtos
            );
        }

        public async Task<PagedResultDto<StorageBoxDetailDto>> GetPagingListByOrderAsync(PageStorageBoxDetailByOrderandGoods input)
        {
            //Get the IQueryable<Book> from the repository
            var queryable = await _storageBoxDetailRepository.GetQueryableAsync();

            //Prepare a query to join books and authors
            var query = from storageBoxDetail in queryable
                        join goods in await _goodsRepository.GetQueryableAsync() on storageBoxDetail.GoodsId equals goods.Id
                        join storageBox in await _storageBoxRepository.GetQueryableAsync() on storageBoxDetail.StorageBoxId equals storageBox.Id
                        join celltemp in await _cellRepository.GetQueryableAsync() on storageBox.CellId equals celltemp.Id into sc
                        from cell in sc.DefaultIfEmpty()
                        where (storageBoxDetail.GoodsProperty1.Contains(input.Order.IsNullOrEmpty() ? "" : input.Order.Trim())
                        && goods.GoodsCode.Contains(input.GoodsCode.IsNullOrEmpty() ? "" : input.GoodsCode.Trim()))
                        //select new { storageBoxDetail, goods };
                         && (cell.Id != null)
                         && (cell.CellCode != "92-3-1" && cell.CellCode != "92-4-1") // 排除缓存位置的库存
                         && (storageBoxDetail.ProcessStatusCode == "热处理")
                        select new { storageBoxDetail, goods, storageBox, cell };

            //Paging
            query = query
                //.OrderBy(NormalizeSorting(input.Sorting))
                .OrderBy(f => f.storageBoxDetail.GoodsProperty1) //GoodsProperty1 物料批次号，从小到大
                .ThenBy(f => f.storageBoxDetail.CreationTime) //同一批次号按创建时间从早到晚
                .Skip(input.SkipCount)
                .Take(10000);
            //.Take(input.MaxResultCount);

            //Execute the query and get a list
            var queryResult = await AsyncExecuter.ToListAsync(query);

            //Convert the query result to a list of BookDto objects
            var storageBoxDetailDtos = queryResult.Select(x =>
            {
                var storageBoxDetailDtos = ObjectMapper.Map<StorageBoxDetail, StorageBoxDetailDto>(x.storageBoxDetail);
                storageBoxDetailDtos.StorageBoxBarcode = x.storageBox.StorageBoxBarcode;
                storageBoxDetailDtos.CellCode = x.cell?.CellCode;
                storageBoxDetailDtos.GoodsCode = x.goods.GoodsCode;
                storageBoxDetailDtos.GoodsName = x.goods.GoodsName;
                storageBoxDetailDtos.GoodsSpec= x.goods.GoodsSpec;
                storageBoxDetailDtos.StorageBoxId = x.storageBoxDetail.StorageBoxId;
                storageBoxDetailDtos.GoodsConstProperty1 = x.goods.GoodsConstProperty1;
                storageBoxDetailDtos.GoodsProperty1 = x.storageBoxDetail.GoodsProperty1;
                storageBoxDetailDtos.GoodsProperty2 = x.storageBoxDetail.GoodsProperty2;
                storageBoxDetailDtos.GoodsNumber = x.storageBoxDetail.GoodsNumber;
                return storageBoxDetailDtos;
            }).Take(input.PageSize).ToList();




            //Get the total count with another query
            //var totalCount = await _storageBoxDetailRepository.GetCountAsync();
            var totalCount = queryResult.Count + input.SkipCount;

            return new PagedResultDto<StorageBoxDetailDto>(
                totalCount,
                storageBoxDetailDtos
                );
        }

        public async Task<PagedResultDto<StorageBoxDetailDto>> GetPagingListByOrderForLailiaoAsync(PageStorageBoxDetailByOrderandGoods input)
        {
            //Get the IQueryable<Book> from the repository
            var queryable = await _storageBoxDetailRepository.GetQueryableAsync();

            //Prepare a query to join books and authors
            var query = from storageBoxDetail in queryable
                        join goods in await _goodsRepository.GetQueryableAsync() on storageBoxDetail.GoodsId equals goods.Id
                        join storageBox in await _storageBoxRepository.GetQueryableAsync() on storageBoxDetail.StorageBoxId equals storageBox.Id
                        join celltemp in await _cellRepository.GetQueryableAsync() on storageBox.CellId equals celltemp.Id into sc
                        from cell in sc.DefaultIfEmpty()
                        where (storageBoxDetail.GoodsProperty1.Contains(input.Order.IsNullOrEmpty() ? "" : input.Order.Trim())
                        && goods.GoodsCode.Contains(input.GoodsCode.IsNullOrEmpty() ? "" : input.GoodsCode.Trim()))
                        //select new { storageBoxDetail, goods };
                         && (cell.Id != null)
                         && (cell.CellCode != "92-3-1" && cell.CellCode != "92-4-1") // 排除输送线缓存库位
                         && !LailiaoExcludedGroundCellCodes.Contains(cell.CellCode) // 排除地面缓存库位 93-1-1～93-7-1
                               && storageBoxDetail.ProcessStatusCode == "来料"
                        select new { storageBoxDetail, goods, storageBox, cell };

            //Paging
            query = query
                //.OrderBy(NormalizeSorting(input.Sorting))
                .OrderBy(f => f.storageBoxDetail.GoodsProperty1) //GoodsProperty1 物料批次号，从小到大
                .ThenBy(f => f.storageBoxDetail.CreationTime) //同一批次号按创建时间从早到晚
                .Skip(input.SkipCount)
                .Take(10000);
            //.Take(input.MaxResultCount);

            //Execute the query and get a list
            var queryResult = await AsyncExecuter.ToListAsync(query);

            //Convert the query result to a list of BookDto objects
            var storageBoxDetailDtos = queryResult.Select(x =>
            {
                var storageBoxDetailDtos = ObjectMapper.Map<StorageBoxDetail, StorageBoxDetailDto>(x.storageBoxDetail);
                storageBoxDetailDtos.StorageBoxBarcode = x.storageBox.StorageBoxBarcode;
                storageBoxDetailDtos.CellCode = x.cell?.CellCode;
                storageBoxDetailDtos.GoodsCode = x.goods.GoodsCode;
                storageBoxDetailDtos.GoodsName = x.goods.GoodsName;
                storageBoxDetailDtos.GoodsSpec = x.goods.GoodsSpec;
                storageBoxDetailDtos.StorageBoxId = x.storageBoxDetail.StorageBoxId;
                storageBoxDetailDtos.GoodsConstProperty1 = x.goods.GoodsConstProperty1;
                storageBoxDetailDtos.GoodsProperty1 = x.storageBoxDetail.GoodsProperty1;
                storageBoxDetailDtos.GoodsProperty2 = x.storageBoxDetail.GoodsProperty2;
                storageBoxDetailDtos.GoodsNumber = x.storageBoxDetail.GoodsNumber;
                return storageBoxDetailDtos;
            }).Take(input.PageSize).ToList();




            //Get the total count with another query
            //var totalCount = await _storageBoxDetailRepository.GetCountAsync();
            var totalCount = queryResult.Count + input.SkipCount;

            return new PagedResultDto<StorageBoxDetailDto>(
                totalCount,
                storageBoxDetailDtos
                );
        }
        public async Task<PagedResultDto<StorageBoxDetailDto>> GetCacheLineStockAsync()
        {
            //Get the IQueryable<Book> from the repository
            var queryable = await _storageBoxDetailRepository.GetQueryableAsync();

            //Prepare a query to join books and authors
            var query = from storageBoxDetail in queryable
                        join goods in await _goodsRepository.GetQueryableAsync() on storageBoxDetail.GoodsId equals goods.Id
                        join storageBox in await _storageBoxRepository.GetQueryableAsync() on storageBoxDetail.StorageBoxId equals storageBox.Id
                        join celltemp in await _cellRepository.GetQueryableAsync() on storageBox.CellId equals celltemp.Id into sc
                        from cell in sc.DefaultIfEmpty()
                        where (cell.Id != null)
                         && (cell.CellCode == "92-3-1" || cell.CellCode == "92-4-1") // 只显示缓存位置的库存
                        select new { storageBoxDetail, goods, storageBox, cell };

            //Paging
            query = query
                .OrderByDescending(f => f.cell.CellCode) // 按库位编码降序，92-4-1 排在 92-3-1 前面
                .ThenBy(f => f.storageBoxDetail.GoodsProperty1) //GoodsProperty1 物料批次号
                .Take(10000);

            //Execute the query and get a list
            var queryResult = await AsyncExecuter.ToListAsync(query);

            //Convert the query result to a list of BookDto objects
            var storageBoxDetailDtos = queryResult.Select(x =>
            {
                var storageBoxDetailDtos = ObjectMapper.Map<StorageBoxDetail, StorageBoxDetailDto>(x.storageBoxDetail);
                storageBoxDetailDtos.StorageBoxBarcode = x.storageBox.StorageBoxBarcode;
                storageBoxDetailDtos.CellCode = x.cell?.CellCode;
                storageBoxDetailDtos.GoodsCode = x.goods.GoodsCode;
                storageBoxDetailDtos.GoodsName = x.goods.GoodsName;
                storageBoxDetailDtos.GoodsSpec = x.goods.GoodsSpec;
                storageBoxDetailDtos.StorageBoxId = x.storageBoxDetail.StorageBoxId;
                storageBoxDetailDtos.GoodsConstProperty1 = x.goods.GoodsConstProperty1;
                storageBoxDetailDtos.GoodsProperty1 = x.storageBoxDetail.GoodsProperty1;
                storageBoxDetailDtos.GoodsProperty2 = x.storageBoxDetail.GoodsProperty2;
                storageBoxDetailDtos.GoodsNumber = x.storageBoxDetail.GoodsNumber;
                return storageBoxDetailDtos;
            }).ToList();

            //Get the total count with another query
            var totalCount = queryResult.Count;

            return new PagedResultDto<StorageBoxDetailDto>(
                totalCount,
                storageBoxDetailDtos
                );
        }

        private static readonly string[] GroundCacheCellCodes =
        {
            "93-1-1", "93-2-1", "93-3-1", "93-4-1", "93-5-1", "93-6-1", "93-7-1"
        };

        /// <summary>
        /// 来料备料热翻斗叫料分页：排除的地面缓存库位（不在列表中展示）
        /// </summary>
        private static readonly string[] LailiaoExcludedGroundCellCodes =
        {
            "93-1-1", "93-2-1", "93-3-1", "93-4-1", "93-5-1", "93-6-1", "93-7-1"
        };

        public async Task<PagedResultDto<StorageBoxDetailDto>> GetGroundCacheStockAsync()
        {
            var queryable = await _storageBoxDetailRepository.GetQueryableAsync();

            var query = from storageBoxDetail in queryable
                        join goods in await _goodsRepository.GetQueryableAsync() on storageBoxDetail.GoodsId equals goods.Id
                        join storageBox in await _storageBoxRepository.GetQueryableAsync() on storageBoxDetail.StorageBoxId equals storageBox.Id
                        join celltemp in await _cellRepository.GetQueryableAsync() on storageBox.CellId equals celltemp.Id into sc
                        from cell in sc.DefaultIfEmpty()
                        where (cell.Id != null)
                         && GroundCacheCellCodes.Contains(cell.CellCode)
                        select new { storageBoxDetail, goods, storageBox, cell };

            query = query
                .OrderByDescending(f => f.cell.CellCode)
                .ThenBy(f => f.storageBoxDetail.GoodsProperty1)
                .Take(10000);

            var queryResult = await AsyncExecuter.ToListAsync(query);

            var storageBoxDetailDtos = queryResult.Select(x =>
            {
                var storageBoxDetailDtos = ObjectMapper.Map<StorageBoxDetail, StorageBoxDetailDto>(x.storageBoxDetail);
                storageBoxDetailDtos.StorageBoxBarcode = x.storageBox.StorageBoxBarcode;
                storageBoxDetailDtos.CellCode = x.cell?.CellCode;
                storageBoxDetailDtos.GoodsCode = x.goods.GoodsCode;
                storageBoxDetailDtos.GoodsName = x.goods.GoodsName;
                storageBoxDetailDtos.GoodsSpec = x.goods.GoodsSpec;
                storageBoxDetailDtos.StorageBoxId = x.storageBoxDetail.StorageBoxId;
                storageBoxDetailDtos.GoodsConstProperty1 = x.goods.GoodsConstProperty1;
                storageBoxDetailDtos.GoodsProperty1 = x.storageBoxDetail.GoodsProperty1;
                storageBoxDetailDtos.GoodsProperty2 = x.storageBoxDetail.GoodsProperty2;
                storageBoxDetailDtos.GoodsNumber = x.storageBoxDetail.GoodsNumber;
                return storageBoxDetailDtos;
            }).ToList();

            var totalCount = queryResult.Count;

            return new PagedResultDto<StorageBoxDetailDto>(
                totalCount,
                storageBoxDetailDtos
                );
        }

        public async Task<PagedResultDto<StorageBoxDetailDto>> GetPagingListByOrderForDZAsync(PageStorageBoxDetailByOrderandGoods input)
        {
            //Get the IQueryable<Book> from the repository
            var queryable = await _storageBoxDetailRepository.GetQueryableAsync();

            //Prepare a query to join books and authors
            var query = from storageBoxDetail in queryable
                        join goods in await _goodsRepository.GetQueryableAsync() on storageBoxDetail.GoodsId equals goods.Id
                        join storageBox in await _storageBoxRepository.GetQueryableAsync() on storageBoxDetail.StorageBoxId equals storageBox.Id
                        join celltemp in await _cellRepository.GetQueryableAsync() on storageBox.CellId equals celltemp.Id into sc
                        from cell in sc.DefaultIfEmpty()
                        where (storageBoxDetail.GoodsProperty1.Contains(input.Order.IsNullOrEmpty() ? "" : input.Order.Trim())
                        && goods.GoodsCode.Contains(input.GoodsCode.IsNullOrEmpty() ? "" : input.GoodsCode.Trim()))
                        //select new { storageBoxDetail, goods };
                         && (cell.Id != null) && (cell.Cell_z ==93)&&(storageBoxDetail.ProcessStatusCode == "来料")
                        select new { storageBoxDetail, goods, storageBox, cell };

            //Paging
            query = query
                //.OrderBy(NormalizeSorting(input.Sorting))
                .OrderBy(f => f.storageBoxDetail.GoodsProperty1)
                .Skip(input.SkipCount)
                .Take(10000);
            //.Take(input.MaxResultCount);

            //Execute the query and get a list
            var queryResult = await AsyncExecuter.ToListAsync(query);

            //Convert the query result to a list of BookDto objects
            var storageBoxDetailDtos = queryResult.Select(x =>
            {
                var storageBoxDetailDtos = ObjectMapper.Map<StorageBoxDetail, StorageBoxDetailDto>(x.storageBoxDetail);
                storageBoxDetailDtos.StorageBoxBarcode = x.storageBox.StorageBoxBarcode;
                storageBoxDetailDtos.CellCode = x.cell?.CellCode;
                storageBoxDetailDtos.GoodsCode = x.goods.GoodsCode;
                storageBoxDetailDtos.GoodsName = x.goods.GoodsName;
                storageBoxDetailDtos.GoodsSpec = x.goods.GoodsSpec;
                storageBoxDetailDtos.StorageBoxId = x.storageBoxDetail.StorageBoxId;
                storageBoxDetailDtos.GoodsConstProperty1 = x.goods.GoodsConstProperty1;
                storageBoxDetailDtos.GoodsProperty1 = x.storageBoxDetail.GoodsProperty1;
                storageBoxDetailDtos.GoodsProperty2 = x.storageBoxDetail.GoodsProperty2;
                storageBoxDetailDtos.GoodsNumber = x.storageBoxDetail.GoodsNumber;
                return storageBoxDetailDtos;
            }).Take(input.PageSize).ToList();




            //Get the total count with another query
            //var totalCount = await _storageBoxDetailRepository.GetCountAsync();
            var totalCount = queryResult.Count + input.SkipCount;

            return new PagedResultDto<StorageBoxDetailDto>(
                totalCount,
                storageBoxDetailDtos
                );
        }
        public async Task<PagedResultDto<StorageBoxDetailDto>> GetPagingListByOrderPCAsync(PageStorageBoxDetailByOrderandGoods input)
        {
            //Get the IQueryable<Book> from the repository
            var queryable = await _storageBoxDetailRepository.GetQueryableAsync();

            //Prepare a query to join books and authors
            var query = from storageBoxDetail in queryable
                        join goods in await _goodsRepository.GetQueryableAsync() on storageBoxDetail.GoodsId equals goods.Id
                        join storageBox in await _storageBoxRepository.GetQueryableAsync() on storageBoxDetail.StorageBoxId equals storageBox.Id
                        join celltemp in await _cellRepository.GetQueryableAsync() on storageBox.CellId equals celltemp.Id into sc
                        from cell in sc.DefaultIfEmpty()
                        where (storageBoxDetail.GoodsProperty1.Contains(input.GoodsProperty1.IsNullOrEmpty() ? "" : input.GoodsProperty1.Trim())
                        && goods.GoodsCode.Contains(input.GoodsCode.IsNullOrEmpty() ? "" : input.GoodsCode.Trim())
                        && storageBoxDetail.GoodsProperty2.Contains(input.GoodsProperty2.IsNullOrEmpty() ? "" : input.GoodsProperty2.Trim())
                        && goods.GoodsName.Contains(input.GoodsName.IsNullOrEmpty() ? "" : input.GoodsName.Trim())
                        && goods.GoodsName.Contains(input.WaiQuan == false ? "" : "外圈")
                        && goods.GoodsName.Contains(input.NeiQuan == false ? "" : "内圈")
                        )
                        //select new { storageBoxDetail, goods };
                        select new { storageBoxDetail, goods, storageBox, cell };

            //Paging
            query = query
                //.OrderBy(NormalizeSorting(input.Sorting))
                .OrderBy(f => f.storageBoxDetail.GoodsProperty1)
                //.Skip(input.SkipCount)
                .Take(1000);
            //.Take(input.MaxResultCount);

            //Execute the query and get a list
            var queryResult = await AsyncExecuter.ToListAsync(query);

            //Convert the query result to a list of BookDto objects
            var storageBoxDetailDtos = queryResult.Select(x =>
            {
                var storageBoxDetailDtos = ObjectMapper.Map<StorageBoxDetail, StorageBoxDetailDto>(x.storageBoxDetail);
                storageBoxDetailDtos.StorageBoxBarcode = x.storageBox.StorageBoxBarcode;
                //storageBoxDetailDtos.CellCode = x.cell?.CellCode;
                //storageBoxDetailDtos.CellStatus = x.cell?.CellStatus.ToString();
                //storageBoxDetailDtos.CellRunStatus = x.cell?.RunStatus.ToString();
                storageBoxDetailDtos.GoodsCode = x.goods.GoodsCode;
                storageBoxDetailDtos.GoodsName = x.goods.GoodsName;
                storageBoxDetailDtos.GoodsSpec = x.goods.GoodsSpec;
                storageBoxDetailDtos.StorageBoxId = x.storageBoxDetail.StorageBoxId;
                storageBoxDetailDtos.GoodsConstProperty1 = x.goods.GoodsConstProperty1;
                storageBoxDetailDtos.GoodsProperty1 = x.storageBoxDetail.GoodsProperty1;
                storageBoxDetailDtos.GoodsProperty2 = x.storageBoxDetail.GoodsProperty2;
                storageBoxDetailDtos.GoodsNumber = x.storageBoxDetail.GoodsNumber;
                return storageBoxDetailDtos;
            }).ToList();

            var storageBoxDetailDtosTmp = storageBoxDetailDtos.DistinctBy(x => new { x.GoodsCode, x.GoodsProperty1, x.GoodsProperty2 }).ToList();
            var storageBoxDetails = new List<StorageBoxDetailDto>();
            foreach(var dto in storageBoxDetailDtosTmp)
            {
                List<StorageBoxDetailDto> tmps = storageBoxDetailDtos.Where(x => x.GoodsCode == dto.GoodsCode && x.GoodsProperty1 == dto.GoodsProperty1 && x.GoodsProperty2 == dto.GoodsProperty2 ).Skip(input.SkipCount).Take(input.PageSize).ToList();
                StorageBoxDetailDto tmp = dto;
                //解决复制为零
                tmps.Remove(dto);
                //tmp.CreationTime  = DateTime.Now;
                //tmp.StorageBoxBarcode = "";
                foreach (var t in tmps)
                {
                    tmp.GoodsNumber += t.GoodsNumber;
                    tmp.Quantity += t.Quantity;
                    //if (t.CellStatus == CellStatus.Have.ToString() && t.CellRunStatus == CellRunStatus.Enable.ToString())
                    //{
                    //    if(tmp.CreationTime > t.CreationTime)
                    //    {
                    //        tmp.CreationTime = t.CreationTime;
                    //        tmp.StorageBoxId = t.StorageBoxId;
                    //        tmp.StorageBoxBarcode = t.StorageBoxBarcode;
                    //    }
                    //}
                }
                storageBoxDetails.Add(tmp);
            }


            //Get the total count with another query
            //var totalCount = await _storageBoxDetailRepository.GetCountAsync();
            var totalCount = storageBoxDetailDtosTmp.Count();

            return new PagedResultDto<StorageBoxDetailDto>(
                totalCount,
                storageBoxDetails
                );
        }

        public async Task<PagedResultDto<StorageBoxDetailDto>> GetPagingListBydetailOrderPCAsync(PageStorageBoxDetailByOrderandGoods input)
        {
            //Get the IQueryable<Book> from the repository
            var queryable = await _storageBoxDetailRepository.GetQueryableAsync();

            //Prepare a query to join books and authors
            var query = from storageBoxDetail in queryable
                        join goods in await _goodsRepository.GetQueryableAsync() on storageBoxDetail.GoodsId equals goods.Id
                        join storageBox in await _storageBoxRepository.GetQueryableAsync() on storageBoxDetail.StorageBoxId equals storageBox.Id
                        join celltemp in await _cellRepository.GetQueryableAsync() on storageBox.CellId equals celltemp.Id into sc
                        from cell in sc.DefaultIfEmpty()
                        where (storageBoxDetail.GoodsProperty1.Contains(input.GoodsProperty1.IsNullOrEmpty() ? "" : input.GoodsProperty1.Trim())
                        && goods.GoodsCode.Contains(input.GoodsCode.IsNullOrEmpty() ? "" : input.GoodsCode.Trim())
                        && storageBoxDetail.GoodsProperty2.Contains(input.GoodsProperty2.IsNullOrEmpty() ? "" : input.GoodsProperty2.Trim())
                        && goods.GoodsName.Contains(input.GoodsName.IsNullOrEmpty() ? "" : input.GoodsName.Trim())
                        && goods.GoodsName.Contains(input.WaiQuan == false ? "" : "外圈")
                        && goods.GoodsName.Contains(input.NeiQuan == false ? "" : "内圈")
                  
                        )
                        //select new { storageBoxDetail, goods };
                        select new { storageBoxDetail, goods, storageBox, cell };

            //Paging
            query = query
                //.OrderBy(NormalizeSorting(input.Sorting))
                .OrderBy(f => f.storageBoxDetail.GoodsProperty1)
                .Skip(input.SkipCount)
                //.Skip(input.SkipCount)
                .Take(1000);
            //.Take(input.MaxResultCount);

            //Execute the query and get a list
            var queryResult = await AsyncExecuter.ToListAsync(query);

            //Convert the query result to a list of BookDto objects
            var storageBoxDetailDtos = queryResult.Select(x =>
            {
                var storageBoxDetailDtos = ObjectMapper.Map<StorageBoxDetail, StorageBoxDetailDto>(x.storageBoxDetail);
                storageBoxDetailDtos.StorageBoxBarcode = x.storageBox.StorageBoxBarcode;
                storageBoxDetailDtos.CellCode = x.cell?.CellCode;
                //storageBoxDetailDtos.CellStatus = x.cell?.CellStatus.ToString();
                //storageBoxDetailDtos.CellRunStatus = x.cell?.RunStatus.ToString();
                storageBoxDetailDtos.GoodsCode = x.goods.GoodsCode;
                storageBoxDetailDtos.GoodsName = x.goods.GoodsName;
                storageBoxDetailDtos.GoodsSpec = x.goods.GoodsSpec;
                storageBoxDetailDtos.StorageBoxId = x.storageBoxDetail.StorageBoxId;
                storageBoxDetailDtos.GoodsConstProperty1 = x.goods.GoodsConstProperty1;
                storageBoxDetailDtos.GoodsProperty1 = x.storageBoxDetail.GoodsProperty1;
                storageBoxDetailDtos.GoodsProperty2 = x.storageBoxDetail.GoodsProperty2;
                storageBoxDetailDtos.GoodsNumber = x.storageBoxDetail.GoodsNumber;
                return storageBoxDetailDtos;
            }).Take(input.PageSize).ToList();

            


            //Get the total count with another query
            //var totalCount = await _storageBoxDetailRepository.GetCountAsync();
            var totalCount = queryResult.Count()+ input.SkipCount;

            return new PagedResultDto<StorageBoxDetailDto>(
                totalCount,
                storageBoxDetailDtos
                );
        }



        public async Task<PagedResultDto<ResultRcljZmcallPCDto>> GetAllListStorageBoxDetailAsync()
        {
            var allTables = await _storageBoxDetailRepository.GetAllStorageBoxDetailsAsync();
            var resultDtoList = new List<ResultRcljZmcallPCDto>();

            foreach (var table in allTables)
            {
                var box= await _storageBoxRepository.FindByIdAsync(table.StorageBoxId);
                var cell = await _cellRepository.FindByIdAsync(box.CellId);

                var resultDto = new ResultRcljZmcallPCDto
                {
                    BoxCode = box.StorageBoxBarcode,
                    CellCode = cell.CellCode,
                    GoodsCode = table.GoodsCode,
                    GoodsName = table.GoodsName,
                    ProcessStatusCode = table.ProcessStatusCode,
                    MaterialStatusCode = table.MaterialStatusCode,
                    GoodsProperty2 = table.GoodsProperty2,
                    GoodsProperty1 = table.GoodsProperty1,
                    Number = table.GoodsNumber,
                    Quantity = table.Quantity,
                    CreateTime = table.CreationTime
                };

                resultDtoList.Add(resultDto);
            }

            return new PagedResultDto<ResultRcljZmcallPCDto>
            {
                TotalCount = resultDtoList.Count,
                Items = resultDtoList
            };

        }

        public async Task<PagedResultDto<ResultRcljZmcallPCDto>> GetAllListStorageBoxDetailAsync2(RcljZmcallPCDto input)
        {
            var detailQ = await _storageBoxDetailRepository.GetQueryableAsync();
            var boxQ = await _storageBoxRepository.GetQueryableAsync();
            var cellQ = await _cellRepository.GetQueryableAsync();

            var boxCodeFilter = string.IsNullOrWhiteSpace(input.BoxCode) ? null : input.BoxCode.Trim();
            var cellCodeFilter = string.IsNullOrWhiteSpace(input.CellCode) ? null : input.CellCode.Trim();

            var query =
                from d in detailQ
                join b in boxQ on d.StorageBoxId equals b.Id
                join c in cellQ on b.CellId equals c.Id
                where b.CellId != 0
                      && (string.IsNullOrEmpty(input.ProcessStatus) ||
                          d.ProcessStatusCode == input.ProcessStatus)
                      && (string.IsNullOrEmpty(input.Materialstatus) ||
                          d.MaterialStatusCode == input.Materialstatus)
                      && (string.IsNullOrEmpty(input.GoodsCode) || d.GoodsCode == input.GoodsCode)
                      && (string.IsNullOrEmpty(input.GoodsName) || d.GoodsName == input.GoodsName)
                      && (string.IsNullOrEmpty(input.GoodsProperty1) || d.GoodsProperty1 == input.GoodsProperty1)
                      && (string.IsNullOrEmpty(input.GoodsProperty2) || d.GoodsProperty2 == input.GoodsProperty2)
                      && (!input.NeiQuan ||
                          (d.GoodsName != null && d.GoodsName.Contains("内圈")))
                      && (!input.WaiQuan ||
                          (d.GoodsName != null && d.GoodsName.Contains("外圈")))
                      && (boxCodeFilter == null ||
                          (b.StorageBoxBarcode != null && b.StorageBoxBarcode.Contains(boxCodeFilter)))
                      && (cellCodeFilter == null ||
                          (c.CellCode != null && c.CellCode.Contains(cellCodeFilter)))
                orderby d.CreationTime
                select new ResultRcljZmcallPCDto
                {
                    BoxCode = b.StorageBoxBarcode,
                    CellCode = c.CellCode,
                    GoodsCode = d.GoodsCode,
                    GoodsName = d.GoodsName,
                    ProcessStatusCode = d.ProcessStatusCode,
                    MaterialStatusCode = d.MaterialStatusCode,
                    GoodsProperty2 = d.GoodsProperty2,
                    GoodsProperty1 = d.GoodsProperty1,
                    Number = d.GoodsNumber,
                    Quantity = d.Quantity,
                    CreateTime = d.CreationTime
                };

            var items = await AsyncExecuter.ToListAsync(query);

            return new PagedResultDto<ResultRcljZmcallPCDto>
            {
                TotalCount = items.Count,
                Items = items
            };
        }

        /// <summary>
        /// 添加预叫料任务
        /// </summary>
        public async Task<PreCallTaskDto> AddPreCallTaskAsync(CreatePreCallTaskDto input)
        {
            var task = await _preCallTaskManager.CreateAsync(
                input.BatchNo,
                input.SupplierMaterialName,
                input.MaterialCode,
                input.ContainerCode,
                input.CellCode,
                input.Weight,
                input.Remark);

            return ObjectMapper.Map<PreCallTask, PreCallTaskDto>(task);
        }

        /// <summary>
        /// 批量添加预叫料任务
        /// </summary>
        public async Task<List<PreCallTaskDto>> AddPreCallTasksAsync(List<CreatePreCallTaskDto> inputs)
        {
            if (inputs == null || inputs.Count == 0)
            {
                throw new UserFriendlyException("输入列表不能为空");
            }

            // 检查输入列表内部是否有重复的批次号+料号+容器编号组合
            var taskKeys = inputs
                .Where(x => !string.IsNullOrEmpty(x.BatchNo) && !string.IsNullOrEmpty(x.MaterialCode) && !string.IsNullOrEmpty(x.ContainerCode))
                .Select(x => new { x.BatchNo, x.MaterialCode, x.ContainerCode })
                .ToList();
            var duplicateKeys = taskKeys
                .GroupBy(x => new { x.BatchNo, x.MaterialCode, x.ContainerCode })
                .Where(g => g.Count() > 1)
                .Select(g => $"{g.Key.BatchNo}+{g.Key.MaterialCode}+{g.Key.ContainerCode}")
                .ToList();
            if (duplicateKeys.Any())
            {
                throw new UserFriendlyException($"输入列表中存在重复的批次号+料号+容器编号组合：{string.Join(", ", duplicateKeys)}");
            }

            var result = new List<PreCallTaskDto>();

            foreach (var input in inputs)
            {
                var task = await _preCallTaskManager.CreateAsync(
                    input.BatchNo,
                    input.SupplierMaterialName,
                    input.MaterialCode,
                    input.ContainerCode,
                    input.CellCode,
                    input.Weight,
                    input.Remark);

                result.Add(ObjectMapper.Map<PreCallTask, PreCallTaskDto>(task));
            }

            return result;
        }

        /// <summary>
        /// 地面缓存位：批量添加预叫料任务（precalltaskground）
        /// </summary>
        public async Task<List<PreCallTaskDto>> AddGroundCachePreCallTasksAsync(List<CreatePreCallTaskDto> inputs)
        {
            if (inputs == null || inputs.Count == 0)
            {
                throw new UserFriendlyException("输入列表不能为空");
            }

            var taskKeys = inputs
                .Where(x => !string.IsNullOrEmpty(x.BatchNo) && !string.IsNullOrEmpty(x.MaterialCode) && !string.IsNullOrEmpty(x.ContainerCode))
                .Select(x => new { x.BatchNo, x.MaterialCode, x.ContainerCode })
                .ToList();
            var duplicateKeys = taskKeys
                .GroupBy(x => new { x.BatchNo, x.MaterialCode, x.ContainerCode })
                .Where(g => g.Count() > 1)
                .Select(g => $"{g.Key.BatchNo}+{g.Key.MaterialCode}+{g.Key.ContainerCode}")
                .ToList();
            if (duplicateKeys.Any())
            {
                throw new UserFriendlyException($"输入列表中存在重复的批次号+料号+容器编号组合：{string.Join(", ", duplicateKeys)}");
            }

            var result = new List<PreCallTaskDto>();

            foreach (var input in inputs)
            {
                var task = await _preCallTaskGroundManager.CreateAsync(
                    input.BatchNo,
                    input.SupplierMaterialName,
                    input.MaterialCode,
                    input.ContainerCode,
                    input.CellCode,
                    input.Weight,
                    input.Remark);

                result.Add(ObjectMapper.Map<PreCallTaskGround, PreCallTaskDto>(task));
            }

            return result;
        }

        /// <summary>
        /// 分页获取未完成的预叫料任务列表
        /// </summary>
        public async Task<PagedResultDto<PreCallTaskDto>> GetUncompletedPreCallTasksAsync(PagingUncompletedPreCallTaskInput input)
        {
            var queryable = await _preCallTaskRepository.GetQueryableAsync();

            var query = from task in queryable
                        where task.TaskStatus != PreCallTaskStatus.Completed
                        select task;

            query = query.OrderByDescending(x => x.Id);

            var queryableForCount = await _preCallTaskRepository.GetQueryableAsync();
            var totalCount = queryableForCount
                .Where(x => x.TaskStatus != PreCallTaskStatus.Completed)
                .Count();

            query = query
                .Skip(input.SkipCount)
                .Take(input.PageSize);

            var queryResult = await AsyncExecuter.ToListAsync(query);

            var taskDtos = queryResult.Select(x =>
                ObjectMapper.Map<PreCallTask, PreCallTaskDto>(x)
            ).ToList();

            return new PagedResultDto<PreCallTaskDto>(totalCount, taskDtos);
        }

        /// <summary>
        /// 分页获取未完成的地面缓存位预叫料任务列表（precalltaskground）
        /// </summary>
        public async Task<PagedResultDto<PreCallTaskDto>> GetUncompletedGroundPreCallTasksAsync(PagingUncompletedPreCallTaskInput input)
        {
            var queryable = await _preCallTaskGroundRepository.GetQueryableAsync();

            var query = from task in queryable
                        where task.TaskStatus != PreCallTaskStatus.Completed
                        select task;

            // The task list displays tasks from oldest to newest. Apply the same
            // order before Skip/Take so records remain continuous between pages.
            query = query.OrderBy(x => x.Id);

            var queryableForCount = await _preCallTaskGroundRepository.GetQueryableAsync();
            var totalCount = queryableForCount
                .Where(x => x.TaskStatus != PreCallTaskStatus.Completed)
                .Count();

            query = query
                .Skip(input.SkipCount)
                .Take(input.PageSize);

            var queryResult = await AsyncExecuter.ToListAsync(query);

            var taskDtos = queryResult.Select(x =>
                ObjectMapper.Map<PreCallTaskGround, PreCallTaskDto>(x)
            ).ToList();

            return new PagedResultDto<PreCallTaskDto>(totalCount, taskDtos);
        }

        /// <summary>
        /// 删除地面缓存位预叫料任务及其对应库位数据
        /// </summary>
        public async Task DeletePreCallTaskGroundAsync(int id)
        {
            await _preCallTaskGroundManager.DeleteAsync(id);
        }
    }
}
