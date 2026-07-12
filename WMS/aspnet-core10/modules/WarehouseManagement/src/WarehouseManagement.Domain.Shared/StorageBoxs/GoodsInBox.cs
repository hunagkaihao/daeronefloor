using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.StorageBoxs
{
    public class GoodsInBox
    {
        /// <summary>
        /// 物料Id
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
        /// 物料规格
        /// </summary>
        public string GoodsSpec { get; set; }
        /// <summary>
        /// 物料单位
        /// </summary>
        public string GoodsUnits { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public System.Decimal Quantity { get; set; }
        /// <summary>
        /// 物料批次号
        /// </summary>
        public string GoodsBatchNo { get; set; }
        /// <summary>
        /// 计划明细ID
        /// </summary>
        public int PlanListId { get; set; } = 0;

        /// <summary>
        /// 订单号
        /// </summary>
        public string GoodsProperty1 { get; set; }
        /// <summary>
        /// 供应商
        /// </summary>
        public string GoodsProperty2 { get; set; }

        /// <summary>
        /// 产品数量
        /// </summary>
        public int GoodsNumber { get; set; }

        //工序状态
        public string ProcessStatus { get; set; }

        //物料状态
        public string Materialstatus { get; set; }

        public string GoodsConstProperty1 { get; set; }
    }
}
