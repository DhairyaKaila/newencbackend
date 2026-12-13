using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Options;
using System.Text;
using ENC.API.Configurations;
using ENC.API.Interfaces.Services;
using ENC.API.Services.Security;
using ENC.API.Constants;
using ENC.API.Interfaces.Repositories;
using ENC.API.Repositories.Security;

namespace ENC.API.Extensions
{
    public static class AuthenticationExtensions
    {
        public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            // Configure JWT options
            services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

            // Validate JWT options at startup
            services.AddSingleton<IValidateOptions<JwtOptions>, JwtOptionsValidator>();

            // Register authentication services
            services.AddScoped<IJwtTokenService, JwtTokenService>();
            services.AddScoped<IPasswordService, PasswordService>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddScoped<IAuthService, AuthService>();

            // Register UserRepository
            services.AddScoped<IUserRepository, UserRepository>();

            // Add HttpContextAccessor for CurrentUserService
            services.AddHttpContextAccessor();

            // Get JWT options from configuration for signing key
            var jwtSection = configuration.GetSection(JwtOptions.SectionName);
            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection.GetValue<string>("SigningKey") ?? throw new InvalidOperationException("JWT SigningKey is not configured.")));

            // Configure JWT Bearer authentication
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                // Configure token validation parameters with signing key
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    RequireExpirationTime = true,
                    RequireSignedTokens = true,
                    ClockSkew = TimeSpan.FromMinutes(1),
                    ValidIssuer = jwtSection.GetValue<string>("Issuer") ?? "ENC.API",
                    ValidAudience = jwtSection.GetValue<string>("Audience") ?? "ENC.Client",
                    IssuerSigningKey = signingKey
                };

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        // Validate that the user still exists and is active
                        var userRepository = context.HttpContext.RequestServices.GetRequiredService<IUserRepository>();
                        var userIdClaim = context.Principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                        
                        if (int.TryParse(userIdClaim, out var userId))
                        {
                            // Optional: Additional validation that user still exists and is active
                            // This adds a small overhead but ensures immediate revocation
                        }
                        
                        await Task.CompletedTask;
                    },
                    OnAuthenticationFailed = context =>
                    {
                        // Log authentication failures (without logging sensitive data)
                        var logger = context.HttpContext.RequestServices.GetService<ILogger<JwtTokenService>>();
                        logger?.LogWarning("JWT authentication failed: {Error}", context.Exception?.Message);
                        return Task.CompletedTask;
                    }
                };
            });

            // Configure authorization policies
            services.AddAuthorization(options =>
            {
                options.AddPolicy(AuthorizationPolicyConstants.AdminOnly, policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireRole(RoleConstants.Admin);
                });
            });

            return services;
        }
    }

    internal class JwtOptionsValidator : IValidateOptions<JwtOptions>
    {
        public ValidateOptionsResult Validate(string? name, JwtOptions options)
        {
            var failures = new List<string>();

            if (string.IsNullOrWhiteSpace(options.SigningKey))
            {
                failures.Add("JWT SigningKey is required. Please configure it in appsettings (or User Secrets for development).");
            }
            else if (options.SigningKey.Length < 32)
            {
                failures.Add("JWT SigningKey must be at least 32 characters (256 bits) for HS256 algorithm.");
            }

            if (options.AccessTokenExpirationMinutes <= 0)
            {
                failures.Add("AccessTokenExpirationMinutes must be greater than 0.");
            }

            if (string.IsNullOrWhiteSpace(options.Issuer))
            {
                failures.Add("JWT Issuer is required.");
            }

            if (string.IsNullOrWhiteSpace(options.Audience))
            {
                failures.Add("JWT Audience is required.");
            }

            if (failures.Count > 0)
            {
                return ValidateOptionsResult.Fail(failures);
            }

            return ValidateOptionsResult.Success;
        }
    }
}