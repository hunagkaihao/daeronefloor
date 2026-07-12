using WarehouseManagement.Checks.Dto;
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
using WarehouseManagement.Checks.Aggregates;
using Lion.AbpPro.Extension.System;
using System.Linq;
using WarehouseManagement.Goodss;
using WarehouseManagement.StorageBoxs;
using WarehouseManagement.Cells;
using WarehouseManagement.StorageBoxs.Aggregates;
using Check = WarehouseManagement.Checks.Aggregates.Check;
using Volo.Abp.Users;

namespace WarehouseManagement.Checks
{
    //[Authorize(WarehouseManagementPermissions.CheckManagement.Default)]
    public class CheckAppService : WarehouseManagementAppService,
         ICheckAppService //implement the ICheckAppService
    {
        //private readonly IRepository<Check, Guid> _checkRepository;
        /// <summary>
        ///  注意 为了快速直接注入仓库层 规范上是不允许的
        ///  这里注入仓储也只是为了查询分页
        ///  如果是其他的操作全部通过对应manger进行操作
        /// </summary>
        private readonly ICheckRepository _checkRepository;
        private readonly ICheckDetailRepository _checkDetailRepository;
        private readonly IGoodsRepository _goodsRepository;
        private readonly CheckManager _checkManagement;
        private readonly ICurrentUser _currentUser;
        public CheckAppService(ICheckRepository checkRepository, CheckManager checkManagement
            , IGoodsRepository goodsRepository, ICheckDetailRepository checkDetailRepository
            , ICurrentUser currentUser)
        {
            _checkRepository = checkRepository;
            _checkManagement = checkManagement;
            _goodsRepository = goodsRepository;
            _checkDetailRepository = checkDetailRepository;
            _currentUser = currentUser;
        }
        //[Authorize(WarehouseManagementPermissions.CheckManagement.Create)]
        [AllowAnonymous]
        public async Task<CheckDto> CreateByAreaCodeAsync(CreateCheckDto input)
        {
            var check = await _checkManagement.CreateByAreaCodeAsync(input.AreaCode);
            return  base.ObjectMapper.Map<Check, CheckDto>(check);
        }
        //[Authorize(WarehouseManagementPermissions.StockTaskManagement.Update)]
        [AllowAnonymous]
        public async Task SetAsExecutingAsync(IdIntInput input)
        {
            await _checkManagement.SetAsExecutingAsync(input.Id);
        }

        public async Task<PagedResultDto<CheckDto>> GetPagingListAsync(PagingCheckListInput input)
        {

            var result = new PagedResultDto<CheckDto>();
            var totalCount = await _checkRepository.GetPagingCountAsync(input.Filter);
            result.TotalCount = totalCount;
            if (totalCount <= 0) return result;

            var entities = await _checkRepository.GetPagingListAsync(input.Filter, input.PageSize,
                input.SkipCount, false);
            result.Items = ObjectMapper.Map<List<Check>, List<CheckDto>>(entities);

            return result;
        }

        public async Task<PagedResultDto<CheckDetailDto>> GetPagingDetailListAsync(
PagingCheckDetailInput input)
        {
            //Get the IQueryable<Book> from the repository
            var queryable = await _checkDetailRepository.GetQueryableAsync();

            //Prepare a query to join books and authors
            var query = from checkDetail in queryable
                        join goods in await _goodsRepository.GetQueryableAsync() on checkDetail.GoodsId equals goods.Id
                        //join taskHis in await _checkDetailRepository.GetQueryableAsync() on taskHisDetail.CheckId equals taskHis.Id
                        where checkDetail.CheckId == input.CheckId & checkDetail.StockBarcode.Contains(input.StockBarcode.IsNullOrEmpty() ? "" : input.StockBarcode.Trim())
                        select new { checkDetail, goods };

            //Paging
            query = query
                //.OrderBy(NormalizeSorting(input.Sorting))
                .OrderBy(f => f.checkDetail.Id)
                .Skip(input.SkipCount)
                .Take(1000);
            //.Take(input.MaxResultCount);

            //Execute the query and get a list
            var queryResult = await AsyncExecuter.ToListAsync(query);

            //Convert the query result to a list of BookDto objects
            var checkDetailDtos = queryResult.Select(x =>
            {
                var checkDetailDtos = ObjectMapper.Map<CheckDetail, CheckDetailDto>(x.checkDetail);
                //checkDetailDtos.StockBarcode = x.taskHis.StockBarcode;
                checkDetailDtos.GoodsCode = x.goods.GoodsCode;
                checkDetailDtos.GoodsName = x.goods.GoodsName;
                return checkDetailDtos;
            }).ToList();

            //Get the total count with another query
            //var totalCount = await _taskHisDetailRepository.GetCountAsync();
            var totalCount = queryResult.Count();

            return new PagedResultDto<CheckDetailDto>(
                totalCount,
                checkDetailDtos
            );
        }
        [AllowAnonymous]
        public virtual async Task DeleteAsync(IdIntInput input)
        {
            await _checkManagement.DeleteAsync(input.Id);
            //await _stockTaskRepository.DeleteAsync(input.Id);
        }
        //[Authorize(WarehouseManagementPermissions.CheckManagement.Update)]
        public async Task UpdateRealAmountAsync(UpdateCheckDetailDto input)
        {
            await _checkManagement.UpdateRealAmountAsync(input.Id,input.RealAmount_1, _currentUser.UserName);
        }
    }
}
