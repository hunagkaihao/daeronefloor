using Lion.AbpPro.Localization;
using Lion.AbpPro.NotificationManagement.Hubs;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Lion.AbpPro
{
    public class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            //Ìí¼Ó·þÎñ
            services.AddApplication<AbpProHttpApiHostModule>();
            //services.AddSignalR();


        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory)
        {
            app.InitializeApplication();
            app.InitializeLocalization();
            //app.MapHub<ChatHub>("/singalr/chathub");
            //app.UseSignalR(routes => { routes.MapHub<LCHub>("/lchub/signalr"); });
        }
    }
}
