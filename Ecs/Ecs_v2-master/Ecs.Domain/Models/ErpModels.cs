using System;
using System.Collections.Generic;
using System.Runtime;
using System.Security.Principal;

using Ecs.Domain.Models;  // 添加这行引用来使用Domain层的模型

namespace Ecs.Domain.Models
{


    public class ErpLoginResponse
    {
        public bool success { get; set; }
        public int code { get; set; }
        public string msg { get; set; }
        public ErpLoginData data { get; set; }
    }

    public class ErpLoginData
    {
        public string token { get; set; }
        public string u8Token { get; set; }
    }

    public class ErpPushResponse
    {
        public bool success { get; set; }
        public int code { get; set; }
        public string msg { get; set; }
        public string data { get; set; }
    }

    public class ErpPushData
    {
        public string vouchType { get; set; }
        public string vouchId { get; set; }
        public string vouchCode { get; set; }
    }
    

    /// <summary>
    /// 根据ASN获取需要缓存的数量
    /// </summary>
    public class ErpDataAche
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string cordercode { get; set; }
        /// <summary>
        /// ASN单号
        /// </summary>
        public string ccode { get; set; }
        /// <summary>
        /// 订单数量
        /// </summary>
        public int ipoquantity { get; set; } 

    }
}   