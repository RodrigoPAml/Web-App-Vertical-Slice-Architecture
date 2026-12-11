using System.Net;

namespace TasksManager.IntegrationTests.Features.Boards
{
    public class BoardAccessTests(WebApiSetup setup) : IntegrationTest(setup)
    {
        private static int? LevelOf(System.Text.Json.JsonElement list, TestUser user)
        {
            var entry = list.EnumerateArray().First(e => e.GetProperty("userId").GetGuid() == user.Id).GetProperty("accessLevel");
            return entry.ValueKind == System.Text.Json.JsonValueKind.Null ? null : entry.GetInt32();
        }

        [Fact]
        public async Task List_ShowsEveryUser_WithTheirLevelOnTheBoard()
        {
            var board = await Arrange.BoardAsync(AsAlice);
            await Arrange.GrantAsync(AsAlice, board, WebApiSetup.Bob, Arrange.Read);

            var response = await AsAlice.GetAsync($"/boards/{board}/access");

            response.AssertStatus(HttpStatusCode.OK);
            var list = await response.DataAsync();
            Assert.Equal(3, list.GetArrayLength());
            Assert.Equal(Arrange.Write, LevelOf(list, WebApiSetup.Alice));
            Assert.Equal(Arrange.Read, LevelOf(list, WebApiSetup.Bob));
            Assert.Null(LevelOf(list, WebApiSetup.Admin));
        }

