using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using MediatR;
using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Authentication.Logout
{
    public class LogoutEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/auth/logout", async (HttpContext ctx, IMediator mediator, CancellationToken ct) =>
            {
                // Anonymous on purpose: logging out with an expired or invalid token must still clear the cookie.
                // When the token is valid (the auth middleware already checked it), it is revoked server-side.
                var principal = ctx.User;
                var jti = principal.FindFirstValue(JwtRegisteredClaimNames.Jti);
                var exp = principal.FindFirstValue(JwtRegisteredClaimNames.Exp);

                if (principal.Identity?.IsAuthenticated == true && jti is not null && long.TryParse(exp, out var expSeconds))
                {
                    var userId = Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier) ?? principal.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : (Guid?)null;

                    await mediator.Send(new LogoutCommand
                    {
                        Jti = jti,
                        UserId = userId,
                        ExpiresAt = DateTimeOffset.FromUnixTimeSeconds(expSeconds).UtcDateTime,
                    }, ct);
                }

                // Must use the same attributes the cookie was created with, or the browser keeps it.
                ctx.Response.Cookies.Delete("auth_token", new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None,
                    Path = "/"
                });

                return Response<bool>.Ok(true).ToApiResult();
            })
            .WithName("Logout")
            .WithTags("Authentication")
            .AllowAnonymous();
        }
    }
}
