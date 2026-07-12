using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.StorageBoxs
{
    public class PickAssignOutputDto
    {
        /// <summary>
        /// 总数
        /// </summary>
        public decimal Sum { get; set; }
        /// <summary>
        /// 请求出库数量
        /// </summary>
        public List<PickAssignDto> PickAssignDtoList { get; set; }

    }


}
