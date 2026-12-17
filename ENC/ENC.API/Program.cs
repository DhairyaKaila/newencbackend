
using ENC.API.Extensions;
using Swashbuckle.AspNetCore.SwaggerGen;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Register all application services
builder.Services.AddDatabaseServices();
builder.Services.AddRepositories();
builder.Services.AddApplicationServices();
builder.Services.AddDatabaseInitialization(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);

// Configure Swagger/OpenAPI with JWT Bearer support
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ENC API",
        Version = "v1",
        Description = "REST API for Construction Management System."
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Initialize database on startup
// await app.InitializeDatabaseAsync();

// MySQL connectivity check
try
{
    var mysqlCs = app.Configuration.GetConnectionString("MySqlConnection");

    using var mysqlConn =
        new MySqlConnector.MySqlConnection(mysqlCs);

    await mysqlConn.OpenAsync();

    Console.WriteLine("CONNECTED SUCCESSFULLY");
}
catch (Exception ex)
{
    Console.WriteLine($"MySQL connection failed: {ex.Message}");
}

// Enable Swagger in Development and Production
app.UseSwagger();

app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "ENC API v1");
    c.RoutePrefix = string.Empty;
});

// HTTPS redirection
app.UseHttpsRedirection();

// Global exception handling middleware
app.UseMiddleware<ENC.API.Middleware.GlobalExceptionHandler>();

// Authentication and Authorization
app.UseAuthentication();
app.UseAuthorization();

// Map API controllers
app.MapControllers();

app.Run();
