using Microsoft.Extensions.DependencyInjection;
using MyAppcoreCA;
using MyApplicationCA.Contracts.Exceptions;
using MyApplicationCA.Models.Exception;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApplicationCA
{
    public static class DependencyInjectionApplication
    {
        public static IServiceCollection AddAppilicationDI(this IServiceCollection services)
        {
            //services.AddAppcoreDI();
            services.AddSingleton<IExceptionResponseMapper, NotFoundException>();
            //services.AddSingleton<IExceptionResponseMapper, DefaultException>();
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyInjectionApplication).Assembly));
            return services;
        }
    }
}
