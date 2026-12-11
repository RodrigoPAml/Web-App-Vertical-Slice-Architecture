using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using TasksManager.Shared.Services.Security;

namespace TasksManager.UnitTests.Security
{
    public class JwtServiceTests
    {
        private const string Secret = "unit-test-secret-key-with-at-least-32-bytes!!";

        private static JwtService CreateService(string days = "7") => new(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                ["Jwt:SecretKey"] = Secret,
                ["Jwt:ExpirationDays"] = days,
                ["Jwt:Issuer"] = "tasks-issuer",
                ["Jwt:Audience"] = "tasks-audience",
            })
            .Build());

        private static readonly PayloadData User = new() { Id = "3f2c8c52-0000-0000-0000-000000000001", Email = "jane@example.com", Name = "Jane Doe" };

        private static JwtSecurityToken Read(string token) => new JwtSecurityTokenHandler().ReadJwtToken(token);

        [Fact]
        public void GenerateToken_CarriesTheUserClaims()
        {
            var token = Read(CreateService().GenerateToken(User));

            Assert.Equal(User.Id, token.Subject);
            Assert.Equal(User.Email, token.Claims.First(c => c.Type == JwtRegisteredClaimNames.Email).Value);
            Assert.Equal(User.Name, token.Claims.First(c => c.Type == JwtRegisteredClaimNames.Name).Value);
            Assert.Equal("tasks-issuer", token.Issuer);
            Assert.Contains("tasks-audience", token.Audiences);
        }

        [Fact]
        public void GenerateToken_ExpiresAfterTheConfiguredDays()
        {
            var token = Read(CreateService("3").GenerateToken(User));

            var expected = DateTime.UtcNow.AddDays(3);
            Assert.InRange((token.ValidTo - expected).TotalMinutes, -2, 2);
        }

        [Fact]
        public void GenerateToken_GivesEveryTokenItsOwnJti()
        {
            var service = CreateService();

            var first = Read(service.GenerateToken(User)).Id;
            var second = Read(service.GenerateToken(User)).Id;

            Assert.False(string.IsNullOrEmpty(first));
            Assert.NotEqual(first, second);
        }

        [Fact]
        public void GenerateToken_IsSignedWithTheConfiguredKey()
        {
            var raw = CreateService().GenerateToken(User);

            var parameters = new TokenValidationParameters
            {
                ValidIssuer = "tasks-issuer",
                ValidAudience = "tasks-audience",
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secret)),
            };
            new JwtSecurityTokenHandler().ValidateToken(raw, parameters, out var validated);
            Assert.NotNull(validated);

            parameters.IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("another-secret-key-with-at-least-32-bytes!!"));
            Assert.ThrowsAny<SecurityTokenException>(() => new JwtSecurityTokenHandler().ValidateToken(raw, parameters, out _));
        }
    }
}
