using Ecs.Domain.Alloting;
using Ecs.Domain.DaerSsx;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecs.Service.DaerSsx
{
    public static class DaerSsxSvcRegExtensions
    {
        public static IServiceCollection RegisterDaerSsxService(this IServiceCollection services)
        {
            services.AddSingleton<IDaerSsxService, DaerSsxService>();
           
            return services;
        }

        public static IServiceProvider StartDaerSsxService(this IServiceProvider provider)
        {
            //ExitButtonServer? exitButtonServer = provider.GetService<ExitButtonServer>();
            //exitButtonServer?.RunAsync();
            return provider;
        }

    }
}
