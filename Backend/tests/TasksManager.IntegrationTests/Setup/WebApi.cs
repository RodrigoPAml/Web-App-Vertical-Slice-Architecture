using System.Net.Http.Headers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Respawn;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;
using TasksManager.Database.Enums;
using TasksManager.Shared.Services.Security;

namespace TasksManager.IntegrationTests
{
    /// <summary>A user the tests can sign in as.</summary>
    public sealed record TestUser(Guid Id, string Name, string Email, UserProfileEnum Profile)
    {
        public const string Password = "password12345";
    }

    /// <summary>
    /// One API host and one database schema shared by the whole run. <see cref="ResetAsync"/> empties the
    /// schema and seeds the users below, so every test starts from the same known state.
    /// </summary>
    public sealed class WebApiSetup : IDisposable
    {
        public static readonly TestUser Admin = new(Guid.Parse("00000000-0000-0000-0000-0000000000a1"), "Test Admin", "admin@test.com", UserProfileEnum.Admin);
        public static readonly TestUser Alice = new(Guid.Parse("00000000-0000-0000-0000-0000000000b1"), "Alice", "alice@test.com", UserProfileEnum.Normal);
        public static readonly TestUser Bob = new(Guid.Parse("00000000-0000-0000-0000-0000000000b2"), "Bob", "bob@test.com", UserProfileEnum.Normal);

        private readonly WebApplicationFactory _factory;
        private readonly Respawner _respawner;
        private readonly string _connectionString;
        private readonly string _passwordHash;

        public WebApiSetup()
        {
            _factory = new WebApplicationFactory();

            // The factory builds the host lazily: touching Services reads the Testing configuration.
            using var scope = _factory.Services.CreateScope();
            var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
            _connectionString = config.GetConnectionString("DefaultConnection");
            var schema = config["Database:Schema"] ?? throw new InvalidOperationException("Database:Schema is not configured.");

            TestDatabase.Recreate(_connectionString, schema);

            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                _respawner = Respawner.CreateAsync(conn, new RespawnerOptions
                {
                    DbAdapter = DbAdapter.Postgres,
                    SchemasToInclude = [schema],
                }).Result;
            }

            // bcrypt is slow on purpose: hash once and reuse it for every seeded user.
            _passwordHash = scope.ServiceProvider.GetRequiredService<HashService>().Hash(TestUser.Password);
        }

        /// <summary>Empties every table and seeds the admin and two normal users.</summary>
        public async Task ResetAsync()
        {
            await using (var conn = new NpgsqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                await _respawner.ResetAsync(conn);
            }

            await using var scope = _factory.Services.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<TasksManagerDbContext>();
            foreach (var u in new[] { Admin, Alice, Bob })
            {
                db.Users.Add(new User
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    Password = _passwordHash,
                    Profile = (int)u.Profile,
                    Active = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                });
            }
            await db.SaveChangesAsync();
        }

        /// <summary>A client with no credentials.</summary>
        public HttpClient CreateAnonymousClient() => _factory.CreateClient();

        /// <summary>
        /// A client signed in as <paramref name="user"/>. The token is made directly, not through /auth/login,
        /// so the login rate limit never gets in the way of the other tests.
        /// </summary>
        public HttpClient CreateClientFor(TestUser user)
        {
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", CreateTokenFor(user));
            return client;
        }

        public string CreateTokenFor(TestUser user)
        {
            using var scope = _factory.Services.CreateScope();
            return scope.ServiceProvider.GetRequiredService<JwtService>()
                .GenerateToken(new PayloadData { Id = user.Id.ToString(), Email = user.Email, Name = user.Name });
        }

        /// <summary>Runs a block against the database directly, to arrange or check data.</summary>
        public async Task<T> WithDbAsync<T>(Func<TasksManagerDbContext, Task<T>> action)
        {
            await using var scope = _factory.Services.CreateAsyncScope();
            return await action(scope.ServiceProvider.GetRequiredService<TasksManagerDbContext>());
        }

        public Task WithDbAsync(Func<TasksManagerDbContext, Task> action) =>
            WithDbAsync(async db => { await action(db); return true; });

        public void Dispose() => _factory.Dispose();
    }
}
