using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace EgitimPlatformu.Application
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // AutoMapper'ı, bu projenin (Application) içindeki tüm profilleri bulacak şekilde kaydetcez
            services.AddAutoMapper(Assembly.GetExecutingAssembly());

            // MediatR'ı, bu projenin (Application) içindeki tüm Handler'ları bulacak şekilde kaydetcez
            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            return services;
        }
    }
}
