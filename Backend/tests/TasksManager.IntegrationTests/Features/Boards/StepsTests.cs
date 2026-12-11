using System.Net;

namespace TasksManager.IntegrationTests.Features.Boards
{
    public class StepsTests(WebApiSetup setup) : IntegrationTest(setup)
    {
        private static async Task<List<string>> StepNamesAsync(HttpClient client, long board) =>
            (await Arrange.BoardTasksAsync(client, board)).GetProperty("steps").EnumerateArray()
                .Select(s => s.GetProperty("name").GetString()).ToList();

        [Fact]
        public async Task Create_AddsTheStepAtTheEnd()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client);

            var response = await client.PostJsonAsync($"/boards/{board}/steps", new { name = "Review" });

            response.AssertStatus(HttpStatusCode.Created);
            Assert.Equal(["To do", "In progress", "Done", "Review"], await StepNamesAsync(client, board));
            Assert.Equal(4, (await response.DataAsync()).GetProperty("order").GetInt32());
        }

        [Fact]
        public async Task Create_WithReadOnlyAccess_Returns403()
        {
            var board = await Arrange.BoardAsync(AsAlice);
            await Arrange.GrantAsync(AsAlice, board, WebApiSetup.Bob, Arrange.Read);

            (await AsBob.PostJsonAsync($"/boards/{board}/steps", new { name = "Review" })).AssertStatus(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task Create_WithoutAName_Returns400()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client);

            (await client.PostJsonAsync($"/boards/{board}/steps", new { name = "" })).AssertStatus(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Rename_ChangesTheName()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client);
            var step = await Arrange.StepIdAsync(client, board, "To do");

            (await client.PutJsonAsync($"/boards/{board}/steps/{step}", new { name = "Backlog" })).AssertStatus(HttpStatusCode.OK);

            Assert.Equal(["Backlog", "In progress", "Done"], await StepNamesAsync(client, board));
        }

        [Fact]
        public async Task Rename_AStepOfAnotherBoard_Returns404()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client, "A");
            var other = await Arrange.BoardAsync(client, "B");
            var stepOfOther = await Arrange.StepIdAsync(client, other, "To do");

            (await client.PutJsonAsync($"/boards/{board}/steps/{stepOfOther}", new { name = "Hijack" })).AssertStatus(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Delete_RemovesAnEmptyStep()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client);
            var step = await Arrange.StepIdAsync(client, board, "In progress");

            (await client.DeleteAsync($"/boards/{board}/steps/{step}")).AssertStatus(HttpStatusCode.OK);

            Assert.Equal(["To do", "Done"], await StepNamesAsync(client, board));
        }

        [Fact]
        public async Task Delete_AStepThatStillHasTasks_Returns400()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client);
            var step = await Arrange.StepIdAsync(client, board, "To do");
            await Arrange.TaskAsync(client, board, step);

            var response = await client.DeleteAsync($"/boards/{board}/steps/{step}");

            response.AssertStatus(HttpStatusCode.BadRequest);
            Assert.Equal("This step still has tasks. Move or delete them first.", await response.MessageAsync());
            Assert.Contains("To do", await StepNamesAsync(client, board));
        }

        [Fact]
        public async Task Reorder_AppliesTheNewOrder()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client);
            var todo = await Arrange.StepIdAsync(client, board, "To do");
            var doing = await Arrange.StepIdAsync(client, board, "In progress");
            var done = await Arrange.StepIdAsync(client, board, "Done");

            (await client.PutJsonAsync($"/boards/{board}/steps/order", new { stepIds = new[] { done, todo, doing } })).AssertStatus(HttpStatusCode.OK);

            Assert.Equal(["Done", "To do", "In progress"], await StepNamesAsync(client, board));
        }

        [Fact]
        public async Task Reorder_WithAnIncompleteList_Returns400_AndChangesNothing()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client);
            var todo = await Arrange.StepIdAsync(client, board, "To do");
            var done = await Arrange.StepIdAsync(client, board, "Done");

            var response = await client.PutJsonAsync($"/boards/{board}/steps/order", new { stepIds = new[] { done, todo } });

            response.AssertStatus(HttpStatusCode.BadRequest);
            Assert.Equal(["To do", "In progress", "Done"], await StepNamesAsync(client, board));
        }

        [Fact]
        public async Task Reorder_WithDuplicatedIds_Returns400()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client);
            var todo = await Arrange.StepIdAsync(client, board, "To do");

            (await client.PutJsonAsync($"/boards/{board}/steps/order", new { stepIds = new[] { todo, todo, todo } })).AssertStatus(HttpStatusCode.BadRequest);
        }
    }
}
