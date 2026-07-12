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
using Lion.AbpPro.Extension.System;
using System.Linq;
using Volo.Abp.Uow;
using WarehouseManagement.StorageBoxs;
using WarehouseManagement.ContainerTypes.Dto;
using WarehouseManagement.StorageBoxs.Aggregates;

namespace WarehouseManagement.ContainerTypes
{
    //[Authorize(WarehouseManagementPermissions.ShelfManagement.Default)]
    public class ContainerTypeAppService : WarehouseManagementAppService,
         IContainerTypeAppService //implement the IShelfAppService
    {
        //private readonly IRepository<Shelf, Guid> _shelfRepository;
        /// <summary>
        ///  注意 为了快速直接注入仓库层 规范上是不允许的
        ///  这里注入仓储也只是为了查询分页
        ///  如果是其他的操作全部通过对应manger进行操作
        /// </summary>
        private readonly IContainerTypeRepository _containerTypeRepository;
        private readonly StorageBoxManager _storageBoxManager;
        public ContainerTypeAppService(IContainerTypeRepository containerTypeRepository, StorageBoxManager storageBoxManager)
        {
            _containerTypeRepository = containerTypeRepository;
            _storageBoxManager= storageBoxManager;
        }
        //[Authorize(WarehouseManagementPermissions.ShelfManagement.Create)]
        public async Task<ContainerTypeDto> CreateAsync(CreateContainerTypeDto input)
        {
            var containerType = await _storageBoxManager.CreateContainerTypeAsync(input.CtnrCode,input.CtnrName,input.Length,input.Width,input.Depth);
            return  base.ObjectMapper.Map<ContainerType, ContainerTypeDto>(containerType);
        }
        public async Task<PagedResultDto<ContainerTypeDto>> GetPagingListAsync(PagingContainerTypeListInput input)
        {

            var result = new PagedResultDto<ContainerTypeDto>();
            var totalCount = await _containerTypeRepository.GetPagingCountAsync(input.Filter);
            result.TotalCount = totalCount;
            if (totalCount <= 0) return result;

            var entities = await _containerTypeRepository.GetPagingListAsync(input.Filter, input.PageSize,
                input.SkipCount, false);
            result.Items = ObjectMapper.Map<List<ContainerType>, List<ContainerTypeDto>>(entities);

            return result;

       
        }

        /// <summary>
        /// 更新用户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        //[Authorize(WarehouseManagementPermissions.ShelfManagement.Update)]
        public virtual async Task<ContainerTypeDto> UpdateAsync(UpdateContainerTypeDto input)
        {
            var containerType = await _storageBoxManager.UpdateContainerTypeAsync(input.Id, input.CtnrCode, input.CtnrName, input.Length, input.Width, input.Depth);
            return base.ObjectMapper.Map<ContainerType, ContainerTypeDto>(containerType);
        }
        /// <summary>
        /// 删除用户
        /// </summary>
        //[Authorize(WarehouseManagementPermissions.ShelfManagement.Delete)]
        public virtual async Task DeleteAsync(IdIntInput input)
        {
            await _storageBoxManager.DeleteContainerTypeAsync(input.Id);
            //await _shelfRepository.DeleteAsync(input.Id);
        }



    }
}
