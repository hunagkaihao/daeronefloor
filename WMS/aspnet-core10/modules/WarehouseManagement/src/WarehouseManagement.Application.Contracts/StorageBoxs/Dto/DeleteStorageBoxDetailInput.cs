using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.StorageBoxs.Dto
{
    public class DeleteStorageBoxDetailInput
    {
        public int Id { get; set; }

        public int StorageBoxId { get; set; }

        public string StorageBoxCode { get; set; }
        /// <summary>
        /// 新上架缓存料箱
        /// </summary>
        public string NewBoxCode { get; set; }
        /// <summary>
        /// 新上架缓存站台编号
        /// </summary>
        public string CellCode { get; set; }
        /// <summary>
        /// 检前流转单号
        /// </summary>
        public string TestBeforeOrderNO { get; set; }
        /// <summary>
        /// 检后流转单单号
        /// </summary>
        public string TestAfterOrderNO { get; set; }
    }
}
