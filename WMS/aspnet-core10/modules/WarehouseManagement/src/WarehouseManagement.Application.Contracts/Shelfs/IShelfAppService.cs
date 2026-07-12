using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Application.Dtos;
using Lion.AbpPro.Extension.Customs.Dtos;
using WarehouseManagement.Shelfs.Dto;

namespace WarehouseManagement.Shelfs
{
    public interface IShelfAppService : IApplicationService
    {

        /// <summary>
        /// 新增货架
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ShelfDto> CreateAsync(CreateShelfDto input);

        Task CreateDetailAsync(CreateShelfDetailInput input);

        //Task CreateDetailByBarcodeAsync(CreateStorageDetailByBarcodeInput input);
        /// <summary>
        /// 分页查询货架
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResultDto<ShelfDto>> GetPagingListAsync(PagingShelfListInput input);

        Task<PagedResultDto<ShelfDetailDto>> GetPagingDetailListAsync(PagingShelfDetailInput input);

        /// <summary>
        /// 更新货架
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ShelfDto> UpdateAsync(UpdateShelfDto input);

        //Task UpdateDetailAsync(UpdateShelfDetailDto input);

        /// <summary>
        /// 删除货架
        /// </summary>
        Task DeleteAsync(IdIntInput input);

        Task DeleteDetailAsync(DeleteShelfDetailInput input);

        Task DeleteDetailByBoxCodeAsync(DeleteShelfDetailWithCodeInput input);

        //Task DeleteDetailAsync(DeleteShelfDetailInput input);
        Task BindToCellAsync(ShelfBindCellDto input);

    }
}
