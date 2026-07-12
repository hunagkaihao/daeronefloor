using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.StorageBoxs.Dto
{
    public class PutShelfBeforeTestInput
    {
        [Required]
        /// <summary>
        /// 托盘ID
        /// </summary>
        public string StorageBoxBarCode { get; set; }
        [Required]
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

        //后面可能需要补充检验科室、检验计划

        /// <summary>
        /// 数量
        /// </summary>
        public System.Decimal Quantity { get; set; }
        /// <summary>
        /// 检前流转单号
        /// </summary>
        /// <summary>
        /// 检前流转单号
        /// </summary>
        public string TestBeforeOrderNO { get; set; }
        /// <summary>
        /// 委托单号
        /// </summary>
        public string EntrustOrderNO { get; set; }

        /// <summary>
        /// 检校部门
        /// </summary>
        public string TestDepartment { get; set; }
        /// <summary>
        /// 检校点
        /// </summary>
        public string TestSiteName { get; set; }
        /// <summary>
        /// 检校点位置
        /// </summary>
        public string TestSitePosition { get; set; }
        /// <summary>
        /// 站点编号
        /// </summary>
        public string StationCode { get; set; }

    }
}
