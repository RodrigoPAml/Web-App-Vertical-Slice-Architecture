using System.Net;
using System.Text.Json;
using FluentValidation;

namespace TasksManager.API.Middleware
{
    public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        private static readonly JsonSerializerOptions _json = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                context.Items[HttpContextItemKeys.Exception] = ex;
                logger.LogError(ex, "Exception: {Message}", ex.Message);
                await HandleAsync(context, ex);
            }
        }

        private static Task HandleAsync(HttpContext context, Exception ex)
        {
            var (status, message) = ex switch
            {
                ValidationException => (HttpStatusCode.BadRequest, ex.Message),
                UnauthorizedAccessException => (HttpStatusCode.Unauthorized, ex.Message),
                ArgumentException => (HttpStatusCode.BadRequest, ex.Message),
                KeyNotFoundException => (HttpStatusCode.NotFound, ex.Message),
                _ => (HttpStatusCode.InternalServerError, "An internal error occurred.")
            };

            var body = JsonSerializer.Serialize(new
            {
                success = false,
                code = (int)status,
                message
            }, _json);

            context.Response.StatusCode = (int)status;
            context.Response.ContentType = "application/json";

            return context.Response.WriteAsync(body);
        }
    }
}
