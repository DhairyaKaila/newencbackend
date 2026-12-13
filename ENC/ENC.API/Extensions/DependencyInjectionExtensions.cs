using ENC.API.Interfaces.Data;
using ENC.API.Interfaces.Repositories;
using ENC.API.Interfaces.Services;
using ENC.API.Data.Connections;
using ENC.API.Data.Initialization;
using ENC.API.Repositories.Master;
using ENC.API.Repositories.Operations;
using ENC.API.Repositories.Security;
using ENC.API.Services.Master;
using ENC.API.Services.Operations;
using ENC.API.Services.Security;
using ENC.API.Services.Health;
using ENC.API.Configurations;
using Microsoft.Extensions.Options;

namespace ENC.API.Extensions
{
    public static class DependencyInjectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Master Services
            services.AddScoped<IConstructionSiteService, ConstructionSiteService>();
            services.AddScoped<IMaterialService, MaterialService>();
            services.AddScoped<IUnitService, UnitService>();
            services.AddScoped<IUserWiseConstructionSiteService, UserWiseConstructionSiteService>();
            services.AddScoped<IVendorService, VendorService>();
            services.AddScoped<IWorkTypeService, WorkTypeService>();

            // Operations Services
            services.AddScoped<IAttachmentService, AttachmentService>();
            services.AddScoped<IICJService, ICJService>();
            services.AddScoped<IMaterialConsumptionService, MaterialConsumptionService>();
            services.AddScoped<IMaterialReceiptService, MaterialReceiptService>();
            services.AddScoped<IMaterialTransferService, MaterialTransferService>();
            services.AddScoped<IVendorPaymentService, VendorPaymentService>();

            // Security Services
            services.AddScoped<IUserService, UserService>();

            // Health Services
            services.AddScoped<IDatabaseHealthCheckService, DatabaseHealthCheckService>();

            return services;
        }

        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            // Master Repositories
            services.AddScoped<IConstructionSiteRepository, ConstructionSiteRepository>();
            services.AddScoped<IMaterialRepository, MaterialRepository>();
            services.AddScoped<IUnitRepository, UnitRepository>();
            services.AddScoped<IUserWiseConstructionSiteRepository, UserWiseConstructionSiteRepository>();
            services.AddScoped<IVendorRepository, VendorRepository>();
            services.AddScoped<IWorkTypeRepository, WorkTypeRepository>();

            // Operations Repositories
            services.AddScoped<IAttachmentRepository, AttachmentRepository>();
            services.AddScoped<IICJRepository, ICJRepository>();
            services.AddScoped<IMaterialConsumptionRepository, MaterialConsumptionRepository>();
            services.AddScoped<IMaterialReceiptRepository, MaterialReceiptRepository>();
            services.AddScoped<IMaterialTransferRepository, MaterialTransferRepository>();
            services.AddScoped<IVendorPaymentRepository, VendorPaymentRepository>();

            // Security Repositories
            services.AddScoped<IUserRepository, UserRepository>();

            return services;
        }

        public static IServiceCollection AddDatabaseServices(this IServiceCollection services)
        {
            services.AddScoped<IDbConnectionFactory, DbConnectionFactory>();
            return services;
        }

        public static IServiceCollection AddDatabaseInitialization(this IServiceCollection services, IConfiguration configuration)
        {
            // Configuration
            services.Configure<DatabaseInitializationOptions>(
                configuration.GetSection(DatabaseInitializationOptions.SectionName));

            // Validation
            services.AddSingleton<IValidateOptions<DatabaseInitializationOptions>, DatabaseInitializationOptionsValidator>();

            // Initialization Services
            services.AddScoped<IDatabaseInitializer, DatabaseInitializer>();
            services.AddScoped<IDatabaseSchemaInitializer, DatabaseSchemaInitializer>();
            services.AddScoped<IDatabaseMigrationService, DatabaseMigrationService>();
            services.AddScoped<IStoredProcedureDeploymentService, StoredProcedureDeploymentService>();
            services.AddScoped<SqlScriptExecutor>();

            return services;
        }
    }

    internal class DatabaseInitializationOptionsValidator : IValidateOptions<DatabaseInitializationOptions>
    {
        public ValidateOptionsResult Validate(string? name, DatabaseInitializationOptions options)
        {
            var failures = new List<string>();

            if (options.CommandTimeoutSeconds <= 0)
            {
                failures.Add("CommandTimeoutSeconds must be greater than 0");
            }

            if (options.LockTimeoutSeconds <= 0)
            {
                failures.Add("LockTimeoutSeconds must be greater than 0");
            }

            if (failures.Count > 0)
            {
                return ValidateOptionsResult.Fail(failures);
            }

            return ValidateOptionsResult.Success;
        }
    }
}