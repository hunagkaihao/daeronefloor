using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lion.AbpPro.Extension.Customs.Dtos;

namespace WarehouseManagement.StorageBoxs.Dto
{
    public class PageStorageBoxDetailByOrderandGoods: PagingBase
    {
        public string Order { get; set; }
        public string GoodsCode { get; set; }
        public string GoodsName { get; set; }
        public string GoodsProperty1 { get; set; }
        public string GoodsProperty2 { get; set; }
        public bool NeiQuan { get; set; }
        public bool WaiQuan { get; set; }
 
        public string Filter { get; set; }
        public DateTime StartCreationTime { get; set; }

        public DateTime EndCreationTime { get; set; }
    }
}
