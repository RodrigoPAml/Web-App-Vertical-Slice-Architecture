using System.Net;
using System.Text.Json;

namespace TasksManager.IntegrationTests.Features.Tasks
{
    public class TasksTests(WebApiSetup setup) : IntegrationTest(setup)
    {
        private static IEnumerable<JsonElement> Steps(JsonElement board) => board.GetProperty("steps").EnumerateArray();

        private static List<string> TitlesIn(JsonElement board, string step) =>
            Steps(board).First(s => s.GetProperty("name").GetString() == step)
                .GetProperty("tasks").EnumerateArray().Select(t => t.GetProperty("title").GetString()).ToList();

        private static JsonElement OnlyTask(JsonElement board) =>
            Steps(board).SelectMany(s => s.GetProperty("tasks").EnumerateArray()).Single();

        [Fact]
        public async Task Create_NeedsAStepAndATitle_AndLandsAtTheEndOfTheStep()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client);
            var step = await Arrange.StepIdAsync(client, board, "To do");
            await Arrange.TaskAsync(client, board, step, "First");

            var response = await client.PostJsonAsync($"/boards/{board}/tasks", new { stepId = step, title = "Second", description = "Details", dueDate = "2030-01-31" });

            response.AssertStatus(HttpStatusCode.Created);
            var created = await response.DataAsync();
            Assert.Equal("2030-01-31", created.GetProperty("dueDate").GetString());
            Assert.Equal(["First", "Second"], TitlesIn(await Arrange.BoardTasksAsync(client, board), "To do"));
        }

        [Fact]
        public async Task Create_WithoutATitle_Returns400()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client);
            var step = await Arrange.StepIdAsync(client, board, "To do");

            var response = await client.PostJsonAsync($"/boards/{board}/tasks", new { stepId = step, title = "" });

            response.AssertStatus(HttpStatusCode.BadRequest);
            Assert.Equal("Title is required.", await response.MessageAsync());
        }

        [Fact]
        public async Task Create_InAStepOfAnotherBoard_Returns404()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client, "A");
            var other = await Arrange.BoardAsync(client, "B");
            var stepOfOther = await Arrange.StepIdAsync(client, other, "To do");

            (await client.PostJsonAsync($"/boards/{board}/tasks", new { stepId = stepOfOther, title = "Sneaky" })).AssertStatus(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Create_WithReadOnlyAccess_Returns403()
        {
            var board = await Arrange.BoardAsync(AsAlice);
            var step = await Arrange.StepIdAsync(AsAlice, board, "To do");
            await Arrange.GrantAsync(AsAlice, board, WebApiSetup.Bob, Arrange.Read);

            (await AsBob.PostJsonAsync($"/boards/{board}/tasks", new { stepId = step, title = "Nope" })).AssertStatus(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task Create_OnABoardOfSomeoneElse_Returns403()
        {
            var board = await Arrange.BoardAsync(AsAlice);
            var step = await Arrange.StepIdAsync(AsAlice, board, "To do");

            (await AsBob.PostJsonAsync($"/boards/{board}/tasks", new { stepId = step, title = "Nope" })).AssertStatus(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task Assignee_MustHaveAccessToTheBoard()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client);
            var step = await Arrange.StepIdAsync(client, board, "To do");

            var outsider = await client.PostJsonAsync($"/boards/{board}/tasks", new { stepId = step, title = "T", assigneeId = WebApiSetup.Bob.Id });
            await Arrange.GrantAsync(client, board, WebApiSetup.Bob, Arrange.Read);
            var member = await client.PostJsonAsync($"/boards/{board}/tasks", new { stepId = step, title = "T", assigneeId = WebApiSetup.Bob.Id });

            outsider.AssertStatus(HttpStatusCode.BadRequest);
            member.AssertStatus(HttpStatusCode.Created);
            Assert.Equal("Bob", (await member.DataAsync()).GetProperty("assigneeName").GetString());
        }

        [Fact]
        public async Task Assignee_AnAdminWithoutAnAccessRow_IsRefused()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client);
            var step = await Arrange.StepIdAsync(client, board, "To do");

            var response = await client.PostJsonAsync($"/boards/{board}/tasks", new { stepId = step, title = "T", assigneeId = WebApiSetup.Admin.Id });

            response.AssertStatus(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Assignee_AnAdminWithAnAccessRow_CanBeChosenByAnAdmin_ButNotByANormalUser()
        {
            var board = await Arrange.BoardAsync(AsAlice);
            var step = await Arrange.StepIdAsync(AsAlice, board, "To do");
            await Arrange.GrantAsync(AsAdmin, board, WebApiSetup.Admin, Arrange.Write);

            var byNormal = await AsAlice.PostJsonAsync($"/boards/{board}/tasks", new { stepId = step, title = "T", assigneeId = WebApiSetup.Admin.Id });
            var byAdmin = await AsAdmin.PostJsonAsync($"/boards/{board}/tasks", new { stepId = step, title = "T", assigneeId = WebApiSetup.Admin.Id });

            byNormal.AssertStatus(HttpStatusCode.BadRequest);
            byAdmin.AssertStatus(HttpStatusCode.Created);
        }

        [Fact]
        public async Task Update_ChangesTheFields_AndCanClearTheOptionalOnes()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client);
            var step = await Arrange.StepIdAsync(client, board, "To do");
            await Arrange.GrantAsync(client, board, WebApiSetup.Bob, Arrange.Read);
            var task = await Arrange.TaskAsync(client, board, step, "Old", WebApiSetup.Bob.Id);

            (await client.PutJsonAsync($"/boards/{board}/tasks/{task}", new { title = "New", description = "Why", dueDate = "2031-02-03", assigneeId = WebApiSetup.Alice.Id }))
                .AssertStatus(HttpStatusCode.OK);
            var updated = OnlyTask(await Arrange.BoardTasksAsync(client, board));
            Assert.Equal("New", updated.GetProperty("title").GetString());
            Assert.Equal("Why", updated.GetProperty("description").GetString());
            Assert.Equal("2031-02-03", updated.GetProperty("dueDate").GetString());
            Assert.Equal(WebApiSetup.Alice.Id, updated.GetProperty("assigneeId").GetGuid());

            (await client.PutJsonAsync($"/boards/{board}/tasks/{task}", new { title = "New" })).AssertStatus(HttpStatusCode.OK);
            var cleared = OnlyTask(await Arrange.BoardTasksAsync(client, board));
            Assert.Equal(JsonValueKind.Null, cleared.GetProperty("assigneeId").ValueKind);
            Assert.Equal(JsonValueKind.Null, cleared.GetProperty("dueDate").ValueKind);
        }

        [Fact]
        public async Task Update_WithReadOnlyAccess_Returns403()
        {
            var board = await Arrange.BoardAsync(AsAlice);
            var step = await Arrange.StepIdAsync(AsAlice, board, "To do");
            var task = await Arrange.TaskAsync(AsAlice, board, step);
            await Arrange.GrantAsync(AsAlice, board, WebApiSetup.Bob, Arrange.Read);

            (await AsBob.PutJsonAsync($"/boards/{board}/tasks/{task}", new { title = "Edited" })).AssertStatus(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task Update_ATaskThroughAnotherBoardsUrl_Returns404()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client, "A");
            var other = await Arrange.BoardAsync(client, "B");
            var step = await Arrange.StepIdAsync(client, board, "To do");
            var task = await Arrange.TaskAsync(client, board, step);

            (await client.PutJsonAsync($"/boards/{other}/tasks/{task}", new { title = "Edited" })).AssertStatus(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Delete_RemovesTheTaskFromTheBoard_ButKeepsTheRow()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client);
            var step = await Arrange.StepIdAsync(client, board, "To do");
            var task = await Arrange.TaskAsync(client, board, step);

            (await client.DeleteAsync($"/boards/{board}/tasks/{task}")).AssertStatus(HttpStatusCode.OK);

            Assert.Empty(TitlesIn(await Arrange.BoardTasksAsync(client, board), "To do"));
            Assert.True(await Setup.WithDbAsync(db => Task.FromResult(db.Tasks.Single(t => t.Id == task).Deleted)));
        }

        [Fact]
        public async Task Delete_WithReadOnlyAccess_Returns403()
        {
            var board = await Arrange.BoardAsync(AsAlice);
            var step = await Arrange.StepIdAsync(AsAlice, board, "To do");
            var task = await Arrange.TaskAsync(AsAlice, board, step);
            await Arrange.GrantAsync(AsAlice, board, WebApiSetup.Bob, Arrange.Read);

            (await AsBob.DeleteAsync($"/boards/{board}/tasks/{task}")).AssertStatus(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task Move_ToAnotherStep_PutsTheTaskAtTheEnd()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client);
            var todo = await Arrange.StepIdAsync(client, board, "To do");
            var doing = await Arrange.StepIdAsync(client, board, "In progress");
            await Arrange.TaskAsync(client, board, doing, "Already there");
            var task = await Arrange.TaskAsync(client, board, todo, "Moving");

            (await client.PutJsonAsync($"/boards/{board}/tasks/{task}/step", new { stepId = doing })).AssertStatus(HttpStatusCode.OK);

            var data = await Arrange.BoardTasksAsync(client, board);
            Assert.Empty(TitlesIn(data, "To do"));
            Assert.Equal(["Already there", "Moving"], TitlesIn(data, "In progress"));
        }

        [Fact]
        public async Task Move_WithAnIndex_InsertsAtThatPosition()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client);
            var todo = await Arrange.StepIdAsync(client, board, "To do");
            var doing = await Arrange.StepIdAsync(client, board, "In progress");
            await Arrange.TaskAsync(client, board, doing, "A");
            await Arrange.TaskAsync(client, board, doing, "B");
            var task = await Arrange.TaskAsync(client, board, todo, "Moving");

            (await client.PutJsonAsync($"/boards/{board}/tasks/{task}/step", new { stepId = doing, index = 1 })).AssertStatus(HttpStatusCode.OK);

            Assert.Equal(["A", "Moving", "B"], TitlesIn(await Arrange.BoardTasksAsync(client, board), "In progress"));
        }

        [Fact]
        public async Task Move_WithinTheSameStep_Reorders()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client);
            var todo = await Arrange.StepIdAsync(client, board, "To do");
            await Arrange.TaskAsync(client, board, todo, "A");
            await Arrange.TaskAsync(client, board, todo, "B");
            var last = await Arrange.TaskAsync(client, board, todo, "C");

            (await client.PutJsonAsync($"/boards/{board}/tasks/{last}/step", new { stepId = todo, index = 0 })).AssertStatus(HttpStatusCode.OK);

            Assert.Equal(["C", "A", "B"], TitlesIn(await Arrange.BoardTasksAsync(client, board), "To do"));
        }

        [Fact]
        public async Task Move_ToAStepOfAnotherBoard_Returns404_AndKeepsTheTask()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client, "A");
            var other = await Arrange.BoardAsync(client, "B");
            var todo = await Arrange.StepIdAsync(client, board, "To do");
            var foreign = await Arrange.StepIdAsync(client, other, "To do");
            var task = await Arrange.TaskAsync(client, board, todo, "Stays");

            (await client.PutJsonAsync($"/boards/{board}/tasks/{task}/step", new { stepId = foreign })).AssertStatus(HttpStatusCode.NotFound);

            Assert.Equal(["Stays"], TitlesIn(await Arrange.BoardTasksAsync(client, board), "To do"));
        }

        [Fact]
        public async Task Move_WithANegativeIndex_Returns400()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client);
            var todo = await Arrange.StepIdAsync(client, board, "To do");
            var task = await Arrange.TaskAsync(client, board, todo);

            (await client.PutJsonAsync($"/boards/{board}/tasks/{task}/step", new { stepId = todo, index = -1 })).AssertStatus(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Move_WithReadOnlyAccess_Returns403()
        {
            var board = await Arrange.BoardAsync(AsAlice);
            var todo = await Arrange.StepIdAsync(AsAlice, board, "To do");
            var doing = await Arrange.StepIdAsync(AsAlice, board, "In progress");
            var task = await Arrange.TaskAsync(AsAlice, board, todo);
            await Arrange.GrantAsync(AsAlice, board, WebApiSetup.Bob, Arrange.Read);

            (await AsBob.PutJsonAsync($"/boards/{board}/tasks/{task}/step", new { stepId = doing })).AssertStatus(HttpStatusCode.Forbidden);
        }
    }
}
