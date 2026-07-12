using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.AgvTasks.Dto
{
    public class ResultYongYouDto
    {
        //错误信息
        public string Errmsg { get; set; }
        //错误码
        public string Errcode { get; set; }
        //新增成功后返回调拨单号
        public string Id { get; set; }
        //新增成功后返回交易唯一识别码
        public string Tradeid { get; set; }
        //延迟三秒后请求
        public string Ping_after { get; set; }
        //延迟请求地址
        public string Url { get; set; }
    }
}
