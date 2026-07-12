using Ecs.Domain.Scanners;
using Microsoft.Extensions.DependencyInjection;

namespace Ecs.Service.Scanners
{
    public static class ScanngerSvcRegExtensions
    {
        public static IServiceCollection RegisterScannerService(this IServiceCollection services)
        {
            services.AddSingleton<IScannerService, ScannerService>();
            return services;
        }
    }
}
