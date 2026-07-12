using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WarehouseManagement.AgvTasks.Dto
{
    public class ResultAgvStatusDto
    {
        public ResultAgvStatusDto()
        {

        }
        public ResultAgvStatusDto(string code, string message, string reqCode)
        {
            Code = code;
            Message = message;
            ReqCode = reqCode;
        }
        /// <summary>
        /// 返回码
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 返回消息
        /// </summary>
        public string Message { get; set; }
        /// <summary>
        /// 请求编号
        /// </summary>
        public string ReqCode { get; set; }
        /// <summary>
        /// 自定义返回数据
        /// </summary>
        public List<ResultAgvStatusListDto> Data { get; set; }

    }
}
