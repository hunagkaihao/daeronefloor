using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.StorageBoxs
{
    public class PickAssignDto
    {
        public PickAssignDto()
        {

        }
        public PickAssignDto(int goodsId, int storageDetailId, int storageBoxId, string boxCode, string cellCode, DateTime creationTime,decimal quantity, string goodsBatchNo)
        {
            GoodsId = goodsId;
            StorageDetailId = storageDetailId;
            StorageBoxId = storageBoxId;
            BoxCode = boxCode;
            CellCode = cellCode;
            CreationTime = creationTime;
            Quantity = quantity;
            GoodsBatchNo = goodsBatchNo;

        }
        public PickAssignDto(int goodsId, int storageDetailId, int storageBoxId, DateTime creationTime,decimal quantity, string goodsBatchNo)
        {
            GoodsId = goodsId;
            StorageDetailId = storageDetailId;
            StorageBoxId = storageBoxId;
            CreationTime = creationTime;
            Quantity = quantity;
            GoodsBatchNo = goodsBatchNo;

        }
        /// <summary>
        /// 物料ID
        /// </summary>
        public int GoodsId { get; set; }
        /// <summary>
        /// 托盘明细ID
        /// </summary>
        public int StorageDetailId { get; set; }
        /// <summary>
        /// 计划明细ID
        /// </summary>
        public int PlanListId { get; set; }
        /// <summary>
        /// 托盘ID
        /// </summary>
        public int StorageBoxId { get; set; }
        /// <summary>
        /// 托盘条码
        /// </summary>
        public string BoxCode { get; set; }
        /// <summary>
        /// 库位编码
        /// </summary>
        public string CellCode { get; set; }

        public string CellType { get; set; }

        public DateTime CreationTime { get; set; }
        /// <summary>
        /// 分配数量
        /// </summary>
        public decimal Quantity { get; set; }
        /// <summary>
        /// 物料批次号
        /// </summary>
        public string GoodsBatchNo { get; set; }
        public string GoodsProperty1 { get; set; }
    }
}
