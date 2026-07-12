using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.StorageBoxs.Dto
{
    public class BindGoodssInput
    {
        [Required]
        /// <summary>
        /// 托盘条码
        /// </summary>
        public string StorageBoxBarCode { get; set; }
        /// <summary>
        /// 组盘明细
        /// </summary>
        public List<GoodsInBox> GoodsList { get; set; }       

        //物料状态
        public string MaterialStatus { get; set; }
        //工序状态
        public string ProcessStatus { get; set; }

    }
}
