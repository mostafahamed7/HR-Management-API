using Services;
using Services.Abstruction;
using Shared;

namespace HR_Management_System.Extentions
{
    public static class CoreExtention
    {
        public static IServiceCollection AddCoreServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAutoMapper(ctg => { } ,typeof(Services.AssemblyReferance).Assembly);
            services.AddScoped<IServiceManager, ServiceManager>();
            services.Configure<JwtOptions>(configuration.GetSection("JwtOptions"));
            return services;
        }
    }
}
