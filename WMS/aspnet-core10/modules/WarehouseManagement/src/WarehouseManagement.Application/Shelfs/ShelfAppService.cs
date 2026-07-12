using WarehouseManagement.Shelfs.Dto;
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
using WarehouseManagement.Shelfs.Aggregates;
using Lion.AbpPro.Extension.System;
using System.Linq;
using WarehouseManagement.Goodss;
using WarehouseManagement.Cells;
using Volo.Abp.Uow;

namespace WarehouseManagement.Shelfs
{
    //[Authorize(WarehouseManagementPermissions.ShelfManagement.Default)]
    public class ShelfAppService : WarehouseManagementAppService,
         IShelfAppService //implement the IShelfAppService
    {
        //private readonly IRepository<Shelf, Guid> _shelfRepository;
        /// <summary>
        ///  注意 为了快速直接注入仓库层 规范上是不允许的
        ///  这里注入仓储也只是为了查询分页
        ///  如果是其他的操作全部通过对应manger进行操作
        /// </summary>
        private readonly IShelfRepository _shelfRepository;
        private readonly ShelfManager _shelfManagement;
        private readonly IShelfDetailRepository _shelfDetailRepository;
        private readonly IGoodsRepository _goodsRepository;
        private readonly ICellRepository _cellRepository;
        private readonly CellManager _cellManager;
        public ShelfAppService(IShelfRepository shelfRepository, ShelfManager shelfManagement,
            CellManager cellManager,
            IShelfDetailRepository shelfDetailRepository,
            IGoodsRepository goodsRepository,ICellRepository cellRepository)
        {
            _shelfRepository = shelfRepository;
            _shelfManagement = shelfManagement;
            _shelfDetailRepository = shelfDetailRepository;
            _goodsRepository = goodsRepository;
            _cellRepository = cellRepository;
            _cellManager = cellManager;
        }
        //[Authorize(WarehouseManagementPermissions.ShelfManagement.Create)]
        public async Task<ShelfDto> CreateAsync(CreateShelfDto input)
        {
            var shelf = await _shelfManagement.CreateAsync(input.ShelfCode,input.MaxLayerCount);
            return  base.ObjectMapper.Map<Shelf, ShelfDto>(shelf);
        }
        //[Authorize(WarehouseManagementPermissions.ShelfManagement.Create)]
        public async Task CreateDetailAsync(CreateShelfDetailInput input)
        {
            await _shelfManagement.CreateDetailAsync(input.ShelfId, (int)input.StotageBoxId,input.StorageBoxBarcode,input.LayerNo);
        }
        public async Task<PagedResultDto<ShelfDto>> GetPagingListAsync(PagingShelfListInput input)
        {

            //var result = new PagedResultDto<ShelfDto>();
            //var totalCount = await _shelfRepository.GetPagingCountAsync(input.Filter);
            //result.TotalCount = totalCount;
            //if (totalCount <= 0) return result;

            //var entities = await _shelfRepository.GetPagingListAsync(input.Filter, input.PageSize,
            //    input.SkipCount, false);
            //result.Items = ObjectMapper.Map<List<Shelf>, List<ShelfDto>>(entities);

            //return result;

            //Get the IQueryable<Book> from the repository
            var queryable = await _shelfRepository.GetQueryableAsync();

            //Prepare a query to join books and authors
            var query = from shelf in queryable
                        //join celltemp in await _cellRepository.GetQueryableAsync() on shelf.CellId equals celltemp.Id into sc
                        //from cell in sc.f()
                        where shelf.ShelfCode.Contains(input.Filter.IsNullOrEmpty() ? "" : input.Filter.Trim())
                        //select new { shelf, cell };
                        select new { shelf };

            //Paging
            query = query
                //.OrderBy(NormalizeSorting(input.Sorting))
                .OrderBy(f => f.shelf.Id)
                .Skip(input.SkipCount)
                .Take(1000);
            //.Take(input.MaxResultCount);

            //Execute the query and get a list
            var queryResult = await AsyncExecuter.ToListAsync(query);

            //Convert the query result to a list of BookDto objects
            var shelfDtos = queryResult.Select(x =>
            {
                var shelfDtos = ObjectMapper.Map<Shelf, ShelfDto>(x.shelf);
                //shelfDtos.ShelfCode = x.shelf.ShelfCode;
                //shelfDtos.CellCode = x.cell?.CellCode;
                return shelfDtos;
            }).ToList();

            //Get the total count with another query
            var totalCount = await _shelfRepository.GetCountAsync();

            return new PagedResultDto<ShelfDto>(
                totalCount,
                shelfDtos
            );
        }


        public async Task<PagedResultDto<ShelfDetailDto>> GetPagingDetailListAsync(
PagingShelfDetailInput input)
        {
            //Get the IQueryable<Book> from the repository
            var queryable = await _shelfDetailRepository.GetQueryableAsync();

            //Prepare a query to join books and authors
            var query = from shelfDetail in queryable
                        //join goods in await _goodsRepository.GetQueryableAsync() on shelfDetail.GoodsId equals goods.Id
                        //join shelf in await _shelfRepository.GetQueryableAsync() on shelfDetail.ShelfId equals shelf.Id
                        where shelfDetail.ShelfId == input.ShelfId
                        select new { shelfDetail};

            //Paging
            query = query
                //.OrderBy(NormalizeSorting(input.Sorting))
                .OrderBy(f => f.shelfDetail.Id)
                .Skip(input.SkipCount)
                .Take(1000);
            //.Take(input.MaxResultCount);

            //Execute the query and get a list
            var queryResult = await AsyncExecuter.ToListAsync(query);

            //Convert the query result to a list of BookDto objects
            var shelfDetailDtos = queryResult.Select(x =>
            {
                var shelfDetailDtos = ObjectMapper.Map<ShelfDetail, ShelfDetailDto>(x.shelfDetail);
                //shelfDetailDtos.StockBarcode = x.shelf.StockBarcode;
                //shelfDetailDtos.GoodsCode = x.goods.GoodsCode;
                //shelfDetailDtos.GoodsName = x.goods.GoodsName;
                return shelfDetailDtos;
            }).ToList();

            //Get the total count with another query
            //var totalCount = await _shelfDetailRepository.GetCountAsync();
            var totalCount = queryResult.Count();

            return new PagedResultDto<ShelfDetailDto>(
                totalCount,
                shelfDetailDtos
            );
        }
        /// <summary>
        /// 更新用户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        //[Authorize(WarehouseManagementPermissions.ShelfManagement.Update)]
        public virtual async Task<ShelfDto> UpdateAsync(UpdateShelfDto input)
        {
            var shelf= await _shelfManagement.UpdateAsync(input.Id,input.ShelfCode,input.MaxLayerCount);
            return base.ObjectMapper.Map<Shelf, ShelfDto>(shelf);
        }
        /// <summary>
        /// 删除用户
        /// </summary>
        //[Authorize(WarehouseManagementPermissions.ShelfManagement.Delete)]
        public virtual async Task DeleteAsync(IdIntInput input)
        {
            await _shelfManagement.DeleteAsync(input.Id);
            //await _shelfRepository.DeleteAsync(input.Id);
        }
        [UnitOfWork]
        public async Task BindToCellAsync(ShelfBindCellDto input)
        {
            //更新库位状态
            var cell = await _cellManager.UpdateShelfAsync(input.CellCode);
            //更新料架绑定信息
            await _shelfManagement.BindToCellAsync(cell,input.ShelfId,input.ShelfCode);
        }

        public async Task DeleteDetailAsync(DeleteShelfDetailInput input)
        {
            await _shelfManagement.DeleteDetailAsync(input.ShelfId,input.ShelfDetailId);
        }

        public async Task DeleteDetailByBoxCodeAsync(DeleteShelfDetailWithCodeInput input)
        {
            await _shelfManagement.DeleteDetailByBoxCodeAsync(input.ShelfId, input.BoxCode);
        }
        ////[Authorize(WarehouseManagementPermissions.ShelfManagement.Delete)]
        //public async Task DeleteDetailAsync(DeleteShelfDetailInput input)
        //{
        //    await _shelfManagement.DeleteDetailAsync(input.ShelfId,input.Id);
        //}


    }
}
