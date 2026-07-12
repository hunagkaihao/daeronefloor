using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.StorageBoxs.Dto
{
    public class DeleteStorageBoxGoodsInput
    {

        [Required]
        public int StorageBoxId { get; set; }
        [Required]
        public int GoodsId { get; set; }
    }
}
