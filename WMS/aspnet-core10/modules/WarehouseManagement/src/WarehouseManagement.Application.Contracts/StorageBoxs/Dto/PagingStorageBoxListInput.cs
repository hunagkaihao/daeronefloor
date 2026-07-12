using Lion.AbpPro.Extension.Customs.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace WarehouseManagement.StorageBoxs.Dto
{
    public class PagingStorageBoxListInput : PagingBase
    {
        /// <summary>
        /// 关键字
        /// </summary>
        public string Filter { get; set; }

        /// <summary>
        /// 所在库位编码（Cells.CellCode，模糊匹配）
        /// </summary>
        public string CellCode { get; set; }
    }
}
