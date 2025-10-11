using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyAppcoreCA.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyAppcoreCA
{
    public static class DependencyInjectionAppCore
    {
        public static IServiceCollection AddAppcoreDI(this IServiceCollection services,IConfiguration configuration)
        {
            services.Configure<ConnectionStringOptions>(configuration.GetSection(ConnectionStringOptions.SectionName));
            return services;
        }
    }
}
