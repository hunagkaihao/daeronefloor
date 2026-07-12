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

namespace WarehouseManagement.SendRestApis
{
    /// <summary>
    /// 调用第三方接口记录表
    /// </summary>
    public class SendRestApi : FullAuditedEntity<int>
    {

        private SendRestApi()
        {
        }
        public SendRestApi(string reqCode, string method, string msgFrom, 
            string rcptStatus, string reqMsg, string reqTyp, string sendMsg
            , string sendStatus, string taskCode, string thirdInvokeTyp, string url, string appCode, bool repeatSend)
        {
            ReqCode = reqCode;
            Method = method;
            MsgFrom = msgFrom;
            RcptStatus = rcptStatus;
            ReqTyp = reqTyp;
            ReqMsg = reqMsg;
            SendMsg = sendMsg;
            SendStatus = sendStatus;
            TaskCode = taskCode;
            ThirdInvokeTyp = thirdInvokeTyp;
            Url = url;
            AppCode = appCode;
            RepeatSend = repeatSend;
            
        }
        public void Update(string reqCode, string method, string msgFrom,
            string rcptStatus, string reqMsg, string reqTyp, string sendMsg
            , string sendStatus, string taskCode, string thirdInvokeTyp, string url, string appCode, bool repeatSend)
        {
            ReqCode = reqCode;
            Method = method;
            MsgFrom = msgFrom;
            RcptStatus = rcptStatus;
            ReqTyp = reqTyp;
            ReqMsg = reqMsg;
            SendMsg = sendMsg;
            SendStatus = sendStatus;
            TaskCode = taskCode;
            ThirdInvokeTyp = thirdInvokeTyp;
            Url = url;
            AppCode = appCode;
            RepeatSend = repeatSend;
        }
        /// <summary>
        /// 请求编号
        /// </summary>
        [StringLength(64)]
        public string ReqCode { get; set; }
        /// <summary>
        /// 第三方的方法名
        /// </summary>
        [StringLength(64)]
        public string Method { get; set; }
        /// <summary>
        /// 从哪个rcs或调用方过来, 存ip
        /// </summary>
        [StringLength(32)]
        public string MsgFrom { get; set; }
        /// <summary>
        /// 消息类型(1:rcs, 其他的为第三方平台)
        /// </summary>
        [StringLength(255)]
        public string MsgTyp { get; set; }
        /// <summary>
        /// 接口调用处理状态(9:已处理, 1:未处理, 2: 异常消息)
        /// </summary>
        [StringLength(2)]
        public string RcptStatus { get; set; }
        /// <summary>
        /// 请求消息体
        /// </summary>
        public string ReqMsg { get; set; }
        /// <summary>
        /// 请求类型, 作为接口路径拼接，将方法名需放到method字段
        /// </summary>
        [StringLength(64)]
        public string ReqTyp { get; set; }
        /// <summary>
        /// 发送第三方平台的消息
        /// </summary>
        public string SendMsg { get; set; }
        /// <summary>
        /// 发送状态(1已创建, 3正在发送, 9已完成, 0:发送异常)
        /// </summary>
        [StringLength(2)]
        public string SendStatus { get; set; }
        /// <summary>
        /// 任务id号
        /// </summary>
        [StringLength(64)]
        public string TaskCode { get; set; }
        /// <summary>
        /// 调用第三方方式，webservice、rpc
        /// </summary>
        [StringLength(255)]
        public string ThirdInvokeTyp { get; set; }
        /// <summary>
        /// 调用的完整url
        /// </summary>
        public string Url { get; set; }
        /// <summary>
        /// 应用编号
        /// </summary>
        [StringLength(16)]
        public string AppCode { get; set; }
        /// <summary>
        /// 发送失败是否重发标识
        /// </summary>
        public bool RepeatSend { get; set; }

    }
}
