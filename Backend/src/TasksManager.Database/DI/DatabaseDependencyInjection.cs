using TasksManager.Database.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace TasksManager.Infra.Extensions
{
    public static class DatabaseDependencyInjection
    {
        public static IServiceCollection AddDatabaseDI(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<TasksManagerDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            return services;
        }
    }
}