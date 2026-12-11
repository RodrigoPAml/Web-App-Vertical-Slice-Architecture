using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace TasksManager.API.DI
{
    public static class AuthDependencyInjection
    {
        public static IServiceCollection AddAuth(this IServiceCollection services, IConfiguration configuration)
        {
            var secret = configuration["Jwt:SecretKey"]!;

            services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer           = true,
                        ValidateAudience         = true,
                        ValidateLifetime         = true,
                        ValidateIssuerSigningKey  = true,
                        ValidIssuer              = configuration["Jwt:Issuer"],
                        ValidAudience            = configuration["Jwt:Audience"],
                        IssuerSigningKey         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret))
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = ctx =>
                        {
                            if (ctx.Request.Cookies.TryGetValue("auth_token", out var token))
                                ctx.Token = token;

                            return Task.CompletedTask;
                        },
                        // A valid signature is not enough: the token may have been revoked by a logout.
                        OnTokenValidated = async ctx =>
                        {
                            var jti = ctx.Principal?.FindFirstValue(JwtRegisteredClaimNames.Jti);
                            var db = ctx.HttpContext.RequestServices.GetRequiredService<TasksManagerDbContext>();

                            if (jti is null || await db.RevokedTokens.AnyAsync(t => t.Jti == jti, ctx.HttpContext.RequestAborted))
                                ctx.Fail("Token revoked.");
                        }
                    };
                });

            services.AddAuthorization();

            return services;
        }
    }
}
