using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using WarehouseManagement.StorageBoxs.Aggregates;
using WarehouseManagement.StockTasks.Aggregates;

namespace WarehouseManagement.TestSites
{
    public class TestSiteManager : TestSiteDomainService
    {
        private readonly ITestSiteRepository _testSiteRepository;
        //private readonly IDistributedCache<TestSite> _cache;//设置缓存

        //    public TestSiteManager(
        //ITestSiteRepository TestSiteRepository,
        //IDistributedCache<TestSiteDto> cache)
        //    {
        //        _TestSiteRepository = TestSiteRepository;
        //        _cache = cache;
        //    }

        public TestSiteManager(
            ITestSiteRepository testSiteRepository)
        {
            _testSiteRepository = testSiteRepository;
        }


        public Task<TestSite> CreateAsync(string testDepartment, string testSiteName,
            string testSitePosition, string stationCode)
        {
            var entity = new TestSite(testDepartment, testSiteName, testSitePosition, stationCode);
            return _testSiteRepository.InsertAsync(entity);
        }

        public async Task<TestSite> UpdateAsync(int id, string testDepartment, string testSiteName,
            string testSitePosition, string stationCode)
        {
            var entity = await _testSiteRepository.FindByIdAsync(id);
            if (entity == null)
                throw new UserFriendlyException(message: "检校点不存在");
            entity.Update(testDepartment, testSiteName, testSitePosition, stationCode);
            return await _testSiteRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(int testSiteId)
        {
            var entity = await _testSiteRepository.FindByIdAsync(testSiteId);
            if (entity == null)
                throw new UserFriendlyException(message: "检校点不存在");
            await _testSiteRepository.DeleteAsync(entity);
        }

        public async Task<TestSite> GetByNameAsync(string testSiteName)
        {
            return await _testSiteRepository.FindByNameAsync(testSiteName);
        }

    }
}
