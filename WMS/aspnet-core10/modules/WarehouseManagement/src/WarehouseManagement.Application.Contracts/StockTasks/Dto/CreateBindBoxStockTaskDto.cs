using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using WarehouseManagement.StorageBoxs;

namespace WarehouseManagement.StockTasks.Dto
{
    public class CreateBindBoxStockTaskDto
    {
        /// <summary>
        /// 任务类型
        /// </summary>
        public string ManageTypeCode { get; set; }
        /// <summary>
        /// 料箱条码
        /// </summary>
        public string StockBarcode { get; set; }
        /// <summary>
        /// 开始库位ID
        /// </summary>
        public int StartCellId { get; set; }
        /// <summary>
        /// 开始库位编码
        /// </summary>
        public string StartCellCode { get; set; }
        /// <summary>
        /// 结束库位ID
        /// </summary>
        public int EndCellId { get; set; }
        /// <summary>
        /// 结束库位编码
        /// </summary>
        public string EndCellCode { get; set; }
        /// <summary>
        /// 任务状态
        /// </summary>
        public String ManageStatus { get; set; }

        //调出仓库
        public String OutWarehouse { get; set; }
        //调入仓库
        public String InWarehouse { get; set; }

        //工号
        public string WorkerCode { get; set; }
        /// <summary>
        /// 组盘明细
        /// </summary>
        public List<GoodsInBox> GoodsList { get; set; }

    }
}
