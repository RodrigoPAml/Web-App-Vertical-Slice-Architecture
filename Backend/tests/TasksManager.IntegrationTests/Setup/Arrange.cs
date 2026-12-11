using System.Net;
using System.Text.Json;

namespace TasksManager.IntegrationTests
{
    /// <summary>Builds the boards, steps and tasks the tests need, through the real API.</summary>
    public static class Arrange
    {
        public static async Task<long> BoardAsync(HttpClient client, string name = "Board")
        {
            var response = await client.PostJsonAsync("/boards", new { name });
            response.AssertStatus(HttpStatusCode.Created);
            return (await response.DataAsync()).GetProperty("id").GetInt64();
        }

        /// <summary>The board as the API returns it (steps with their tasks).</summary>
        public static async Task<JsonElement> BoardTasksAsync(HttpClient client, long boardId)
        {
            var response = await client.GetAsync($"/boards/{boardId}/tasks");
            response.AssertStatus(HttpStatusCode.OK);
            return await response.DataAsync();
        }

        public static async Task<long> StepIdAsync(HttpClient client, long boardId, string name)
        {
            var board = await BoardTasksAsync(client, boardId);
            return board.GetProperty("steps").EnumerateArray()
                .First(s => s.GetProperty("name").GetString() == name)
                .GetProperty("id").GetInt64();
        }

        public static async Task<long> TaskAsync(HttpClient client, long boardId, long stepId, string title = "Task", Guid? assigneeId = null)
        {
            var response = await client.PostJsonAsync($"/boards/{boardId}/tasks", new { stepId, title, assigneeId });
            response.AssertStatus(HttpStatusCode.Created);
            return (await response.DataAsync()).GetProperty("id").GetInt64();
        }

        public static async Task GrantAsync(HttpClient client, long boardId, TestUser user, int level)
        {
            var response = await client.PutJsonAsync($"/boards/{boardId}/access/{user.Id}", new { accessLevel = level });
            response.AssertStatus(HttpStatusCode.OK);
        }

        public const int Read = 0;
        public const int Write = 1;
    }
}
