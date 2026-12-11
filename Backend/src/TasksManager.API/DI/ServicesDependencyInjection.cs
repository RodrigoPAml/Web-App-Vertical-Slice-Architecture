using System.Reflection;
using TasksManager.API.Interfaces;
using TasksManager.API.Services;
using TasksManager.API.Behaviors;
using TasksManager.API.Features.Authentication.Login;
using TasksManager.API.Features.Authentication.Me;
using TasksManager.API.Features.Authentication.Logout;
using TasksManager.API.Features.Authentication.UpdateMyAccount;
using TasksManager.API.Features.Boards.GetMyBoards;
using TasksManager.API.Features.Boards.CreateBoard;
using TasksManager.API.Features.Boards.UpdateBoard;
using TasksManager.API.Features.Boards.DeleteBoard;
using TasksManager.API.Features.Boards.GetBoardAccess;
using TasksManager.API.Features.Boards.SetBoardAccess;
using TasksManager.API.Features.Boards.CreateStep;
using TasksManager.API.Features.Boards.UpdateStep;
using TasksManager.API.Features.Boards.DeleteStep;
using TasksManager.API.Features.Boards.ReorderSteps;
using TasksManager.API.Features.Boards.GetBoardMembers;
using TasksManager.API.Features.Dashboard.GetMyDashboard;
using TasksManager.API.Features.Tasks.CreateTask;
using TasksManager.API.Features.Tasks.UpdateTask;
using TasksManager.API.Features.Tasks.DeleteTask;
using TasksManager.API.Features.Tasks.MoveTask;
using TasksManager.API.Features.Boards.GetBoardTasks;
using TasksManager.API.Features.AdminUsers.GetUsersPaged;
using TasksManager.API.Features.AdminUsers.CreateUser;
using TasksManager.API.Features.AdminUsers.UpdateUser;
using TasksManager.API.Features.AdminUsers.DeleteUser;
using TasksManager.API.Features.AdminLogs.GetLogsPaged;
using TasksManager.API.Features.AdminLogs.GetLogById;
using TasksManager.API.Features.AdminHttpRequestLogs.GetHttpRequestLogsPaged;
using FluentValidation;
using MediatR;

namespace TasksManager.API.DI
{
    public static class ServicesDependencyInjection
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddScoped<UserContext>();
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            // Authentication
            services.AddScoped<LoginRepository>();
            services.AddScoped<MeRepository>();
            services.AddScoped<LogoutRepository>();
            services.AddScoped<UpdateMyAccountRepository>();

            // Boards
            services.AddScoped<GetMyBoardsRepository>();
            services.AddScoped<CreateBoardRepository>();
            services.AddScoped<UpdateBoardRepository>();
            services.AddScoped<DeleteBoardRepository>();
            services.AddScoped<CreateStepRepository>();
            services.AddScoped<UpdateStepRepository>();
            services.AddScoped<DeleteStepRepository>();
            services.AddScoped<ReorderStepsRepository>();

            // Dashboard
            services.AddScoped<GetMyDashboardRepository>();

            // Tasks
            services.AddScoped<CreateTaskRepository>();
            services.AddScoped<UpdateTaskRepository>();
            services.AddScoped<DeleteTaskRepository>();
            services.AddScoped<MoveTaskRepository>();
            services.AddScoped<GetBoardTasksRepository>();
            services.AddScoped<GetBoardMembersRepository>();

            // Admin
            services.AddScoped<GetUsersPagedRepository>();
            services.AddScoped<GetBoardAccessRepository>();
            services.AddScoped<SetBoardAccessRepository>();
            services.AddScoped<CreateUserRepository>();
            services.AddScoped<UpdateUserRepository>();
            services.AddScoped<DeleteUserRepository>();
            services.AddScoped<GetLogsPagedRepository>();
            services.AddScoped<GetLogByIdRepository>();
            services.AddScoped<GetHttpRequestLogsPagedRepository>();

            var assembly = Assembly.GetExecutingAssembly();
            var endpoints = assembly
                .GetTypes()
                .Where(t => typeof(IEndpoint).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

            foreach (var type in endpoints)
                services.AddTransient(typeof(IEndpoint), type);

            return services;
        }

        public static WebApplication MapEndpoints(this WebApplication app)
        {
            foreach (var endpoint in app.Services.GetServices<IEndpoint>())
                endpoint.MapEndpoint(app);

            return app;
        }
    }
}
