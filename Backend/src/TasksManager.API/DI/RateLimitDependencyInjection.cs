using System.Threading.RateLimiting;
using TasksManager.API.Extensions;

namespace TasksManager.API.DI
{
    public static class RateLimitDependencyInjection
    {
        public const string AuthPolicy = "auth";

        // Defaults protect the API. The integration tests raise them, since every request there comes from one IP.
        private const int DefaultGlobalPermitLimit = 100;
        private const int DefaultAuthPermitLimit = 5;

        public static IServiceCollection AddRateLimiting(this IServiceCollection services, IConfiguration configuration)
        {
            var globalLimit = configuration.GetValue<int?>("RateLimiting:GlobalPermitLimit") ?? DefaultGlobalPermitLimit;
            var authLimit = configuration.GetValue<int?>("RateLimiting:AuthPermitLimit") ?? DefaultAuthPermitLimit;

            services.AddRateLimiter(options =>
            {
                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(ctx =>
                {
                    var ip = ctx.GetClientIp();
                    return RateLimitPartition.GetFixedWindowLimiter(ip, _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = globalLimit,
                        Window = TimeSpan.FromMinutes(1),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0,
                    });
                });

                options.AddPolicy(AuthPolicy, ctx =>
                {
                    var ip = ctx.GetClientIp();
                    return RateLimitPartition.GetFixedWindowLimiter($"auth:{ip}", _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = authLimit,
                        Window = TimeSpan.FromMinutes(1),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0,
                    });
                });

                options.OnRejected = async (context, ct) =>
                {
                    context.HttpContext.Response.StatusCode = 429;
                    context.HttpContext.Response.ContentType = "application/json";
                    await context.HttpContext.Response.WriteAsync(
                        "{\"success\":false,\"code\":429,\"message\":\"Too many attempts. Try again shortly.\"}", ct);
                };
            });

            return services;
        }
    }
}
