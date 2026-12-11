using System.Diagnostics;
using TasksManager.API.Extensions;
using TasksManager.API.Services;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;

namespace TasksManager.API.Middleware
{
    public class HttpRequestLoggingMiddleware(RequestDelegate next, ILogger<HttpRequestLoggingMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            try
            {
                await next(context);
            }
            finally
            {
                stopwatch.Stop();
                await TryLogAsync(context, stopwatch.ElapsedMilliseconds);
            }
        }

        private async Task TryLogAsync(HttpContext context, long durationMs)
        {
            try
            {
                var db = context.RequestServices.GetRequiredService<TasksManagerDbContext>();
                var userContext = context.RequestServices.GetRequiredService<UserContext>();

                var origin = context.Request.Headers["Origin"].ToString();
                var exception = context.Items.TryGetValue(HttpContextItemKeys.Exception, out var exObj) ? exObj as Exception : null;

                var log = new HttpRequestLog
                {
                    Method = context.Request.Method,
                    Path = context.Request.Path.ToString(),
                    QueryParams = context.Request.QueryString.HasValue ? context.Request.QueryString.Value : null,
                    UserEmail = userContext.Email,
                    UserId = userContext.UserId,
                    StatusCode = context.Response.StatusCode,
                    DurationMs = (int)durationMs,
                    Ip = context.GetClientIp(),
                    Origin = string.IsNullOrEmpty(origin) ? null : origin,
                    Error = exception?.ToString(),
                    CreatedAt = DateTime.UtcNow,
                };

                db.HttpRequestLogs.Add(log);
                await db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to record HTTP request log.");
            }
        }
    }
}
