using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ENC.API.DTOs.Common;

namespace ENC.API.Middleware
{
    public class GlobalExceptionHandler
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(RequestDelegate next, ILogger<GlobalExceptionHandler> logger)
        {
            _next = next ?? throw new ArgumentNullException(nameof(next));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred: {Error}", ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            // Check specific exceptions first (most specific first)
            var response = new ApiResponse { Success = false, Message = "An unexpected error occurred." };
            var statusCode = (int)HttpStatusCode.InternalServerError;

            if (exception is ArgumentNullException argNullEx)
            {
                response = new ApiResponse { Success = false, Message = "Required parameter is missing." };
                statusCode = (int)HttpStatusCode.BadRequest;
            }
            else if (exception is ArgumentException argEx)
            {
                response = new ApiResponse { Success = false, Message = argEx.Message };
                statusCode = (int)HttpStatusCode.BadRequest;
            }
            else if (exception is InvalidOperationException invOpEx)
            {
                response = new ApiResponse { Success = false, Message = invOpEx.Message };
                statusCode = (int)HttpStatusCode.BadRequest;
            }
            else if (exception is UnauthorizedAccessException)
            {
                response = new ApiResponse { Success = false, Message = "Unauthorized access." };
                statusCode = (int)HttpStatusCode.Unauthorized;
            }
            else if (exception is KeyNotFoundException)
            {
                response = new ApiResponse { Success = false, Message = "Resource not found." };
                statusCode = (int)HttpStatusCode.NotFound;
            }

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await context.Response.WriteAsync(jsonResponse);
        }
    }
}