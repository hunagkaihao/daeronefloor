
using Ecs.Service.Plcs;
using Ecs.Service.Stations;
using Shared.Logger.LogRegister;
using Shared.Redis.RedisCliReg;
using Microsoft.Extensions.DependencyInjection;
using Ecs.Service.Alloting;
using Ecs.Service.Scanners;
using Ecs.Service.DaerSsx;


namespace Ecs.Service
{
    public static class EcsServiceRegisterExtensions
    {
        public static IServiceCollection RegisterEcsServices(this IServiceCollection services)
        {
            return services.RegisterLogger()
                           .RegisterRedisClient()
                           .RegisterPlcService()
                           .RegisterStationService()
                           .RegisterDaerSsxService()

                           .RegisterScannerService()
                           .RegisterAllotingService();
                    
        }

        public static IServiceProvider StartEcsService(this IServiceProvider provider)
        {
            return provider.StartAllotingService();
                            
            
        }
    }
}
