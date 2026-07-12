using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WarehouseManagement.ERPApis.Dto
{
    public class TestAfterOrderDto
    {
        public TestAfterOrderDto()
        {
        }
        /// <summary>
        /// 仪器唯一码
        /// </summary>
        public string GoodsCode { get; set; }
        /// <summary>
        /// 仪器名称
        /// </summary>
        public string GoodsName { get; set; }
        /// <summary>
        /// 型号规格
        /// </summary>
        public string GoodsSpec { get; set; }
        /// <summary>
        /// 委托单号
        /// </summary>
        public string EntrustOrderNO { get; set; }
        /// <summary>
        /// 检后流转单
        /// </summary>
        public string TestAfterOrderNO { get; set; }
        /// <summary>
        /// 上架单号
        /// </summary>
        public string PutShelfOrderNO { get; set; }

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
        /// <summary>
        /// 托盘ID
        /// </summary>
        public string StorageBoxBarCode { get; set; }

    }
}
