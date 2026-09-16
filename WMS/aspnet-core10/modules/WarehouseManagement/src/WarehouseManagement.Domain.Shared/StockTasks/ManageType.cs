using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.StockTasks
{
    public enum ManageType
    {
        /// <summary>
        /// 无计划组盘入库
        /// </summary>
        NPFullStockIn,
        /// <summary>
        /// 计划组盘入库
        /// </summary>
        HPFullStockIn,
        /// <summary>
        /// 无计划拣选出库
        /// </summary>
        NPSortStockOut,
        /// <summary>
        /// 计划拣选出库
        /// </summary>
        HPSortStockOut,
        /// <summary>
        /// 无计划补盘入库
        /// </summary>
        NPSupllyStockIn,
        /// <summary>
        /// 计划补盘入库
        /// </summary>
        HPSupplyStockIn,
        /// <summary>
        /// 实托盘上架
        /// </summary>
        FullSotckUp,
        /// <summary>
        /// 实托盘下架
        /// </summary>
        FullStockDown,
        /// <summary>
        /// 空托盘入库
        /// </summary>
        EmptyStockIn,
        /// <summary>
        /// 空托盘出库
        /// </summary>
        EmptyStockOut,

        /// <summary>
        /// 封存品出库
        /// </summary>
        SealedGoodsDown,

        /// <summary>
        /// 无计划拣选出库
        /// </summary>
        NpFullStockOut,
        /// <summary>
        /// 批量入库
        /// </summary>
        HPBatchStockIn,
        /// <summary>
        /// 自动盘点下架
        /// </summary>
        HpAnnualCheckDown,
        /// <summary>
        /// 盘盈入库
        /// </summary>
        SurplusIn,
        /// <summary>
        /// 盘亏出库
        /// </summary>
        LossOut,
        /// <summary>
        /// CTU入库
        /// </summary>
        CTUStockIn,
        /// <summary>
        /// CTU出库
        /// </summary>
        CTUStockOut,
        /// <summary>
        /// CTU无计划组盘入库
        /// </summary>
        CTUNPFullStockIn,
        /// <summary>
        /// 无计划拣选出库
        /// </summary>
        CTUNpFullStockOut,

        /// <summary>
        /// 无计划拣选出库到待转区
        /// </summary>
        CTUNpFullStockOutDZ,

        /// <summary>
        /// SSXCTU无计划组盘入库
        /// </summary>
        SSXCTUNPFullStockIn,
        /// <summary>
        /// SSX无计划拣选出库
        /// </summary>
        SSXCTUNpFullStockOut,

        /// <summary>
        /// CTU移库
        /// </summary>
        CTUTransfer,

        /// <summary>
        /// 缓存线空箱入仓库
        /// </summary>
        CacheLineEmptyBoxIn,

        /// <summary>
        /// 热翻空箱入大输送线上层（WMS 类型名未改，兼容旧数据；RCS 模板 F006，终点业务侧固定 92-1-2）
        /// </summary>
        HotOutEmptyToCache,

        /// <summary>
        /// 物料出库且空满交换-使用RKM001模板
        /// </summary>
        CTUNpFullStockOutRKM,

        /// <summary>
        /// 缓存备料快空满交换
        /// </summary>
        HCKMTransfer,

        /// <summary>
        /// 地面-热翻斗备料（CTU搬运至93排备料位，模板F0004）。名称需 ≤20 字符以匹配库表 ManageTypeCode
        /// </summary>
        GrdHotFlipPrepare,

        /// <summary>
        /// 地面缓存区出库（RCS 模板 F021）。名称需 ≤20 字符以匹配库表 ManageTypeCode
        /// </summary>
        GrdCacheAreaStockOut,

        /// <summary>
        /// 滑道搬运
        /// </summary>
        SlideTransfer,

    }
}
