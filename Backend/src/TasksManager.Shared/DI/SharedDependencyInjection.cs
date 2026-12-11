using TasksManager.Shared.Services.Logging;
using TasksManager.Shared.Services.Logging.EntityLogs;
using TasksManager.Shared.Services.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace TasksManager.Shared.DI
{
    public static class SharedDependencyInjection
    {
        public static IServiceCollection AddSharedDI(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<JwtService>();
            services.AddScoped<HashService>();
            services.AddScoped<LogService>();
            services.AddScoped<FieldChangeLogService>();
            services.AddScoped<UserLogService>();
            services.AddScoped<BoardLogService>();
            services.AddScoped<TaskLogService>();
            services.AddScoped<EncryptionService>();

            return services;
        }
    }
}
