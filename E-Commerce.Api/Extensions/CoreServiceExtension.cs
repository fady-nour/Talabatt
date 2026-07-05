using Services;
using Services.Abstraction.Contract;
using Services.Implementation;

namespace E_Commerce.Api.Extensions
{
    public static class CoreServiceExtension
    {
        public static IServiceCollection AddCoreService(this IServiceCollection services)
        {
            services.AddScoped<IServiceManager, ServiceManager>();
           services.AddAutoMapper(c => { }, typeof(AssemplyRefrenceProf).Assembly);
            return services;
        }
    }
}
