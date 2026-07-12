using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace WarehouseManagement.StorageBoxs.Aggregates
{
    public class StorageBoxGoods :AuditedEntity
    {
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
        /// 计划子表ID
        /// </summary>
        public int PlanListId { get; set; }


        /// <summary>
        /// 备注
        /// </summary>
        public string StorageBoxDetailRemark { get; set; }
        /// <summary>
        /// 料箱条码
        /// </summary>
        public string BoxBarcode { get; set; }

        /// <summary>
        /// 退库标识
        /// 暂时不用
        /// </summary>
        public int BackFlag { get; set; }
        /// <summary>
        /// 物料批次号
        /// </summary>
        public string GoodsBatchNo { get; set; }
        /// <summary>
        /// 生产日期
        /// </summary>
        public string ProductionTime { get; set; }
        /// <summary>
        /// 质检结果
        /// </summary>
        public string InspectResult { get; set; }
        /// <summary>
        /// 供应商
        /// </summary>
        public string Supplier { get; set; }
        /// <summary>
        /// 到货日期
        /// </summary>
        public string ArrivalDate { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public int StorageListStatus { get; set; }

        private StorageBoxGoods()
        {
        }
        public StorageBoxGoods(int storageBoxId, int goodsId, decimal quantity, string remark = null)
        {
            SetProperties(storageBoxId, goodsId, quantity, remark);
        }

        public void SetProperties(int storageBoxId, int goodsId, decimal quantity, string remark = null)
        {
            StorageBoxId = storageBoxId;
            GoodsId = goodsId;
            Quantity = quantity;
            StorageBoxDetailRemark = remark;
        }

        public void Update(int storageBoxId, int goodsId, decimal quantity, string remark)
        {
            SetProperties(storageBoxId, goodsId, quantity, remark);
        }

        public override object[] GetKeys()
        {
            return new object[] { StorageBoxId, GoodsId };
        }
    }
}
