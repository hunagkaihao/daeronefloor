using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecs.Domain.Alloting.Models
{
    public class CallCash
    {
        [Key]
        public int Id { get; set; }
        public int Post { get; set; }
        public string? Money { get; set; }

        public static implicit operator string?(CallCash? v)
        {
            throw new NotImplementedException();
        }
    }
}
