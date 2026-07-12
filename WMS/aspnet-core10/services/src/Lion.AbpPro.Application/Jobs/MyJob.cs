using System;
using System.Threading.Tasks;
using WarehouseManagement.IOControls;

namespace Lion.AbpPro.Jobs
{
    public class MyJob : IRecurringJob
    {
        private readonly IOControlManager _iOControlManager;
        public MyJob(IOControlManager iOControlManager)
        {
            _iOControlManager=iOControlManager;
        }
        public async Task ExecuteAsync()
        {
            await _iOControlManager.MonitorStatusAsync();
            //Console.WriteLine($"job 测试- {DateTime.Now}");
            //return Task.CompletedTask;
        }
    }
}