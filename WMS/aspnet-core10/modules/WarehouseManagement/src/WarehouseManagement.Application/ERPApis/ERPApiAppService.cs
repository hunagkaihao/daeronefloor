using WarehouseManagement.ERPApis.Dto;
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
using WarehouseManagement.Goodss;
using WarehouseManagement.StorageBoxs;
using WarehouseManagement.Cells;
using System.Net.Http;
using Lion.AbpPro.Extension.Customs.Http;

namespace WarehouseManagement.ERPApis
{
    //[Authorize(WarehouseManagementPermissions.ERPApiManagement.Default)]
    public class ERPApiAppService : WarehouseManagementAppService,
         IERPApiAppService //implement the IERPApiAppService
    {
        //private readonly IRepository<ERPApi, Guid> _eRPApiRepository;
        /// <summary>
        ///  注意 为了快速直接注入仓库层 规范上是不允许的
        ///  这里注入仓储也只是为了查询分页
        ///  如果是其他的操作全部通过对应manger进行操作
        /// </summary>
        private readonly ERPApiManager _eRPApiManagement;
        public ERPApiAppService(
            ERPApiManager eRPApiManagement)
        {
            _eRPApiManagement = eRPApiManagement;
        }

        /// <summary>
        /// 获取WMS中的物料库存
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task<List<WMSGoodsOutDto>> GetWMSStocksAsync(List<WMSGoodsDto> input)
        {
            return _eRPApiManagement.GetWMSStocksAsync(input);
        }
        /// <summary>
        /// 申请WMS出库
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task ApplyStockOutAsync(ApplyStockOutInput input)
        { 
            return _eRPApiManagement.ApplyStockOutAsync(input);
        }
        /// <summary>
        /// 申请WMS入库
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task ApplyStockInAsync(ApplyStockInInput input)
        {
            return _eRPApiManagement.ApplyStockInAsync(input);
        }
        public Task<List<GoodsInBox>> GetGoodsListByAPIAsync(GetGoodsListInput input)
        {
            return null;
        }
        
    }
}
