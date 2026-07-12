using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Application.Dtos;
using Lion.AbpPro.Extension.Customs.Dtos;
using WarehouseManagement.TestSites.Dto;

namespace WarehouseManagement.TestSites
{
    public interface ITestSiteAppService : IApplicationService
    {

        /// <summary>
        /// 新增用户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<TestSiteDto> CreateAsync(CreateTestSiteDto input);

        //Task<TestSiteDto> CreateStationAsync(CreateStationDto input);
        /// <summary>
        /// 分页查询书籍
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResultDto<TestSiteDto>> GetPagingListAsync(PagingTestSiteListInput input);

        /// <summary>
        /// 更新书籍
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<TestSiteDto> UpdateAsync(UpdateTestSiteDto input);

        /// <summary>
        /// 删除书籍
        /// </summary>
        Task DeleteAsync(IdIntInput input);

        Task<ListResultDto<TestSiteDto>> AllListAsync();


    }
}