        [Fact]
        public async Task List_IsForWritersOnly()
        {
            var board = await Arrange.BoardAsync(AsAlice);
            await Arrange.GrantAsync(AsAlice, board, WebApiSetup.Bob, Arrange.Read);

            (await AsBob.GetAsync($"/boards/{board}/access")).AssertStatus(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task List_AnOutsiderIsRefused()
        {
            var board = await Arrange.BoardAsync(AsAlice);

            (await AsBob.GetAsync($"/boards/{board}/access")).AssertStatus(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task Grant_LetsTheUserIntoTheBoard()
        {
            var board = await Arrange.BoardAsync(AsAlice);
            (await AsBob.GetAsync($"/boards/{board}/tasks")).AssertStatus(HttpStatusCode.Forbidden);

            await Arrange.GrantAsync(AsAlice, board, WebApiSetup.Bob, Arrange.Read);

            var response = await AsBob.GetAsync($"/boards/{board}/tasks");
            response.AssertStatus(HttpStatusCode.OK);
            Assert.Equal(Arrange.Read, (await response.DataAsync()).GetProperty("accessLevel").GetInt32());
            Assert.Equal(1, (await (await AsBob.GetAsync("/boards")).DataAsync()).GetArrayLength());
        }

        [Fact]
        public async Task ChangingTheLevel_TakesEffectRightAway()
        {
            var board = await Arrange.BoardAsync(AsAlice);
            await Arrange.GrantAsync(AsAlice, board, WebApiSetup.Bob, Arrange.Read);
            (await AsBob.PutJsonAsync($"/boards/{board}", new { name = "Edited" })).AssertStatus(HttpStatusCode.Forbidden);

            await Arrange.GrantAsync(AsAlice, board, WebApiSetup.Bob, Arrange.Write);

            (await AsBob.PutJsonAsync($"/boards/{board}", new { name = "Edited" })).AssertStatus(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Remove_TakesTheAccessAway()
        {
            var board = await Arrange.BoardAsync(AsAlice);
            await Arrange.GrantAsync(AsAlice, board, WebApiSetup.Bob, Arrange.Write);

            (await AsAlice.PutJsonAsync($"/boards/{board}/access/{WebApiSetup.Bob.Id}", new { accessLevel = (int?)null })).AssertStatus(HttpStatusCode.OK);

            (await AsBob.GetAsync($"/boards/{board}/tasks")).AssertStatus(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task Remove_ForSomeoneWithoutAccess_IsHarmless()
        {
            var board = await Arrange.BoardAsync(AsAlice);

            (await AsAlice.PutJsonAsync($"/boards/{board}/access/{WebApiSetup.Bob.Id}", new { accessLevel = (int?)null })).AssertStatus(HttpStatusCode.OK);
        }

        [Fact]
        public async Task ANormalUser_CannotLowerOrRemoveTheirOwnAccess()
        {
            var board = await Arrange.BoardAsync(AsAlice);

            var lower = await AsAlice.PutJsonAsync($"/boards/{board}/access/{WebApiSetup.Alice.Id}", new { accessLevel = Arrange.Read });
            var remove = await AsAlice.PutJsonAsync($"/boards/{board}/access/{WebApiSetup.Alice.Id}", new { accessLevel = (int?)null });

            lower.AssertStatus(HttpStatusCode.BadRequest);
            remove.AssertStatus(HttpStatusCode.BadRequest);
            (await AsAlice.GetAsync($"/boards/{board}/tasks")).AssertStatus(HttpStatusCode.OK);
        }

        [Fact]
        public async Task AnAdmin_CanChangeAnyoneIncludingThemselves()
        {
            var board = await Arrange.BoardAsync(AsAlice);

            await Arrange.GrantAsync(AsAdmin, board, WebApiSetup.Admin, Arrange.Read);
            await Arrange.GrantAsync(AsAdmin, board, WebApiSetup.Bob, Arrange.Write);

            var list = await (await AsAdmin.GetAsync($"/boards/{board}/access")).DataAsync();
            Assert.Equal(Arrange.Read, LevelOf(list, WebApiSetup.Admin));
            Assert.Equal(Arrange.Write, LevelOf(list, WebApiSetup.Bob));
        }

        [Fact]
        public async Task Grant_ToAnUnknownUser_Returns404()
        {
            var board = await Arrange.BoardAsync(AsAlice);

            var response = await AsAlice.PutJsonAsync($"/boards/{board}/access/{Guid.NewGuid()}", new { accessLevel = Arrange.Read });

            response.AssertStatus(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Grant_ToAnInactiveUser_Returns404()
        {
            var board = await Arrange.BoardAsync(AsAlice);
            await Setup.WithDbAsync(async db =>
            {
                db.Users.Single(u => u.Id == WebApiSetup.Bob.Id).Active = false;
                await db.SaveChangesAsync();
            });

            (await AsAlice.PutJsonAsync($"/boards/{board}/access/{WebApiSetup.Bob.Id}", new { accessLevel = Arrange.Read })).AssertStatus(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Grant_WithAnInvalidLevel_Returns400()
        {
            var board = await Arrange.BoardAsync(AsAlice);

            (await AsAlice.PutJsonAsync($"/boards/{board}/access/{WebApiSetup.Bob.Id}", new { accessLevel = 7 })).AssertStatus(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Grant_ByAReadOnlyUser_Returns403()
        {
            var board = await Arrange.BoardAsync(AsAlice);
            await Arrange.GrantAsync(AsAlice, board, WebApiSetup.Bob, Arrange.Read);

            (await AsBob.PutJsonAsync($"/boards/{board}/access/{WebApiSetup.Bob.Id}", new { accessLevel = Arrange.Write })).AssertStatus(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task Members_ListsOnlyUsersWithAnAccessRow_AndHidesAdminsFromNormalUsers()
        {
            var board = await Arrange.BoardAsync(AsAlice);
            await Arrange.GrantAsync(AsAlice, board, WebApiSetup.Bob, Arrange.Read);
            await Arrange.GrantAsync(AsAdmin, board, WebApiSetup.Admin, Arrange.Write);

            var seenByAlice = await (await AsAlice.GetAsync($"/boards/{board}/members")).DataAsync();
            var seenByAdmin = await (await AsAdmin.GetAsync($"/boards/{board}/members")).DataAsync();

            Assert.Equal(["Alice", "Bob"], seenByAlice.EnumerateArray().Select(m => m.GetProperty("name").GetString()).Order().ToList());
            Assert.Equal(["Alice", "Bob", "Test Admin"], seenByAdmin.EnumerateArray().Select(m => m.GetProperty("name").GetString()).Order().ToList());
        }

        [Fact]
        public async Task Members_AnAdminWithoutAnAccessRow_IsNeverListed()
        {
            var board = await Arrange.BoardAsync(AsAlice);

            var seenByAdmin = await (await AsAdmin.GetAsync($"/boards/{board}/members")).DataAsync();

            Assert.DoesNotContain(seenByAdmin.EnumerateArray(), m => m.GetProperty("id").GetGuid() == WebApiSetup.Admin.Id);
        }

        [Fact]
        public async Task Members_AnOutsiderIsRefused()
        {
            var board = await Arrange.BoardAsync(AsAlice);

            (await AsBob.GetAsync($"/boards/{board}/members")).AssertStatus(HttpStatusCode.Forbidden);
        }
    }
}
