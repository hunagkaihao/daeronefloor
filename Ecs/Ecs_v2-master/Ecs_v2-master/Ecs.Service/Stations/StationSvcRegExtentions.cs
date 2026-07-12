using Microsoft.Extensions.DependencyInjection;
using Ecs.Domain.Stations;
using Ecs.Service.Stations;




namespace Ecs.Service.Stations
{
    public static class StationSvcRegExtensions
    {
        public static IServiceCollection RegisterStationService(this IServiceCollection services)
        {
            services.AddSingleton<IStationService, StationService>();
           
            return services;
        }

       
    }
}