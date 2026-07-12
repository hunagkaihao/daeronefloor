using Microsoft.Extensions.DependencyInjection;
using Ecs.Domain.Plcs;

namespace Ecs.Service.Plcs
{
    public static class PlcSvcRegExtensions
    {
        public static IServiceCollection RegisterPlcService(this IServiceCollection services)
        {
            services.AddSingleton<IPlcService, PlcService>();
            return services;
        }
    }
}