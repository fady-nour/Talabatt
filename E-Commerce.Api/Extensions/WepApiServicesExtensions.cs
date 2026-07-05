using E_Commerce.Api.Factories;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Api.Extensions
{
    public static class WepApiServicesExtensions
    {
        public static IServiceCollection AddWepApiServices(this IServiceCollection services)
        {
            services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = ApiResponseFactory.CustomValidationErrorResponse;

            });
            return services;
        }
    }
}
