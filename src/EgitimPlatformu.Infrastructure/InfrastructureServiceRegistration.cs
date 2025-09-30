using EgitimPlatformu.Application.Interfaces;
using EgitimPlatformu.Infrastructure.Data;
using EgitimPlatformu.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EgitimPlatformu.Infrastructure
{
    public static class InfrastructureServiceRegistration 
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            //DbContext'i appsettings.json'dan okunan ConnectionString ile kaydetcez
            services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            //Repository arayüzü istendiğinde, somut Repository sınıfını vercek
            services.AddScoped<ICourseRepository, CourseRepository>();
            services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();

            return services;
        }
    }
}
