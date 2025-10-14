using System.Net;
using System.Text.Json;
using StockApi.Application.Common.Exceptions;
using StockApi.WebApi.Contracts.Common;

namespace StockApi.WebApi.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception occurred.");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            ApiResponse<object> errorResponse;
            int statusCode;

            if (exception is ApiException apiEx)
            {
                statusCode = (int)apiEx.StatusCode;
                errorResponse = new ApiResponse<object>(apiEx.Code, apiEx.Message);
            }
            else
            {
                statusCode = (int)HttpStatusCode.InternalServerError;
                errorResponse = new ApiResponse<object>(
                    ErrorCode.UNCATEGORIZED_EXCEPTION.Code,
                    ErrorCode.UNCATEGORIZED_EXCEPTION.Message
                );
            }

            context.Response.StatusCode = statusCode;
            var json = JsonSerializer.Serialize(errorResponse);
            await context.Response.WriteAsync(json);
        }

    }

    public static class GlobalExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder app)
        {
            return app.UseMiddleware<GlobalExceptionMiddleware>();
        }
    
    }
}