using System.Net;
using Microsoft.EntityFrameworkCore;
using TasksManager.Shared.Services.Security;

namespace TasksManager.IntegrationTests.Features.Authentication
{
    public class SessionTests(WebApiSetup setup) : IntegrationTest(setup)
    {
        [Fact]
        public async Task Me_WithoutAToken_Returns401()
        {
            var response = await Anonymous.GetAsync("/auth/me");

            response.AssertStatus(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task Me_ReturnsTheSignedInUser()
        {
            var response = await AsAdmin.GetAsync("/auth/me");

            response.AssertStatus(HttpStatusCode.OK);
            var me = await response.DataAsync();
            Assert.Equal(WebApiSetup.Admin.Email, me.GetProperty("email").GetString());
            Assert.True(me.GetProperty("isAdmin").GetBoolean());
        }

        [Fact]
        public async Task Me_ForANormalUser_IsNotAdmin()
        {
            var me = await (await AsAlice.GetAsync("/auth/me")).DataAsync();

            Assert.False(me.GetProperty("isAdmin").GetBoolean());
        }

        [Fact]
        public async Task ATokenForADeletedUser_Returns403OnProtectedData()
        {
            await Setup.WithDbAsync(async db =>
            {
                db.Users.Single(u => u.Id == WebApiSetup.Bob.Id).Deleted = true;
                await db.SaveChangesAsync();
            });

            var response = await AsBob.GetAsync("/boards");

            Assert.NotEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Logout_RevokesTheToken_SoItStopsWorking()
        {
            var client = AsAlice;
            (await client.GetAsync("/auth/me")).AssertStatus(HttpStatusCode.OK);

            (await client.PostAsync("/auth/logout", null)).AssertStatus(HttpStatusCode.OK);

            (await client.GetAsync("/auth/me")).AssertStatus(HttpStatusCode.Unauthorized);
            Assert.Equal(1, await Setup.WithDbAsync(db => db.RevokedTokens.CountAsync()));
        }

        [Fact]
        public async Task Logout_OnlyRevokesTheTokenThatWasUsed()
        {
            var first = AsAlice;
            var second = AsAlice;

            (await first.PostAsync("/auth/logout", null)).AssertStatus(HttpStatusCode.OK);

            (await second.GetAsync("/auth/me")).AssertStatus(HttpStatusCode.OK);
        }

        [Fact]
        public async Task UpdateMyAccount_ChangesTheName()
        {
            var client = AsAlice;

            (await client.PutJsonAsync("/auth/me", new { name = "Alice Renamed" })).AssertStatus(HttpStatusCode.OK);

            var me = await (await client.GetAsync("/auth/me")).DataAsync();
            Assert.Equal("Alice Renamed", me.GetProperty("name").GetString());
        }

        [Fact]
        public async Task UpdateMyAccount_CannotChangeTheProfile()
        {
            var client = AsAlice;

            await client.PutJsonAsync("/auth/me", new { name = "Alice", profile = 1 });

            var me = await (await client.GetAsync("/auth/me")).DataAsync();
            Assert.False(me.GetProperty("isAdmin").GetBoolean());
        }

        [Fact]
        public async Task UpdateMyAccount_WithTheRightCurrentPassword_ChangesThePassword()
        {
            var response = await AsAlice.PutJsonAsync("/auth/me", new { name = "Alice", currentPassword = TestUser.Password, newPassword = "a-brand-new-password" });

            response.AssertStatus(HttpStatusCode.OK);
            var hash = await Setup.WithDbAsync(db => db.Users.Where(u => u.Id == WebApiSetup.Alice.Id).Select(u => u.Password).SingleAsync());
            Assert.True(new HashService().Verify("a-brand-new-password", hash));
            Assert.False(new HashService().Verify(TestUser.Password, hash));
        }

        [Fact]
        public async Task UpdateMyAccount_WithTheWrongCurrentPassword_Returns400_AndKeepsThePassword()
        {
            var response = await AsAlice.PutJsonAsync("/auth/me", new { name = "Alice", currentPassword = "not-the-password", newPassword = "a-brand-new-password" });

            response.AssertStatus(HttpStatusCode.BadRequest);
            Assert.Equal("Current password is incorrect.", await response.MessageAsync());
            var hash = await Setup.WithDbAsync(db => db.Users.Where(u => u.Id == WebApiSetup.Alice.Id).Select(u => u.Password).SingleAsync());
            Assert.True(new HashService().Verify(TestUser.Password, hash));
        }

        [Fact]
        public async Task UpdateMyAccount_NeverStoresThePasswordInTheLog()
        {
            await AsAlice.PutJsonAsync("/auth/me", new { name = "Alice", currentPassword = TestUser.Password, newPassword = "a-brand-new-password" });

            var details = await Setup.WithDbAsync(db => db.LogDetails.Select(d => d.Details).ToListAsync());
            Assert.NotEmpty(details);
            Assert.DoesNotContain(details, d => d.Contains("a-brand-new-password") || d.Contains(TestUser.Password));
        }
    }
}
