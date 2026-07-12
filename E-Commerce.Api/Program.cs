
using Domain.Contracts;
using E_Commerce.Api.Extensions;
using E_Commerce.Api.Factories;
using E_Commerce.Api.Middleware;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Presistence.Data;
using Presistence.Repositories;
using Services;
using Services.Abstraction.Contract;
using Services.Implementation;
using System.Threading.Tasks;

namespace E_Commerce.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddWepApiServices();

            builder.Services.AddInfrastructureService(builder.Configuration);

            //coreservice
            builder.Services.AddCoreService(builder.Configuration);
            
            var app = builder.Build();
            await app.SeedDatabaseAsync();


            // Configure the HTTP request pipeline.
            app.UseMiddleware<GlobalExceptionHandelingMiddleware>();
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
          
        

            app.UseStaticFiles();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
