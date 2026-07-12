using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecs.Domain.DaerSsx.Models
{
    public class BoxRecord
    {
        [Key]
        public int Id { get; set; }
        public int? TaskId { get; set; } // 改为可空，用于可选关联任务
        public string? SupplierCode { get; set; }
        public string? BoxNumber { get; set; } // 记录的空箱号  
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public OutBoxTask? Task { get; set; } // 导航属性  
    }


}
