using TasksManager.API.Middleware;

namespace TasksManager.API.DI
{
    public static class MiddlewareDepedencyInjection
    {
        public static WebApplication UseExceptionHandling(this WebApplication app)
        {
            app.UseMiddleware<ExceptionMiddleware>();
            return app;
        }

        public static WebApplication UseHttpRequestLogging(this WebApplication app)
        {
            app.UseMiddleware<HttpRequestLoggingMiddleware>();
            return app;
        }
    }
}
