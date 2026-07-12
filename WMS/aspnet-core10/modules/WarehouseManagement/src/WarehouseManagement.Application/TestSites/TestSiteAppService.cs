using WarehouseManagement.TestSites.Dto;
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
using WarehouseManagement.TestSites;
using System.Net.Http;
using Lion.AbpPro.Extension.Customs.Http;

namespace WarehouseManagement.TestSites
{
    //[Authorize(WarehouseManagementPermissions.TestSiteManagement.Default)]
    public class TestSiteAppService : WarehouseManagementAppService,
         ITestSiteAppService //implement the ITestSiteAppService
    {
        //private readonly IRepository<TestSite, Guid> _testSiteRepository;
        /// <summary>
        ///  注意 为了快速直接注入仓库层 规范上是不允许的
        ///  这里注入仓储也只是为了查询分页
        ///  如果是其他的操作全部通过对应manger进行操作
        /// </summary>
        private readonly ITestSiteRepository _testSiteRepository;
        private readonly TestSiteManager _testSiteManagement;
        //private readonly IHttpClientFactory _httpClientFactory;
        public TestSiteAppService(ITestSiteRepository testSiteRepository,
            TestSiteManager testSiteManagement)
        {
            _testSiteRepository = testSiteRepository;
            _testSiteManagement = testSiteManagement;
            //_testSiteManager = testSiteManager;
            //GetPolicyName = TestSiteStorePermissions.TestSites.Default;
            //GetListPolicyName = TestSiteStorePermissions.TestSites.Default;
            //CreatePolicyName = TestSiteStorePermissions.TestSites.Create;
            //UpdatePolicyName = TestSiteStorePermissions.TestSites.Edit;
            //DeletePolicyName = TestSiteStorePermissions.TestSites.Delete;
            //_httpClientFactory = httpClientFactory;
        }
        //[Authorize(WarehouseManagementPermissions.TestSiteManagement.Create)]
        public async Task<TestSiteDto> CreateAsync(CreateTestSiteDto input)
        {
            //var testSiteEntity = base.ObjectMapper.Map<CreateTestSiteDto, TestSite>(input);
            //var testSite=  await _testSiteRepository.InsertAsync(testSiteEntity);
            var testSite = await _testSiteManagement.CreateAsync(input.TestDepartment,input.TestSiteName,input.TestSitePosition,input.StationCode);
            return  base.ObjectMapper.Map<TestSite, TestSiteDto>(testSite);
        }

        public async Task<PagedResultDto<TestSiteDto>> GetPagingListAsync(PagingTestSiteListInput input)
        {

            // 通过access token 获取用户信息
            //Dictionary<string, string> headers = new Dictionary<string, string>
            //    { { "Authorization", $"Bearer {accessToken}" } };
            //var response =
            //    await _httpClientFactory.PostAsync<PagingTestSiteListInput, PagedResultDto<TestSiteDto>>("agv", "http://localhost:44315/TestSites/stationpage", new PagingTestSiteListInput() { PageIndex=1,PageSize=10});


            var result = new PagedResultDto<TestSiteDto>();
            var totalCount = await _testSiteRepository.GetPagingCountAsync(input.Filter);
            result.TotalCount = totalCount;
            if (totalCount <= 0) return result;

            var entities = await _testSiteRepository.GetPagingListAsync(input.Filter, input.PageSize,
                input.SkipCount, false);
            result.Items = ObjectMapper.Map<List<TestSite>, List<TestSiteDto>>(entities);

            return result;
        }
        /// <summary>
        /// 更新用户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        //[Authorize(WarehouseManagementPermissions.TestSiteManagement.Update)]
        public virtual async Task<TestSiteDto> UpdateAsync(UpdateTestSiteDto input)
        {
            var testSite= await _testSiteManagement.UpdateAsync(input.Id, input.TestDepartment, input.TestSiteName, input.TestSitePosition, input.StationCode);
            return base.ObjectMapper.Map<TestSite, TestSiteDto>(testSite);
        }

        /// <summary>
        /// 删除用户
        /// </summary>
        //[Authorize(WarehouseManagementPermissions.TestSiteManagement.Delete)]
        public virtual async Task DeleteAsync(IdIntInput input)
        {
            await _testSiteManagement.DeleteAsync(input.Id);
            //await _testSiteRepository.DeleteAsync(input.Id);
        }

        /// <summary>
        /// 获取所有库位
        /// </summary>
        /// <returns></returns>
        public async Task<ListResultDto<TestSiteDto>> AllListAsync()
        {
            List<TestSite> source =
                await _testSiteRepository.GetListAsync()
                    .ConfigureAwait(continueOnCapturedContext: false);
            return new ListResultDto<TestSiteDto>(
                base.ObjectMapper.Map<List<TestSite>, List<TestSiteDto>>(source));
        }

    }
}
