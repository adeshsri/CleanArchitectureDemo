using MyAppcoreCA;
using MyApplicationCA;
using MyInfrastructureCA;

namespace MyApiCA
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApiDI(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAppilicationDI()                
                .AddAppcoreDI(configuration)
                .AddInfrastuctureDI();
            return services;
        }
    }
}
