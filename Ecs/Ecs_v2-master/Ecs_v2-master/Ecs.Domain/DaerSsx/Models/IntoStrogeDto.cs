using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecs.Domain.DaerSsx.Models
{
    /// <summary>
    /// 入库信息结果dto
    /// </summary>
    public class IntoStrogeDto
    {
        public string? Cpocode { get; set; } //订单号
        public string? Ipoquantity { get; set; }//  订单数量
        public string? Inquantity { get; set; }//入库数量
    }
}
