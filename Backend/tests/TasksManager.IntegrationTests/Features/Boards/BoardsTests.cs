using System.Net;
using Microsoft.EntityFrameworkCore;

namespace TasksManager.IntegrationTests.Features.Boards
{
    public class BoardsTests(WebApiSetup setup) : IntegrationTest(setup)
    {
        [Fact]
        public async Task Create_NeedsOnlyAName_AndStartsWithTheThreeDefaultSteps()
        {
            var client = AsAlice;

            var response = await client.PostJsonAsync("/boards", new { name = "Roadmap" });

            response.AssertStatus(HttpStatusCode.Created);
            var created = await response.DataAsync();
            Assert.Equal("Roadmap", created.GetProperty("name").GetString());
            Assert.Equal(Arrange.Write, created.GetProperty("accessLevel").GetInt32());

            var board = await Arrange.BoardTasksAsync(client, created.GetProperty("id").GetInt64());
            var steps = board.GetProperty("steps").EnumerateArray().Select(s => s.GetProperty("name").GetString()).ToList();
            Assert.Equal(["To do", "In progress", "Done"], steps);
        }

        [Fact]
        public async Task Create_GivesTheCreatorWriteAccess()
        {
            var id = await Arrange.BoardAsync(AsAlice);

            var access = await Setup.WithDbAsync(db => db.UserBoards.SingleAsync(ub => ub.BoardId == id));
            Assert.Equal(WebApiSetup.Alice.Id, access.UserId);
            Assert.Equal(Arrange.Write, access.AccessLevel);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public async Task Create_WithoutAName_Returns400(string name)
        {
            var response = await AsAlice.PostJsonAsync("/boards", new { name });

            response.AssertStatus(HttpStatusCode.BadRequest);
            Assert.Equal("Name is required.", await response.MessageAsync());
        }

        [Fact]
        public async Task Create_WithoutLoggingIn_Returns401()
        {
            var response = await Anonymous.PostJsonAsync("/boards", new { name = "Roadmap" });

            response.AssertStatus(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task Mine_ListsOnlyTheBoardsTheUserCanAccess()
        {
            var aliceBoard = await Arrange.BoardAsync(AsAlice, "Alice board");
            await Arrange.BoardAsync(AsBob, "Bob board");

            var data = await (await AsAlice.GetAsync("/boards")).DataAsync();

            var names = data.EnumerateArray().Select(b => b.GetProperty("name").GetString()).ToList();
            Assert.Equal(["Alice board"], names);
            Assert.Equal(aliceBoard, data[0].GetProperty("id").GetInt64());
        }

        [Fact]
        public async Task Mine_ForAnAdmin_ListsEveryBoard()
        {
            await Arrange.BoardAsync(AsAlice, "Alice board");
            await Arrange.BoardAsync(AsBob, "Bob board");

            var data = await (await AsAdmin.GetAsync("/boards")).DataAsync();

            Assert.Equal(2, data.GetArrayLength());
            Assert.All(data.EnumerateArray(), b => Assert.Equal(Arrange.Write, b.GetProperty("accessLevel").GetInt32()));
        }

        [Fact]
        public async Task Mine_CountsTheTasksOfEachBoard()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client);
            var todo = await Arrange.StepIdAsync(client, board, "To do");
            await Arrange.TaskAsync(client, board, todo, "One");
            await Arrange.TaskAsync(client, board, todo, "Two");

            var data = await (await client.GetAsync("/boards")).DataAsync();

            Assert.Equal(2, data[0].GetProperty("taskCount").GetInt32());
        }

        [Fact]
        public async Task GetBoard_OfSomeoneElse_Returns403()
        {
            var board = await Arrange.BoardAsync(AsAlice);

            var response = await AsBob.GetAsync($"/boards/{board}/tasks");

            response.AssertStatus(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task GetBoard_ForAnAdmin_WorksWithoutAnAccessRow()
        {
            var board = await Arrange.BoardAsync(AsAlice);

            var response = await AsAdmin.GetAsync($"/boards/{board}/tasks");

            response.AssertStatus(HttpStatusCode.OK);
            Assert.Equal(Arrange.Write, (await response.DataAsync()).GetProperty("accessLevel").GetInt32());
        }

        [Fact]
        public async Task Update_ChangesTheNameAndDescription()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client, "Old");

            (await client.PutJsonAsync($"/boards/{board}", new { name = "New", description = "About it" })).AssertStatus(HttpStatusCode.OK);

            var data = await Arrange.BoardTasksAsync(client, board);
            Assert.Equal("New", data.GetProperty("name").GetString());
            Assert.Equal("About it", data.GetProperty("description").GetString());
        }

        [Fact]
        public async Task Update_WithReadOnlyAccess_Returns403()
        {
            var board = await Arrange.BoardAsync(AsAlice);
            await Arrange.GrantAsync(AsAlice, board, WebApiSetup.Bob, Arrange.Read);

            var response = await AsBob.PutJsonAsync($"/boards/{board}", new { name = "Hijacked" });

            response.AssertStatus(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task Update_WithoutAName_Returns400()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client);

            var response = await client.PutJsonAsync($"/boards/{board}", new { name = "" });

            response.AssertStatus(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Delete_HidesTheBoard_ButKeepsTheRow()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client);

            (await client.DeleteAsync($"/boards/{board}")).AssertStatus(HttpStatusCode.OK);

            Assert.Equal(0, (await (await client.GetAsync("/boards")).DataAsync()).GetArrayLength());
            (await client.GetAsync($"/boards/{board}/tasks")).AssertStatus(HttpStatusCode.Forbidden);
            Assert.True(await Setup.WithDbAsync(db => db.Boards.Where(b => b.Id == board).Select(b => b.Deleted).SingleAsync()));
        }

        [Fact]
        public async Task Delete_WithReadOnlyAccess_Returns403_AndKeepsTheBoard()
        {
            var board = await Arrange.BoardAsync(AsAlice);
            await Arrange.GrantAsync(AsAlice, board, WebApiSetup.Bob, Arrange.Read);

            (await AsBob.DeleteAsync($"/boards/{board}")).AssertStatus(HttpStatusCode.Forbidden);

            (await AsAlice.GetAsync($"/boards/{board}/tasks")).AssertStatus(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Delete_ForAnAdmin_WorksOnSomeoneElsesBoard()
        {
            var board = await Arrange.BoardAsync(AsAlice);

            (await AsAdmin.DeleteAsync($"/boards/{board}")).AssertStatus(HttpStatusCode.OK);
        }
    }
}
