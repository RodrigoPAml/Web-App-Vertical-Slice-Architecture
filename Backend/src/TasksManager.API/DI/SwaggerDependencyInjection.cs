namespace TasksManager.API.DI
{
    public static class SwaggerDependencyInjection
    {
        public static IServiceCollection AddSwagger(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            return services;
        }

        public static WebApplication UseSwaggerDev(this WebApplication app)
        {
            app.UseSwagger();
            app.UseSwaggerUI();
            
            return app;
        }
    }
}
