using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Validation;

namespace WarehouseManagement.TestSites
{
    public class TestSite : AuditedEntity<int>
    {
        /// <summary>
        /// 检校位置表
        /// </summary>
        private TestSite()
        {
        }
        public TestSite(string testDepartment, string testSiteName ,
            string testSitePosition, string stationCode)
        {
            TestDepartment = testDepartment;
            TestSiteName = testSiteName;
            TestSitePosition = testSitePosition;
            StationCode = stationCode;
        }
        public void Update(string testDepartment, string testSiteName,
            string testSitePosition, string stationCode)
        {
            TestDepartment = testDepartment;
            TestSiteName = testSiteName;
            TestSitePosition = testSitePosition;
            StationCode = stationCode;
        }
        /// <summary>
        /// 检校部门
        /// </summary>
        public string TestDepartment { get; set; }
        /// <summary>
        /// 检校点
        /// </summary>
        public string TestSiteName { get; set; }
        /// <summary>
        /// 检校点位置
        /// </summary>
        public string TestSitePosition { get; set; }
        /// <summary>
        /// 站点编号
        /// </summary>
        public string StationCode { get; set; }

    }
}
