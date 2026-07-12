using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WarehouseManagement.StorageBoxs.Dto
{
    public class UpdateStorageBoxDetailDto
    {
        [Required]
        public int Id { get; set; }
        /// <summary>
        /// 托盘ID
        /// </summary>
        public int StorageBoxId { get; set; }
        /// <summary>
        /// 物料ID
        /// </summary>
        public int GoodsId { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public System.Decimal Quantity { get; set; }
        /// <summary>
        /// 物料批次号
        /// </summary>
        public string GoodsBatchNo { get; set; }
        /// <summary>
        /// 检前流转单号
        /// </summary>
        public string TestBeforeOrderNO { get; set; }
        /// <summary>
        /// 检后流转单单号
        /// </summary>
        public string TestAfterOrderNO { get; set; }
        /// <summary>
        /// 委托单号
        /// </summary>
        public string EntrustOrderNO { get; set; }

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
        /// 备注
        /// </summary>
        public string StorageBoxDetailRemark { get; set; }

    }
}
