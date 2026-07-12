using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecs.Domain.Alloting.Models
{
    public class EmptyTray
    {
        [Key]
        public int Id { get; set; }
        public string?  TrayCode { get; set; }
    }
}
