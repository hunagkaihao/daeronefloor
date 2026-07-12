using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;
using WarehouseManagement.StockTasks;

namespace WarehouseManagement.StorageBoxs.Aggregates
{
    public class StorageBoxDetail : AuditedEntity<int>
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
        /// 物料名称
        /// </summary>
        public string GoodsName { get; set; }
        /// <summary>
        /// 物料编码
        /// </summary>
        public string GoodsCode { get; set; }
        /// <summary>
        /// 质量
        /// </summary>
        public System.Decimal Quantity { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public int GoodsNumber { get; set; }
        /// <summary>
        /// 计划子表ID
        /// </summary>
        public int PlanListId { get; set; }
        /// <summary>
        /// 入库时间
        /// </summary>
        public string EntryTime { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        //public string UpdateTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string StorageBoxDetailRemark { get; set; }
        /// <summary>
        /// 料箱条码
        /// </summary>
        public string BoxBarcode { get; set; }
        //批号
        public string GoodsProperty1 { get; set; }
        //供应商
        public string GoodsProperty2 { get; set; }
        public string GoodsProperty3 { get; set; }
        public string GoodsProperty4 { get; set; }
        public string GoodsProperty5 { get; set; }
        public string GoodsProperty6 { get; set; }
        public string GoodsProperty7 { get; set; }
        public string GoodsProperty8 { get; set; }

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
        /// 状态  0，组盘创建 1 入库完成
        /// </summary>
        public int StorageListStatus { get; set; }
        /// <summary>
        /// 物料状态
        /// </summary>
        public string MaterialStatusCode { get; set; }
        /// <summary>
        /// 工序状态
        /// </summary>
        public string ProcessStatusCode { get; set; }

        private StorageBoxDetail()
        {
        }
        public StorageBoxDetail(int storageBoxId, int goodsId, decimal quantity, string goodsBatchNo, int planListId, string goodsProperty1, string goodsProperty2,
     string remark = null)
        {
            //Id = id;
            SetProperties(storageBoxId, goodsId, quantity, goodsBatchNo, planListId, goodsProperty1,goodsProperty2
                , remark);
            StorageListStatus = 0;
        }

        public StorageBoxDetail(int storageBoxId, int goodsId, string goodsName, string goodsCode, int goodsNumber, decimal quantity, string goodsProperty1, string goodsProperty2
            ,string materialStatus , string processStatus
            )
        {
            StorageBoxId = storageBoxId;
            GoodsId = goodsId;
            GoodsName = goodsName;
            GoodsCode = goodsCode;
            GoodsNumber = goodsNumber;
            Quantity = quantity;
            GoodsProperty1 =goodsProperty1;
            GoodsProperty2 = goodsProperty2;
            MaterialStatusCode = materialStatus;
            ProcessStatusCode = processStatus;
        }
        public void SetProperties(int storageBoxId, int goodsId, string goodsName, string goodsCode, int goodsNumber, decimal quantity, string goodsBatchNo, int planListId, string goodsProperty1, string goodsProperty2,
     string remark = null)
        {
            StorageBoxId = storageBoxId;
            GoodsId = goodsId;
            Quantity = quantity;
            GoodsBatchNo = goodsBatchNo;
            PlanListId = planListId;
            StorageBoxDetailRemark = remark;
            GoodsProperty1 = goodsProperty1;
            GoodsProperty2 = goodsProperty2;
            GoodsName = goodsName;
            GoodsCode = goodsCode;
            GoodsNumber = goodsNumber;
        }

        public void SetProperties(int storageBoxId, int goodsId, decimal quantity
            , string goodsBatchNo, int planListId, string goodsProperty1, string goodsProperty2, string remark = null)
        {
            StorageBoxId = storageBoxId;
            GoodsId = goodsId;
            Quantity = quantity;
            GoodsBatchNo = goodsBatchNo;
            PlanListId = planListId;
            StorageBoxDetailRemark = remark;
            GoodsProperty1 = goodsProperty1;
            GoodsProperty2 = goodsProperty2;
        }

        public void SetProperties(int storageBoxId, int goodsId, decimal quantity, string goodsBatchNo
    , string remark = null)
        {
            StorageBoxId = storageBoxId;
            GoodsId = goodsId;
            Quantity = quantity;
            GoodsBatchNo = goodsBatchNo;
            StorageBoxDetailRemark = remark;
        }

        public void UpdateDetail(int storageBoxId, int goodsId, decimal quantity, string goodsBatchNo, string testBeforeOrderNO, string testAfterOrderNO, string remark)
        {
            SetProperties(storageBoxId, goodsId, quantity, goodsBatchNo, remark);
        }
        public void UpdateDetailforStatus(string materialStatus, string processStatus)
        {

            MaterialStatusCode = materialStatus;
            ProcessStatusCode = processStatus;
        }

    }
}
