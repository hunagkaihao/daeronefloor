using WarehouseManagement.Plans.Dto;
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
using WarehouseManagement.Plans.Aggregates;
using Lion.AbpPro.Extension.System;
using System.Linq;
using WarehouseManagement.Goodss;
using WarehouseManagement.StorageBoxs;
using WarehouseManagement.Cells;

namespace WarehouseManagement.Plans
{
    //[Authorize(WarehouseManagementPermissions.PlanManagement.Default)]
    public class PlanAppService : WarehouseManagementAppService,
         IPlanAppService //implement the IPlanAppService
    {
        //private readonly IRepository<Plan, Guid> _PlanRepository;
        /// <summary>
        ///  注意 为了快速直接注入仓库层 规范上是不允许的
        ///  这里注入仓储也只是为了查询分页
        ///  如果是其他的操作全部通过对应manger进行操作
        /// </summary>
        private readonly IPlanRepository _PlanRepository;
        private readonly PlanManager _PlanManagement;
        private readonly IGoodsRepository _goodsRepository;
        private readonly IStorageBoxRepository _storageBoxRepository;
        private readonly ICellRepository _cellRepository;
        public PlanAppService(IPlanRepository PlanRepository, PlanManager PlanManagement,
            IGoodsRepository goodsRepository,
            IStorageBoxRepository storageBoxRepository, ICellRepository cellRepository)
        {
            _PlanRepository = PlanRepository;
            _PlanManagement = PlanManagement;
            _goodsRepository = goodsRepository;
            _storageBoxRepository = storageBoxRepository;
            _cellRepository = cellRepository;
        }

        public async Task<PagedResultDto<PlanDto>> GetPagingListAsync(PagingPlanListInput input)
        {

            //var result = new PagedResultDto<PlanDto>();
            //var totalCount = await _PlanRepository.GetPagingCountAsync(input.Filter);
            //result.TotalCount = totalCount;
            //if (totalCount <= 0) return result;

            //var entities = await _PlanRepository.GetPagingListAsync(input.Filter, input.PageSize,
            //    input.SkipCount, false);
            //result.Items = ObjectMapper.Map<List<Plan>, List<PlanDto>>(entities);

            //return result;

            //Get the IQueryable<Book> from the repository
            var queryable = await _PlanRepository.GetQueryableAsync();

            //Prepare a query to join books and authors
            var query = from Plan in queryable
                        //where Plan.CreationTime >= input.StartCreationTime & Plan.CreationTime <= input.EndCreationTime
                        //& Plan.StockBarcode.Contains(input.Filter.IsNullOrEmpty() ? "" : input.Filter.Trim())
                        ////& Plan.ManageStatus.ToString().Contains(input.ManageStatus=="All"?"":input.ManageStatus)
                        //& (input.ManageStatus == "All" ? 1==1 :Plan.ManageStatus == Enum.Parse<ManageStatus>(input.ManageStatus))
                        select new { Plan };

            //Paging
            query = query
                //.OrderBy(NormalizeSorting(input.Sorting))
                .OrderBy(f => f.Plan.Id)
                .Skip(input.SkipCount)
                .Take(1000);
            //.Take(input.MaxResultCount);

            //Execute the query and get a list
            var queryResult = await AsyncExecuter.ToListAsync(query);

            //Convert the query result to a list of BookDto objects
            var PlanDtos = queryResult.Select(x =>
            {
                var PlanDtos = ObjectMapper.Map<Plan, PlanDto>(x.Plan);
                return PlanDtos;
            }).ToList();

            //Get the total count with another query
            //var totalCount = await _PlanDetailRepository.GetCountAsync();
            var totalCount = queryResult.Count();

            return new PagedResultDto<PlanDto>(
                totalCount,
                PlanDtos
            );
        }

    //    public async Task<PagedResultDto<PlanDetailDto>> GetPagingDetailListAsync(
    //PagingPlanDetailInput input)
    //    {
    //        //Get the IQueryable<Book> from the repository
    //        var queryable = await _PlanDetailRepository.GetQueryableAsync();

    //        //Prepare a query to join books and authors
    //        var query = from PlanDetail in queryable
    //                    join goods in await _goodsRepository.GetQueryableAsync() on PlanDetail.GoodsId equals goods.Id
    //                    join Plan in await _PlanRepository.GetQueryableAsync() on PlanDetail.PlanId equals Plan.Id
    //                    where PlanDetail.PlanId == input.PlanId
    //                    select new { PlanDetail, goods, Plan };

    //        //Paging
    //        query = query
    //            //.OrderBy(NormalizeSorting(input.Sorting))
    //            .Skip(input.SkipCount)
    //            .Take(1000);
    //        //.Take(input.MaxResultCount);

    //        //Execute the query and get a list
    //        var queryResult = await AsyncExecuter.ToListAsync(query);

    //        //Convert the query result to a list of BookDto objects
    //        var PlanDetailDtos = queryResult.Select(x =>
    //        {
    //            var PlanDetailDtos = ObjectMapper.Map<PlanDetail, PlanDetailDto>(x.PlanDetail);
    //            PlanDetailDtos.StockBarcode = x.Plan.StockBarcode;
    //            PlanDetailDtos.GoodsCode = x.goods.GoodsCode;
    //            PlanDetailDtos.GoodsName = x.goods.GoodsName;
    //            return PlanDetailDtos;
    //        }).ToList();

    //        //Get the total count with another query
    //        //var totalCount = await _PlanDetailRepository.GetCountAsync();
    //        var totalCount = queryResult.Count();

    //        return new PagedResultDto<PlanDetailDto>(
    //            totalCount,
    //            PlanDetailDtos
    //        );
    //    }
        
    
        /// <summary>
        /// 更新用户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        //[Authorize(WarehouseManagementPermissions.PlanManagement.Update)]
        public virtual async Task<PlanDto> UpdateAsync(UpdatePlanDto input)
        {
            var Plan= await _PlanManagement.UpdateAsync(input.Id,input.PlanCode,input.PlanTypeCode);
            return base.ObjectMapper.Map<Plan, PlanDto>(Plan);
        }
        ////[Authorize(WarehouseManagementPermissions.PlanManagement.Update)]
        //public async Task UpdateDetailAsync(UpdatePlanDetailDto input)
        //{
        //    await _PlanManagement.UpdateDetailAsync(input.Id, input.PlanId,input.StorageBoxDetailId,input.ManageListQuantity,input.TaskDetailRemark);
        //}
        /// <summary>
        /// 删除用户
        /// </summary>
        //[Authorize(WarehouseManagementPermissions.PlanManagement.Delete)]
        public virtual async Task DeleteAsync(IdIntInput input)
        {
            await _PlanManagement.DeleteAsync(input.Id);
            //await _PlanRepository.DeleteAsync(input.Id);
        }

        public async Task<List<GoodsInBox>> GetMatListByScanOrderNoAsync(string orderNo)
        {
            return await _PlanManagement.GetMatListByScanOrderNoAsync(orderNo);
        }

        ////[Authorize(WarehouseManagementPermissions.PlanManagement.Delete)]
        //public async Task DeleteDetailAsync(DeletePlanDetailInput input)
        //{
        //    await _PlanManagement.DeleteDetailAsync(input.PlanId,input.Id);
        //}
        //[Authorize(WarehouseManagementPermissions.PlanManagement.Create)]
        public async Task CreateAsync(CreatePlanDto input)
        {
            await _PlanManagement.CreateAsync(input.PlanTypeCode,input.PlanBillNo,input.PlanBillDate,
               input.PlanCreater,input.PlanPriority,input.PlanExecuteType,input.PlanRemark,input.Details);
        }
        //[Authorize(WarehouseManagementPermissions.PlanManagement.Create)]
        public async Task CreateDetailAsync(CreatePlanDetailInput input)
        {
            await _PlanManagement.CreateDetailAsync(input.PlanId);
        }
     

    }
}
