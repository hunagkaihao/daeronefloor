using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecs.Domain.DaerSsx.Models
{
    public class OutBoxTask
    {
        [Key]
        public int Id { get; set; }
        public string? SupplierCode { get; set; }
        public int BoxCount { get; set; }
        public string? Status { get; set; } // "pending", "completed"  
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

}
