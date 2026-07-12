using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;
using WarehouseManagement.Cells;

namespace WarehouseManagement.StorageBoxs.Dto
{
    public class StorageBoxDetailDto : AuditedEntityDto<int>
    {
        /// <summary>
        /// 托盘、料箱条码
        /// </summary>
        public string StorageBoxBarcode { get; set; }
        public string CellCode { get; set; }
        public string CellStatus { get; set; }

        public string CellRunStatus { get; set; }
        /// <summary>
        /// 物料编码
        /// </summary>
        public int GoodsId { get; set; }
        /// <summary>
        /// 物料编码
        /// </summary>
        public string GoodsCode { get; set; }
        /// <summary>
        /// 物料名称
        /// </summary>
        public string GoodsName { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public int GoodsNumber { get; set; }
        /// <summary>
        /// 物料规格
        /// </summary>
        public string GoodsSpec { get; set; }
        /// <summary>
        /// 物料品牌
        /// </summary>
        public string GoodsBand { get; set; }
        /// <summary>
        /// 物料批次号
        /// </summary>
        public string GoodsBatchNo { get; set; }
        /// <summary>
        /// 物料单位
        /// </summary>
        public string GoodsUnits { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public System.Decimal Quantity { get; set; }
        /// <summary>
        /// 检前流转单号
        /// </summary>
        public string TestBeforeOrderNO { get; set; }
        /// <summary>
        /// 检后流转单号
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
        /// 订单号
        /// </summary>
        public string GoodsProperty1 { get; set; }
 
        /// <summary>
        /// 镀层
        /// </summary>
        public string GoodsConstProperty1 { get; set; }
        public int StorageBoxId { get; set; }
        public string GoodsProperty2 { get; set; }
        
    }
}
