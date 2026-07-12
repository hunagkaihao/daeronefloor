using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Validation;

namespace WarehouseManagement.ReceiveRestApis
{
    /// <summary>
    /// 第三方调用接口记录表
    /// </summary>
    public class ReceiveRestApi : FullAuditedEntity<Guid>
    {

        private ReceiveRestApi()
        {
        }
        public ReceiveRestApi(string reqCode,string msgFrom, string reqTyp,
            string reqMsg, string rcptStatus, string data)
        {
            ReqCode = reqCode;
            MsgFrom = msgFrom;
            ReqTyp = reqTyp;
            ReqMsg = reqMsg;
            RcptStatus = rcptStatus;
            Data = data;
        }
        public void Update(string reqCode, string msgFrom, string reqTyp,
            string reqMsg, string rcptStatus, string data)
        {
            ReqCode = reqCode;
            MsgFrom = msgFrom;
            ReqTyp = reqTyp;
            ReqMsg = reqMsg;
            RcptStatus = rcptStatus;
            Data = data;
        }
        /// <summary>
        /// 请求编号
        /// </summary>
        [StringLength(32)]
        public string ReqCode { get; set; }
        /// <summary>
        /// 接口调用方IP
        /// </summary>
        [StringLength(32)]
        public string MsgFrom { get; set; }
        /// <summary>
        /// 请求类型(方法名)
        /// </summary>
        [StringLength(64)]
        public string ReqTyp { get; set; }
        /// <summary>
        /// 请求消息体
        /// </summary>
        public string ReqMsg { get; set; }
        /// <summary>
        /// 接口调用处理状态(9:已处理, 1:未处理, 2: 异常消息)
        /// </summary>
        [StringLength(2)]
        public string RcptStatus { get; set; }
        /// <summary>
        /// 接口调用数据
        /// </summary>
        public string Data { get; set; }

    }
}
