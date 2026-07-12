using Serilog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace WarehouseManagement.StorageBoxs.Aggregates
{
    public class ContainerType : AuditedEntity<int>
    {
        /// <summary>
        /// 容器类型  对应立库\CTU库中的托盘容器
        /// </summary>
        public ContainerType(string ctnrCode, string ctnrName, int length, int width, int depth)
        {
            CtnrCode = ctnrCode;
            CtnrName = ctnrName;
            Length = length;
            Width = width;
            Depth = depth;
        }
        public void Update(string ctnrCode, string ctnrName, int length, int width, int depth)
        {
            CtnrCode = ctnrCode;
            CtnrName = ctnrName;
            Length = length;
            Width = width;
            Depth = depth;
        }
        /// <summary>
        /// 容器类型编号
        /// </summary>
        [Required]
        public string CtnrCode { get; set; }
        /// <summary>
        /// 容器类型名称
        /// </summary>
        public string CtnrName { get; set; }
        /// <summary>
        /// 长度（mm）
        /// </summary>
        public int Length { get; set; }
        /// <summary>
        /// 宽度（mm）
        /// </summary>
        public int Width { get; set; }
        /// <summary>
        /// 深度（mm）
        /// </summary>
        public int Depth { get; set; }
    }
}
