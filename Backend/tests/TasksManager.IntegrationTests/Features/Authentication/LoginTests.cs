using System.Net;
using TasksManager.IntegrationTests.Collections;

namespace TasksManager.IntegrationTests.Features.Authentication
{
    // The login endpoint allows 5 attempts a minute per IP, so this class stays under that on purpose.
    // Every other test signs in with a token made directly (see WebApiSetup.CreateClientFor).
    [Collection(DatabaseCollection.Name)]
    public class LoginTests(WebApiSetup setup) : IntegrationTest(setup)
    {
        [Fact]
        public async Task ValidCredentials_Return200_WithTheTokenAndAnHttpOnlyCookie()
        {
            var response = await Anonymous.PostJsonAsync("/auth/login", new { Email = WebApiSetup.Alice.Email, Password = TestUser.Password });

            response.AssertStatus(HttpStatusCode.OK);
            Assert.True((await response.DataAsync()).GetBoolean());

            var cookie = Assert.Single(response.Headers.GetValues("Set-Cookie"), c => c.StartsWith("auth_token="));
            Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task WrongPassword_Returns400()
        {
            var response = await Anonymous.PostJsonAsync("/auth/login", new { Email = WebApiSetup.Alice.Email, Password = "wrong-password-1" });

            response.AssertStatus(HttpStatusCode.BadRequest);
        }

        // Same answer for "no such user" and "wrong password": the API must not reveal which emails exist.
        [Fact]
        public async Task UnknownEmail_GetsTheSameAnswerAsAWrongPassword()
        {
            var unknown = await Anonymous.PostJsonAsync("/auth/login", new { Email = "nobody@test.com", Password = TestUser.Password });
            var wrong = await Anonymous.PostJsonAsync("/auth/login", new { Email = WebApiSetup.Alice.Email, Password = "wrong-password-1" });

            unknown.AssertStatus(HttpStatusCode.BadRequest);
            Assert.Equal(await wrong.MessageAsync(), await unknown.MessageAsync());
        }

        [Fact]
        public async Task AnInactiveUser_CannotSignIn()
        {
            await Setup.WithDbAsync(async db =>
            {
                var bob = db.Users.Single(u => u.Id == WebApiSetup.Bob.Id);
                bob.Active = false;
                await db.SaveChangesAsync();
            });

            var response = await Anonymous.PostJsonAsync("/auth/login", new { Email = WebApiSetup.Bob.Email, Password = TestUser.Password });

            Assert.NotEqual(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
