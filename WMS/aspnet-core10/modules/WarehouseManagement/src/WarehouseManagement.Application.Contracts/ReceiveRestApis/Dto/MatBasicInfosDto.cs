using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WarehouseManagement.ReceiveRestApis.Dto
{
    /// <summary>
    /// 物料接口数据
    /// </summary>
    public class MatBasicInfosDto
    {
        /// <summary>
        /// 操作类型（A-新增或修改，  D-删除）
        /// </summary>
        [Required]
        [StringLength(1)]
        public string OperType { get; set; }
        /// <summary>
        /// 物料编号（PK 主键）
        /// </summary>
        [Required]
        [StringLength(32)]
        public string MatCode { get; set; }
        /// <summary>
        /// 货主编号（PK 主键）
        /// </summary>
        [Required]
        [StringLength(32)]
        public string OwnerCode { get; set; }
        /// <summary>
        /// 物料描述
        /// </summary>
        [Required]
        [StringLength(128)]
        public string MatText { get; set; }
        /// <summary>
        /// 物料主单位（默认为 EA）
        /// </summary>
        [StringLength(16)]
        public string MatUnit { get; set; } = "EA";
        /// <summary>
        /// 物料毛重（单位 g，默认0.001）
        /// </summary>
        public double GroWet { get; set; } = 0.001;
        /// <summary>
        /// 物料类型编号
        /// </summary>
        [StringLength(16)]
        public string MatTypCode { get; set; }
        /// <summary>
        /// 物料组编号
        /// </summary>
        [StringLength(16)]
        public string MatGrpCode { get; set; }
        /// <summary>
        /// ABC 标识
        /// </summary>
        [StringLength(16)]
        public string AbcFlag { get; set; }
        /// <summary>
        /// 最小安全库存（按主单位，        默认 1）
        /// </summary>
        public double MinStkQty { get; set; } = 1;
        /// <summary>
        /// 最大安全库存（按主单位，        默认 1）
        /// </summary>
        public double MaxStkQty { get; set; } = 1;
        /// <summary>
        /// 物料图片 url
        /// </summary>
        [StringLength(256)]
        public string PicUrl { get; set; }
        /// <summary>
        /// 作废标识（0-否，1-是，默认0）
        /// </summary>
        [StringLength(1)]
        public string AbolishFlag { get; set; } = "0";
        /// <summary>
        /// 自定义 1
        /// </summary>
        [StringLength(64)]
        public string MatStr1 { get; set; }
        /// <summary>
        /// 自定义 2
        /// </summary>
        [StringLength(64)]
        public string MatStr2 { get; set; }
        /// <summary>
        /// 自定义 3
        /// </summary>
        [StringLength(64)]
        public string MatStr3 { get; set; }
        /// <summary>
        /// 自定义 4
        /// </summary>
        [StringLength(64)]
        public string MatStr4 { get; set; }
        /// <summary>
        /// 自定义 5
        /// </summary>
        [StringLength(64)]
        public string MatStr5 { get; set; }
        /// <summary>
        /// 自定义 6
        /// </summary>
        [StringLength(64)]
        public string MatStr6 { get; set; }
        /// <summary>
        /// 自定义 7
        /// </summary>
        [StringLength(64)]
        public string MatStr7 { get; set; }
        /// <summary>
        /// 自定义 8
        /// </summary>
        [StringLength(64)]
        public string MatStr8 { get; set; }
        /// <summary>
        /// 自定义 9
        /// </summary>
        [StringLength(64)]
        public string MatStr9 { get; set; }

        #region 有效期管理
        /// <summary>
        /// 有效期管控（0-不启用，1- 启用，默认为 0）
        /// </summary>
        [StringLength(1)]
        public string ValidateFlag { get; set; } = "0";
        /// <summary>
        /// 有效期计算规则（1-生产日期，2-入库日期，3-失效日期，默认为 2）
        /// </summary>
        [StringLength(1)]
        public string ValidateRule { get; set; } = "2";
        /// <summary>
        /// 有效期（单位：天，4 位整数，默认为 9999）
        /// </summary>
        public int ValidatePeriod { get; set; } = 9999;
        /// <summary>
        /// 过期预警时间（单位：天，4 位整数，默认为 0）
        /// </summary>
        public int ExpireWarnTime { get; set; } = 0;
        /// <summary>
        /// 出库提前效期（单位：天，4位整数，默认为 0）
        /// </summary>
        public int OutPriorTime { get; set; } = 0;
        #endregion


    }
}
