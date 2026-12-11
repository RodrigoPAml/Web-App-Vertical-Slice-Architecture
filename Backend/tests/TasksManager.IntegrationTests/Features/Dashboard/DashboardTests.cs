using System.Net;

namespace TasksManager.IntegrationTests.Features.Dashboard
{
    public class DashboardTests(WebApiSetup setup) : IntegrationTest(setup)
    {
        [Fact]
        public async Task WithoutLoggingIn_Returns401()
        {
            (await Anonymous.GetAsync("/dashboard")).AssertStatus(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task ANewUser_SeesEverythingAtZero()
        {
            var data = await (await AsAlice.GetAsync("/dashboard")).DataAsync();

            var totals = data.GetProperty("totals");
            Assert.Equal(0, totals.GetProperty("total").GetInt32());
            Assert.Equal(0, totals.GetProperty("boards").GetInt32());
            Assert.Equal(0, data.GetProperty("recent").GetArrayLength());
            Assert.Equal(7, data.GetProperty("completedPerDay").GetArrayLength());
        }

        [Fact]
        public async Task TheTotals_ClassifyTasksByTheUsualStepNames()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client);
            var todo = await Arrange.StepIdAsync(client, board, "To do");
            var doing = await Arrange.StepIdAsync(client, board, "In progress");
            var done = await Arrange.StepIdAsync(client, board, "Done");
            await Arrange.TaskAsync(client, board, todo);
            await Arrange.TaskAsync(client, board, doing);
            await Arrange.TaskAsync(client, board, doing);
            await Arrange.TaskAsync(client, board, done);

            var data = await (await client.GetAsync("/dashboard")).DataAsync();

            var totals = data.GetProperty("totals");
            Assert.Equal(4, totals.GetProperty("total").GetInt32());
            Assert.Equal(2, totals.GetProperty("inProgress").GetInt32());
            Assert.Equal(1, totals.GetProperty("done").GetInt32());
            Assert.Equal(1, totals.GetProperty("boards").GetInt32());

            var byStep = data.GetProperty("byStep").EnumerateArray().ToDictionary(s => s.GetProperty("label").GetString(), s => s.GetProperty("value").GetInt32());
            Assert.Equal(1, byStep["To do"]);
            Assert.Equal(2, byStep["In progress"]);
            Assert.Equal(1, byStep["Done"]);
        }

        [Fact]
        public async Task OpenTasksByBoard_LeavesOutTheDoneOnes()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client, "Roadmap");
            var todo = await Arrange.StepIdAsync(client, board, "To do");
            var done = await Arrange.StepIdAsync(client, board, "Done");
            await Arrange.TaskAsync(client, board, todo);
            await Arrange.TaskAsync(client, board, done);

            var data = await (await client.GetAsync("/dashboard")).DataAsync();

            var entry = Assert.Single(data.GetProperty("byBoard").EnumerateArray());
            Assert.Equal("Roadmap", entry.GetProperty("label").GetString());
            Assert.Equal(1, entry.GetProperty("value").GetInt32());
        }

        [Fact]
        public async Task ANormalUser_DoesNotSeeTheTasksOfBoardsTheyCannotAccess()
        {
            var board = await Arrange.BoardAsync(AsBob);
            var todo = await Arrange.StepIdAsync(AsBob, board, "To do");
            await Arrange.TaskAsync(AsBob, board, todo);

            var data = await (await AsAlice.GetAsync("/dashboard")).DataAsync();

            Assert.Equal(0, data.GetProperty("totals").GetProperty("total").GetInt32());
        }

        [Fact]
        public async Task SharingABoard_BringsItsTasksIntoTheDashboard()
        {
            var board = await Arrange.BoardAsync(AsBob);
            var todo = await Arrange.StepIdAsync(AsBob, board, "To do");
            await Arrange.TaskAsync(AsBob, board, todo);

            await Arrange.GrantAsync(AsBob, board, WebApiSetup.Alice, Arrange.Read);

            var data = await (await AsAlice.GetAsync("/dashboard")).DataAsync();
            Assert.Equal(1, data.GetProperty("totals").GetProperty("total").GetInt32());
        }

        [Fact]
        public async Task AnAdmin_SeesTheTasksOfEveryBoard()
        {
            foreach (var client in new[] { AsAlice, AsBob })
            {
                var board = await Arrange.BoardAsync(client);
                await Arrange.TaskAsync(client, board, await Arrange.StepIdAsync(client, board, "To do"));
            }

            var totals = (await (await AsAdmin.GetAsync("/dashboard")).DataAsync()).GetProperty("totals");

            Assert.Equal(2, totals.GetProperty("total").GetInt32());
            Assert.Equal(2, totals.GetProperty("boards").GetInt32());
        }

        [Fact]
        public async Task DeletedBoards_AndTasks_DoNotCount()
        {
            var client = AsAlice;
            var kept = await Arrange.BoardAsync(client, "Kept");
            var gone = await Arrange.BoardAsync(client, "Gone");
            var keptStep = await Arrange.StepIdAsync(client, kept, "To do");
            var goneStep = await Arrange.StepIdAsync(client, gone, "To do");
            await Arrange.TaskAsync(client, kept, keptStep);
            var deletedTask = await Arrange.TaskAsync(client, kept, keptStep);
            await Arrange.TaskAsync(client, gone, goneStep);
            await client.DeleteAsync($"/boards/{kept}/tasks/{deletedTask}");
            await client.DeleteAsync($"/boards/{gone}");

            var totals = (await (await client.GetAsync("/dashboard")).DataAsync()).GetProperty("totals");

            Assert.Equal(1, totals.GetProperty("total").GetInt32());
            Assert.Equal(1, totals.GetProperty("boards").GetInt32());
        }
    }
}
