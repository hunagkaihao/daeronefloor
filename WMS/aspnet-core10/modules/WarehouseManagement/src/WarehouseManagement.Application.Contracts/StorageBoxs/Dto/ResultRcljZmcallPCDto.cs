using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.StorageBoxs.Dto
{
    public class ResultRcljZmcallPCDto
    {
        public string BoxCode { get; set; }
        public string CellCode { get; set; }
        

        public string GoodsCode { get; set; }

        public string GoodsName { get; set; }

        public string ProcessStatusCode { get; set; }
        public string MaterialStatusCode { get; set; }

        public string GoodsProperty2 { get; set; }
        public string GoodsProperty1 { get; set; }

        public decimal Number { get; set; }
        public decimal Quantity { get; set; }

        /// <summary>
        /// 入库时间
        /// </summary>
        public DateTime CreateTime { get; set; }

    }
}
