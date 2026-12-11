using System.Net;
using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Enums;
using TasksManager.Shared.Services.Security;

namespace TasksManager.IntegrationTests.Features.AdminUsers
{
    public class AdminUsersTests(WebApiSetup setup) : IntegrationTest(setup)
    {
        private static object NewUser(string email = "new@test.com", string password = "a-long-password", int profile = 0, bool active = true) =>
            new { name = "New User", email, password, profile, active };

        private static object Edit(string name, string email, int profile = 0, bool active = true, string newPassword = null) =>
            new { name, email, profile, active, newPassword };

        [Fact]
        public async Task EveryEndpoint_IsForAdminsOnly()
        {
            var id = WebApiSetup.Bob.Id;

            (await AsAlice.GetAsync("/admin/users")).AssertStatus(HttpStatusCode.Forbidden);
            (await AsAlice.PostJsonAsync("/admin/users", NewUser())).AssertStatus(HttpStatusCode.Forbidden);
            (await AsAlice.PutJsonAsync($"/admin/users/{id}", Edit("X", "x@test.com", profile: 1))).AssertStatus(HttpStatusCode.Forbidden);
            (await AsAlice.DeleteAsync($"/admin/users/{id}")).AssertStatus(HttpStatusCode.Forbidden);
            (await Anonymous.GetAsync("/admin/users")).AssertStatus(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task NonAdminAttempts_ChangeNothing()
        {
            await AsAlice.PostJsonAsync("/admin/users", NewUser());
            await AsAlice.PutJsonAsync($"/admin/users/{WebApiSetup.Alice.Id}", Edit("Alice", WebApiSetup.Alice.Email, profile: 1));

            Assert.Equal(3, await Setup.WithDbAsync(db => db.Users.CountAsync()));
            Assert.Equal(0, await Setup.WithDbAsync(db => db.Users.Where(u => u.Id == WebApiSetup.Alice.Id).Select(u => u.Profile).SingleAsync()));
        }

        [Fact]
        public async Task Create_StoresTheUser_WithAHashedPassword()
        {
            var response = await AsAdmin.PostJsonAsync("/admin/users", NewUser(password: "my-secret-password"));

            response.AssertStatus(HttpStatusCode.OK);
            var id = (await response.DataAsync()).GetProperty("id").GetGuid();
            var user = await Setup.WithDbAsync(db => db.Users.SingleAsync(u => u.Id == id));
            Assert.Equal("new@test.com", user.Email);
            Assert.NotEqual("my-secret-password", user.Password);
            Assert.True(new HashService().Verify("my-secret-password", user.Password));
            Assert.Equal(WebApiSetup.Admin.Id, user.CreatedBy);
        }

        [Fact]
        public async Task Create_WithAnEmailAlreadyInUse_Returns400_EvenInADifferentCase()
        {
            var response = await AsAdmin.PostJsonAsync("/admin/users", NewUser(email: "ALICE@test.com"));

            response.AssertStatus(HttpStatusCode.BadRequest);
            Assert.Equal("This email is already in use.", await response.MessageAsync());
        }

        [Fact]
        public async Task Create_WithAnEmailOfADeletedUser_Returns400()
        {
            await AsAdmin.DeleteAsync($"/admin/users/{WebApiSetup.Bob.Id}");

            var response = await AsAdmin.PostJsonAsync("/admin/users", NewUser(email: WebApiSetup.Bob.Email));

            response.AssertStatus(HttpStatusCode.BadRequest);
        }

        [Theory]
        [InlineData("short")]
        [InlineData("")]
        public async Task Create_WithABadPassword_Returns400(string password)
        {
            (await AsAdmin.PostJsonAsync("/admin/users", NewUser(password: password))).AssertStatus(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task ANewUser_CanBeUsedRightAway()
        {
            await AsAdmin.PostJsonAsync("/admin/users", NewUser(email: "fresh@test.com"));
            var id = await Setup.WithDbAsync(db => db.Users.Where(u => u.Email == "fresh@test.com").Select(u => u.Id).SingleAsync());
            var client = Setup.CreateClientFor(new TestUser(id, "New User", "fresh@test.com", UserProfileEnum.Normal));

            (await client.GetAsync("/boards")).AssertStatus(HttpStatusCode.OK);
            (await client.GetAsync("/admin/users")).AssertStatus(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task List_ReturnsEveryUser_SortedByName()
        {
            var data = await (await AsAdmin.GetAsync("/admin/users")).DataAsync();

            Assert.Equal(3, data.GetProperty("total").GetInt32());
            Assert.Equal(["Alice", "Bob", "Test Admin"], data.GetProperty("items").EnumerateArray().Select(u => u.GetProperty("name").GetString()).ToList());
        }

        [Fact]
        public async Task List_FiltersBySearchProfileAndStatus()
        {
            await Setup.WithDbAsync(async db =>
            {
                db.Users.Single(u => u.Id == WebApiSetup.Bob.Id).Active = false;
                await db.SaveChangesAsync();
            });

            async Task<List<string>> Names(string query) =>
                (await (await AsAdmin.GetAsync($"/admin/users?{query}")).DataAsync()).GetProperty("items").EnumerateArray()
                    .Select(u => u.GetProperty("name").GetString()).ToList();

            Assert.Equal(["Alice"], await Names("search=alice"));
            Assert.Equal(["Alice"], await Names("search=ALICE@TEST"));
            Assert.Equal(["Test Admin"], await Names("profile=1"));
            Assert.Equal(["Bob"], await Names("active=false"));
            Assert.Equal(["Alice", "Test Admin"], await Names("active=true"));
        }

        [Fact]
        public async Task List_SortsAndPages()
        {
            var descending = await (await AsAdmin.GetAsync("/admin/users?sort=2")).DataAsync();
            Assert.Equal("Test Admin", descending.GetProperty("items")[0].GetProperty("name").GetString());

            var page = await (await AsAdmin.GetAsync("/admin/users?page=2&pageSize=2")).DataAsync();
            Assert.Equal(1, page.GetProperty("items").GetArrayLength());
            Assert.Equal(2, page.GetProperty("totalPages").GetInt32());
        }

        [Fact]
        public async Task List_CountsTheBoardsOfEachUser()
        {
            await Arrange.BoardAsync(AsAlice);
            await Arrange.BoardAsync(AsAlice);

            var items = (await (await AsAdmin.GetAsync("/admin/users?search=alice")).DataAsync()).GetProperty("items");

            Assert.Equal(2, items[0].GetProperty("boardCount").GetInt32());
        }

        [Fact]
        public async Task List_WithAnInvalidPageSize_Returns400()
        {
            (await AsAdmin.GetAsync("/admin/users?pageSize=500")).AssertStatus(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Update_ChangesTheUser()
        {
            var response = await AsAdmin.PutJsonAsync($"/admin/users/{WebApiSetup.Bob.Id}", Edit("Robert", "robert@test.com", profile: 1, active: false));

            response.AssertStatus(HttpStatusCode.OK);
            var user = await Setup.WithDbAsync(db => db.Users.SingleAsync(u => u.Id == WebApiSetup.Bob.Id));
            Assert.Equal("Robert", user.Name);
            Assert.Equal("robert@test.com", user.Email);
            Assert.Equal(1, user.Profile);
            Assert.False(user.Active);
            Assert.Equal(WebApiSetup.Admin.Id, user.UpdatedBy);
        }

        [Fact]
        public async Task Update_WithANewPassword_ReplacesIt_AndWithoutOne_KeepsIt()
        {
            var original = await Setup.WithDbAsync(db => db.Users.Where(u => u.Id == WebApiSetup.Bob.Id).Select(u => u.Password).SingleAsync());

            await AsAdmin.PutJsonAsync($"/admin/users/{WebApiSetup.Bob.Id}", Edit("Bob", WebApiSetup.Bob.Email));
            Assert.Equal(original, await Setup.WithDbAsync(db => db.Users.Where(u => u.Id == WebApiSetup.Bob.Id).Select(u => u.Password).SingleAsync()));

            await AsAdmin.PutJsonAsync($"/admin/users/{WebApiSetup.Bob.Id}", Edit("Bob", WebApiSetup.Bob.Email, newPassword: "reset-by-admin-1"));
            var changed = await Setup.WithDbAsync(db => db.Users.Where(u => u.Id == WebApiSetup.Bob.Id).Select(u => u.Password).SingleAsync());
            Assert.True(new HashService().Verify("reset-by-admin-1", changed));
        }

        [Fact]
        public async Task Update_WithAnEmailOfAnotherUser_Returns400()
        {
            var response = await AsAdmin.PutJsonAsync($"/admin/users/{WebApiSetup.Bob.Id}", Edit("Bob", WebApiSetup.Alice.Email));

            response.AssertStatus(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Update_KeepingTheirOwnEmail_IsNotADuplicate()
        {
            (await AsAdmin.PutJsonAsync($"/admin/users/{WebApiSetup.Bob.Id}", Edit("Bobby", WebApiSetup.Bob.Email))).AssertStatus(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Update_AnUnknownUser_Returns404()
        {
            (await AsAdmin.PutJsonAsync($"/admin/users/{Guid.NewGuid()}", Edit("X", "x@test.com"))).AssertStatus(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task AnAdmin_CannotDemoteOrDeactivateThemselves()
        {
            var demote = await AsAdmin.PutJsonAsync($"/admin/users/{WebApiSetup.Admin.Id}", Edit("Test Admin", WebApiSetup.Admin.Email, profile: 0));
            var deactivate = await AsAdmin.PutJsonAsync($"/admin/users/{WebApiSetup.Admin.Id}", Edit("Test Admin", WebApiSetup.Admin.Email, profile: 1, active: false));

            demote.AssertStatus(HttpStatusCode.BadRequest);
            deactivate.AssertStatus(HttpStatusCode.BadRequest);
            Assert.Equal(1, await Setup.WithDbAsync(db => db.Users.Where(u => u.Id == WebApiSetup.Admin.Id).Select(u => u.Profile).SingleAsync()));
        }

        [Fact]
        public async Task AnAdmin_CanEditTheirOwnName()
        {
            (await AsAdmin.PutJsonAsync($"/admin/users/{WebApiSetup.Admin.Id}", Edit("Boss", WebApiSetup.Admin.Email, profile: 1))).AssertStatus(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Deactivating_ALoggedInUser_LocksThemOutOfTheirData()
        {
            (await AsBob.GetAsync("/boards")).AssertStatus(HttpStatusCode.OK);

            await AsAdmin.PutJsonAsync($"/admin/users/{WebApiSetup.Bob.Id}", Edit("Bob", WebApiSetup.Bob.Email, active: false));

            Assert.NotEqual(HttpStatusCode.OK, (await AsBob.GetAsync("/boards")).StatusCode);
        }

        [Fact]
        public async Task Delete_HidesTheUser_AndStopsTheirAccess()
        {
            (await AsAdmin.DeleteAsync($"/admin/users/{WebApiSetup.Bob.Id}")).AssertStatus(HttpStatusCode.OK);

            var names = (await (await AsAdmin.GetAsync("/admin/users")).DataAsync()).GetProperty("items").EnumerateArray().Select(u => u.GetProperty("name").GetString()).ToList();
            Assert.DoesNotContain("Bob", names);
            Assert.NotEqual(HttpStatusCode.OK, (await AsBob.GetAsync("/boards")).StatusCode);
            var row = await Setup.WithDbAsync(db => db.Users.SingleAsync(u => u.Id == WebApiSetup.Bob.Id));
            Assert.True(row.Deleted);
            Assert.False(row.Active);
        }

        [Fact]
        public async Task Delete_AnAdminCannotDeleteThemselves()
        {
            (await AsAdmin.DeleteAsync($"/admin/users/{WebApiSetup.Admin.Id}")).AssertStatus(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Delete_AnUnknownOrAlreadyDeletedUser_Returns404()
        {
            await AsAdmin.DeleteAsync($"/admin/users/{WebApiSetup.Bob.Id}");

            (await AsAdmin.DeleteAsync($"/admin/users/{WebApiSetup.Bob.Id}")).AssertStatus(HttpStatusCode.NotFound);
            (await AsAdmin.DeleteAsync($"/admin/users/{Guid.NewGuid()}")).AssertStatus(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Delete_KeepsTheBoardsTheUserCreated()
        {
            var board = await Arrange.BoardAsync(AsBob);

            await AsAdmin.DeleteAsync($"/admin/users/{WebApiSetup.Bob.Id}");

            (await AsAdmin.GetAsync($"/boards/{board}/tasks")).AssertStatus(HttpStatusCode.OK);
        }
    }
}
