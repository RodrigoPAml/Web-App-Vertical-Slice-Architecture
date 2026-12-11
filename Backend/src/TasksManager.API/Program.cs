using TasksManager.API.DI;
using TasksManager.Infra.Extensions;
using TasksManager.Shared.DI;

namespace TasksManager.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDatabaseDI(builder.Configuration);
            builder.Services.AddSharedDI(builder.Configuration);
            builder.Services.AddAuth(builder.Configuration);
            builder.Services.AddCorsPolicy(builder.Configuration);
            builder.Services.AddRateLimiting(builder.Configuration);
            builder.Services.AddSwagger();
            builder.Services.AddServices();

            var app = builder.Build();

            app.UseHttpRequestLogging();
            app.UseExceptionHandling();
            app.UseHttpsRedirection();
            app.UseCorsPolicy();
            app.UseRateLimiter();

            if (app.Environment.IsDevelopment())
                app.UseSwaggerDev();

            app.UseAuthentication();
            app.UseAuthorization();
            app.MapEndpoints();

            app.Run();
        }
    }
}