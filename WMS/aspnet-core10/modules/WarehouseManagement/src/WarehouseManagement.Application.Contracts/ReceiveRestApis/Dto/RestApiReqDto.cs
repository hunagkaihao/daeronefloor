using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WarehouseManagement.ReceiveRestApis.Dto
{
    public class RestApiReqDto<T>
    {
        /// <summary>
        /// 请求编号，与传入的参数reqCode保持一致。
        /// </summary>
        [Required]
        public string ReqCode { get; set; }
        public T Data { get; set; }

    }
}
