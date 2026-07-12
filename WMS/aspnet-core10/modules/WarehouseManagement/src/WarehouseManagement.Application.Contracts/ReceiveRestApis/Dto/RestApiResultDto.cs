using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WarehouseManagement.ReceiveRestApis.Dto
{
    public class RestApiResultDto
    {
        public RestApiResultDto(string reqCode, string code, string message, object data =null)
        { 
            ReqCode = reqCode;
            Code = code;
            Message = message;
            Data = data;
        }
        /// <summary>
        /// 请求编号，与传入的参数reqCode保持一致。
        /// </summary>
        [Required]
        public string ReqCode { get; set; }
        /// <summary>
        /// 结果码： 0-成功，1~N-失败“0” 成功
        /// “1” 参数错误，需要重发
        /// “6” 报文已处理，无需重发
        /// “99” 其他未知错误，需要重发
        /// </summary>
        [Required]
        public string Code { get; set; }
        /// <summary>
        /// 0：成功 1~N：失败原因
        /// </summary>
        [Required]
        public string Message { get; set; }
        /// <summary>
        ///  返回的数据结构
        /// </summary>
        public object? Data { get; set; }

    }
}
