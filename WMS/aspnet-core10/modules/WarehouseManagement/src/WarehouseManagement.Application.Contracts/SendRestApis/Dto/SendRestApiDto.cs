using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace WarehouseManagement.SendRestApis.Dto
{
    public class SendRestApiDto : FullAuditedEntityDto<int>
    {
        /// <summary>
        /// 接口调用方IP
        /// </summary>
        public string MsgFrom { get; set; }
        /// <summary>
        /// 请求类型(方法名)
        /// </summary>
        public string ReqTyp { get; set; }
        /// <summary>
        /// 请求消息体
        /// </summary>
        public string ReqMsg { get; set; }
        /// <summary>
        /// 接口调用处理状态(9:已处理, 1:未处理, 2: 异常消息)
        /// </summary>
        public string RcptStatus { get; set; }


    }
}
