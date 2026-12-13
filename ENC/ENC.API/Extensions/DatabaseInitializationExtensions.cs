using ENC.API.Interfaces.Data;
using Microsoft.Extensions.Logging;

namespace ENC.API.Extensions
{
    public static class DatabaseInitializationExtensions
    {
        public static async Task<IApplicationBuilder> InitializeDatabaseAsync(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var initializer = scope.ServiceProvider.GetRequiredService<IDatabaseInitializer>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<IDatabaseInitializer>>();
            
            try
            {
                await initializer.InitializeAsync();
                logger.LogInformation("Database initialization completed during application startup");
            }
            catch (Exception ex)
            {
                logger.LogCritical(ex, "Database initialization failed during application startup. Application will not start.");
                throw;
            }

            return app;
        }
    }
}