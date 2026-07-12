using Domain.Contracts;
using Microsoft.AspNetCore.Builder;

namespace E_Commerce.Api.Extensions
{
    public static class WepApplicationExtensions
    {
        public static async Task<WebApplication> SeedDatabaseAsync(this WebApplication app)
        {
            using var Scope = app.Services.CreateScope();
            var objectdataseeding = Scope.ServiceProvider.GetRequiredService<IDataSeeding>();
            await objectdataseeding.SeedDataAsync();
            await objectdataseeding.SeedIdentityDataAsync();
            return app;
        }
    }
}
