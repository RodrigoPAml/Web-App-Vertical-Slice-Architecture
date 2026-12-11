using MediatR;
using TasksManager.API.Interfaces;
using TasksManager.API.DI;
using TasksManager.Shared.Common;
using TasksManager.API.Extensions;

namespace TasksManager.API.Features.Authentication.Login
{
    public class LoginEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/auth/login", async (LoginCommand command, IMediator mediator, HttpContext ctx, CancellationToken ct) =>
            {
                var result = await mediator.Send(command, ct);

                if (!result.Success)
                    return result.ToApiResult();

                ctx.Response.Cookies.Append("auth_token", result.Data!, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None,
                    MaxAge = TimeSpan.FromDays(7),
                    Path = "/"
                });

                return Response<bool>.Ok(true).ToApiResult();
            })
            .WithName("Login")
            .WithTags("Authentication")
            .AllowAnonymous()
            .RequireRateLimiting(RateLimitDependencyInjection.AuthPolicy);
        }
    }
}