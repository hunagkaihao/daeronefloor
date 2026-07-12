using Lion.AbpPro.Extension.Customs.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace WarehouseManagement.ERPApis.Dto
{
    public class PagingTestAfterOrdersInput : PagingBase
    {
        /// <summary>
        /// 关键字
        /// </summary>
        public string Filter { get; set; }
        /// <summary>
        /// 检前流转单号
        /// </summary>
        public string TestAfterOrderNO { get; set; }
    }
}
