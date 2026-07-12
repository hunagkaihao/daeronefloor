using Lion.AbpPro.Extension.Customs.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.StorageBoxs.Dto
{
    public class RcljZmcallPCDto : PagingBase
    {
        public string Order { get; set; }

        public string ProcessStatus { get; set; }
        public string Materialstatus { get; set; }

        public string GoodsCode { get; set; }
        public string GoodsName { get; set; }
        public string GoodsProperty1 { get; set; }
        public string GoodsProperty2 { get; set; }
        public bool NeiQuan { get; set; }
        public bool WaiQuan { get; set; }

        /// <summary>
        /// 容器编号（模糊匹配，空则不限定）
        /// </summary>
        public string BoxCode { get; set; }

        /// <summary>
        /// 所在货位/库位编码（模糊匹配，空则不限定）
        /// </summary>
        public string CellCode { get; set; }

        public string Filter { get; set; }
        public DateTime StartCreationTime { get; set; }

        public DateTime EndCreationTime { get; set; }
    }
}
