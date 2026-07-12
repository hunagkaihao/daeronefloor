using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;

namespace Lion.AbpPro.NotificationManagement.Hubs
{
    public class ChatHub : Hub
    {
        public Task SendMsg(ChatMessageInfo info)
        {
            //这里的Show代表是客户端的方法，具体可以细看SignalR的说明
            return Clients.All.SendAsync("Show", info.UserName + ":" + info.Message);
        }
    }
    public class ChatMessageInfo
    {
        public string UserName { get; set; }
        public string Message { get; set; }
    }
}
