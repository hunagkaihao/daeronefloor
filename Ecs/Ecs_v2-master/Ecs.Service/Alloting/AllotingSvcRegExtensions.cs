using Ecs.Domain.Alloting;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecs.Service.Alloting
{
    public static  class DaerSsxSvcRegExtensions
    {
        public static IServiceCollection RegisterAllotingService(this IServiceCollection services)
        {
            //services.AddSingleton<IAllotingService, AllotingService>();
            //services.AddSingleton<ExitButtonServer>();
            return services;
        }

        public static IServiceProvider StartAllotingService(this IServiceProvider provider)
        {
            //ExitButtonServer? exitButtonServer = provider.GetService<ExitButtonServer>();
            //exitButtonServer?.RunAsync();
            return provider;
        }

    }
}
