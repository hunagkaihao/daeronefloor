using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.StockTasks.Dto
{
    public class GoodsOutDto
    {
        /// <summary>
        /// 物料ID
        /// </summary>
        public int GoodsId { get; set; }

        /// <summary>
        /// 物料编码
        /// </summary>
        public string GoodsCode { get; set; }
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
        /// <summary>
        /// 物料批号
        /// </summary>
        public string GoodsProperty1 { get; set; }

        public string EndCode { get; set; }
        /// <summary>
        /// 物料供应商
        /// </summary>
        /// 

        public string GoodsProperty2 { get; set; }



        //调出仓库
        public String OutWarehouse { get; set; }
        //调入仓库
        public String InWarehouse { get; set; }

        public String ProcessStatusCode { get; set; }

        public String MaterialStatusCode { get; set; }
        //工号
        public string WorkerCode { get; set; }
        /// <summary>
        /// 空箱编号
        /// </summary>
        public string EmptyBoxCode { get; set; }
    }
}
