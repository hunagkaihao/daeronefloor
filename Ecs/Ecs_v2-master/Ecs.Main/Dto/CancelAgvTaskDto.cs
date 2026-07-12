using System;

namespace Ecs.Main.Dto
{
    /// <summary>
    /// RCS 取消任务请求体（hikRpcService/cancelTask）
    /// </summary>
    public class CancelAgvTaskDto
    {
        public CancelAgvTaskDto(string reqCode, string taskCode)
        {
            ReqCode = reqCode;
            ReqTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            ClientCode = "TTWMS";
            TaskCode = taskCode;
        }

        public string ReqCode { get; set; }

        public string ReqTime { get; set; }

        public string ClientCode { get; set; }

        public string? TokenCode { get; set; }

        public string TaskCode { get; set; }

        public string? AgvCode { get; set; }
    }
}
