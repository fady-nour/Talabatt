using Services;
using Services.Abstraction.Contract;
using Services.Implementation;
using Shared.Dtos.Commen;

namespace E_Commerce.Api.Extensions
{
    public static class CoreServiceExtension
    {
        public static IServiceCollection AddCoreService(this IServiceCollection services,IConfiguration configuration)
        {
         
           services.AddAutoMapper(c => { }, typeof(AssemplyRefrenceProf).Assembly);
            services.AddScoped<IServiceManager, ServiceManager>();
            services.Configure<JwtOptions>(configuration.GetSection("JwtOptions"));
            return services;
        }
    }
}
