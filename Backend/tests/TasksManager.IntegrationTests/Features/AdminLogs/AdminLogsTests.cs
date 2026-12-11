using System.Net;
using System.Text.Json;
using TasksManager.Database.Enums;

namespace TasksManager.IntegrationTests.Features.AdminLogs
{
    public class AdminLogsTests(WebApiSetup setup) : IntegrationTest(setup)
    {
        private async Task<JsonElement> LogsAsync(string query = "") =>
            await (await AsAdmin.GetAsync($"/admin/logs?{query}")).DataAsync();

        [Fact]
        public async Task EveryEndpoint_IsForAdminsOnly()
        {
            (await AsAlice.GetAsync("/admin/logs")).AssertStatus(HttpStatusCode.Forbidden);
            (await AsAlice.GetAsync("/admin/logs/1")).AssertStatus(HttpStatusCode.Forbidden);
            (await AsAlice.GetAsync("/admin/http-request-logs")).AssertStatus(HttpStatusCode.Forbidden);
            (await Anonymous.GetAsync("/admin/logs")).AssertStatus(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task ChangingData_LeavesAnAuditTrail_WithWhoDidIt()
        {
            var board = await Arrange.BoardAsync(AsAlice, "Audited");

            var items = (await LogsAsync($"affectedBoardId={board}")).GetProperty("items");

            Assert.True(items.GetArrayLength() >= 1);
            var log = items[0];
            Assert.Equal(WebApiSetup.Alice.Id, log.GetProperty("responsibleId").GetGuid());
            Assert.Equal("Audited", log.GetProperty("affectedBoardName").GetString());
        }

        [Fact]
        public async Task EachKindOfChange_IsLogged()
        {
            var client = AsAlice;
            var board = await Arrange.BoardAsync(client);
            var step = await Arrange.StepIdAsync(client, board, "To do");
            var task = await Arrange.TaskAsync(client, board, step);
            await client.PutJsonAsync($"/boards/{board}/tasks/{task}", new { title = "Renamed" });
            await client.PutJsonAsync($"/boards/{board}/tasks/{task}/step", new { stepId = await Arrange.StepIdAsync(client, board, "Done") });
            await Arrange.GrantAsync(client, board, WebApiSetup.Bob, Arrange.Read);
            await client.DeleteAsync($"/boards/{board}/tasks/{task}");

            var messages = (await LogsAsync($"affectedBoardId={board}&pageSize=100")).GetProperty("items").EnumerateArray()
                .Select(l => l.GetProperty("message").GetString()).ToList();

            Assert.True(messages.Count >= 5, string.Join(" | ", messages));
            Assert.Contains(messages, m => m.Contains("moved", StringComparison.OrdinalIgnoreCase));
        }

        [Fact]
        public async Task Filters_NarrowTheList()
        {
            var board = await Arrange.BoardAsync(AsAlice);
            await AsAdmin.PostJsonAsync("/admin/users", new { name = "N", email = "n@test.com", password = "a-long-password", profile = 0, active = true });

            var usersType = (int)LogTypeEnum.Users;
            var boardsType = (int)LogTypeEnum.Boards;

            Assert.All((await LogsAsync($"type={usersType}")).GetProperty("items").EnumerateArray(), l => Assert.Equal(usersType, l.GetProperty("type").GetInt32()));
            Assert.All((await LogsAsync($"type={boardsType}")).GetProperty("items").EnumerateArray(), l => Assert.Equal(boardsType, l.GetProperty("type").GetInt32()));
            Assert.Equal(0, (await LogsAsync($"affectedBoardId={board + 1000}")).GetProperty("total").GetInt32());
            Assert.True((await LogsAsync($"responsibleId={WebApiSetup.Alice.Id}")).GetProperty("total").GetInt32() >= 1);
        }

        [Fact]
        public async Task Details_ShowTheFieldChanges_AndNeverAPassword()
        {
            await AsAdmin.PostJsonAsync("/admin/users", new { name = "N", email = "n@test.com", password = "super-secret-pass", profile = 0, active = true });
            var usersType = (int)LogTypeEnum.Users;
            var logId = (await LogsAsync($"type={usersType}")).GetProperty("items")[0].GetProperty("id").GetInt64();

            var response = await AsAdmin.GetAsync($"/admin/logs/{logId}");

            response.AssertStatus(HttpStatusCode.OK);
            var text = await response.Content.ReadAsStringAsync();
            Assert.Contains("n@test.com", text);
            Assert.DoesNotContain("super-secret-pass", text);
        }

        [Fact]
        public async Task Details_OfAnUnknownLog_Returns404()
        {
            (await AsAdmin.GetAsync("/admin/logs/999999")).AssertStatus(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Logs_WithABadFilter_Return400()
        {
            (await AsAdmin.GetAsync("/admin/logs?type=99")).AssertStatus(HttpStatusCode.BadRequest);
            (await AsAdmin.GetAsync("/admin/logs?createdFrom=2030-02-01&createdTo=2030-01-01")).AssertStatus(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task HttpRequests_AreRecorded_WithMethodPathAndStatus()
        {
            await AsAlice.GetAsync("/boards");
            await Anonymous.GetAsync("/auth/me");

            var items = (await (await AsAdmin.GetAsync("/admin/http-request-logs?pageSize=100")).DataAsync()).GetProperty("items").EnumerateArray().ToList();

            Assert.Contains(items, i => i.GetProperty("path").GetString() == "/boards" && i.GetProperty("method").GetString() == "GET" && i.GetProperty("statusCode").GetInt32() == 200);
            Assert.Contains(items, i => i.GetProperty("path").GetString() == "/auth/me" && i.GetProperty("statusCode").GetInt32() == 401);
        }

        [Fact]
        public async Task HttpRequests_FilterByMethodAndStatus()
        {
            await AsAlice.GetAsync("/boards");
            await AsAlice.PostJsonAsync("/boards", new { name = "X" });
            await Anonymous.GetAsync("/auth/me");

            var posts = (await (await AsAdmin.GetAsync("/admin/http-request-logs?method=POST")).DataAsync()).GetProperty("items").EnumerateArray().ToList();
            var denied = (await (await AsAdmin.GetAsync("/admin/http-request-logs?statusCode=401")).DataAsync()).GetProperty("items").EnumerateArray().ToList();

            Assert.NotEmpty(posts);
            Assert.All(posts, i => Assert.Equal("POST", i.GetProperty("method").GetString()));
            Assert.NotEmpty(denied);
            Assert.All(denied, i => Assert.Equal(401, i.GetProperty("statusCode").GetInt32()));
        }
    }
}
