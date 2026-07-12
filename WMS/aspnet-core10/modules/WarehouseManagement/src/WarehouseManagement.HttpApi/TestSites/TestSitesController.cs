using Lion.AbpPro.Extension.Customs.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using WarehouseManagement.TestSites.Dto;

namespace WarehouseManagement.TestSites
{
    [Route("TestSites")]
    public class TestSitesController : WarehouseManagementController, ITestSiteAppService
    {
        private readonly ITestSiteAppService _testSiteAppService;

        public TestSitesController(ITestSiteAppService testSiteAppService)
        {
            _testSiteAppService = testSiteAppService;
        }

        [HttpPost("create")]
        [SwaggerOperation(summary: "创建检校点", Tags = new[] { "TestSites" })]
        public async Task<TestSiteDto> CreateAsync(CreateTestSiteDto input)
        {
            return await _testSiteAppService.CreateAsync(input);
        }
        [HttpPost("delete")]
        [SwaggerOperation(summary: "删除检校点", Tags = new[] { "TestSites" })]
        public async Task DeleteAsync(IdIntInput input)
        {
            await _testSiteAppService.DeleteAsync(input);
        }
        [HttpPost("all")]
        [SwaggerOperation(summary: "获取所有检校点", Tags = new[] { "TestSites" })]
        public async Task<ListResultDto<TestSiteDto>> AllListAsync()
        {
            return await _testSiteAppService.AllListAsync();
        }
        [HttpPost("page")]
        [SwaggerOperation(summary: "获取检校点清单", Tags = new[] { "TestSites" })]
        public async Task<PagedResultDto<TestSiteDto>> GetPagingListAsync(PagingTestSiteListInput input)
        {
            return await _testSiteAppService.GetPagingListAsync(input); ;
        }
        [HttpPost("update")]
        [SwaggerOperation(summary: "更新检校点", Tags = new[] { "TestSites" })]
        public async Task<TestSiteDto> UpdateAsync(UpdateTestSiteDto input)
        {
            return await _testSiteAppService.UpdateAsync(input);
        }
    }
}
