using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ScannerServer.Jobs;
using Shared.Logger.LogRegister;
using Shared.Redis.RedisCliReg;

namespace ScannerServer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*以上代码是使用 .NET Core 中的 Generic Host 构建一个主机，并运行一个后台服务。让我逐步解释这段代码的主要部分：

Console.Title = "密集架服务"; - 这一行代码设置了控制台窗口的标题为 "密集架服务"。

IHost host = Host.CreateDefaultBuilder(args).ConfigureServices((context, services) => { ... }).Build(); - 这段代码创建了一个默认的主机构建器，并配置了一些服务。
            在 ConfigureServices 方法中，我们可以注册我们的服务以及其他依赖项。在这个例子中，它注册了一个日志服务和一个 Redis 客户端服务，
            然后根据配置选择注册了不同的 IMjjHelper 实现，并添加了一个后台服务 MjjCommJob。

host.Run(); - 这行代码启动了主机，并运行它，这将使所有已注册的后台服务开始执行。

总的来说，这段代码创建了一个主机并配置了一些服务，然后运行了这个主机，使得注册的后台服务开始执行。这是一个典型的 .NET Core 后台服务的启动和运行过程。*/


            Console.Title = "输送线扫码枪服务";
            IHost host = Host.CreateDefaultBuilder(args).ConfigureServices((context, services) =>
            {
                services = services.RegisterLogger();
                services = services.RegisterRedisClient();
                services.AddHostedService<XQZScanneJob>();
                services.AddHostedService<XQYScanneJob>();
                services.AddHostedService<XHZScanneJob>();
                services.AddHostedService<XHYScanneJob>();
                services.AddHostedService<SZScanneJob>();
                services.AddHostedService<SYScanneJob>();

                services.AddHostedService<HCYScanneJob>();
                services.AddHostedService<HCZScanneJob>();
            }).Build();

            host.Run();
        }
    }
}