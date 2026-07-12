using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Uow;
using WarehouseManagement.StockTasks;
using WarehouseManagement.Cells;
using WarehouseManagement.StorageBoxs;
using WarehouseManagement.Goodss;
using Newtonsoft.Json;
using WarehouseManagement.ReceiveRestApis.Dto;
using WarehouseManagement.SendRestApis.Dto;
using System.Net.Http;
using Serilog;
using Lion.AbpPro.Extension.Customs.Http;
using Lion.AbpPro.ConfigurationOptions;
using Microsoft.Extensions.Options;
using WarehouseManagement.StockTasks.Aggregates;

namespace WarehouseManagement.SendRestApis
{
    public class Test_SendRestApiManager : SendRestApiDomainService
    {

        public Test_SendRestApiManager()
        {

        }

        /// <summary>
        /// 调用ERP入库过账
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task SendAccountIntoOrder(StockTask stockTask)
        {

        }
        /// <summary>
        /// 调用ERP出库过账
        /// </summary>
        /// <param name="stockTask"></param>
        /// <returns></returns>
        public async Task SendAccountOutOrder(StockTask stockTask)
        {

        }

    }
}
