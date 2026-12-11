namespace TasksManager.API.DI
{
    public static class CorsDependencyInjection
    {
        private const string PolicyName = "Frontend";

        public static IServiceCollection AddCorsPolicy(this IServiceCollection services, IConfiguration configuration)
        {
            var origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

            services.AddCors(options =>
            {
                options.AddPolicy(PolicyName, policy =>
                {
                    if (origins.Length > 0)
                        policy.WithOrigins(origins);
                    else
                        policy.AllowAnyOrigin();

                    policy
                        .AllowAnyHeader()
                        .AllowAnyMethod();

                    if (origins.Length > 0)
                        policy.AllowCredentials();
                });
            });

            return services;
        }

        public static WebApplication UseCorsPolicy(this WebApplication app)
        {
            app.UseCors(PolicyName);
            return app;
        }
    }
}
