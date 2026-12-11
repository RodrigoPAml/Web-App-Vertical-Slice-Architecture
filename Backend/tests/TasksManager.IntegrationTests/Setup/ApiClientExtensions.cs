using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace TasksManager.IntegrationTests
{
    /// <summary>The API wraps every answer as { data, message, success, code }: these helpers read it.</summary>
    public static class ApiClientExtensions
    {
        public static async Task<JsonElement> JsonAsync(this HttpResponseMessage response) =>
            await response.Content.ReadFromJsonAsync<JsonElement>();

        /// <summary>The "data" part of the answer.</summary>
        public static async Task<JsonElement> DataAsync(this HttpResponseMessage response) =>
            (await response.JsonAsync()).GetProperty("data");

        public static async Task<string> MessageAsync(this HttpResponseMessage response) =>
            (await response.JsonAsync()).GetProperty("message").GetString();

        public static void AssertStatus(this HttpResponseMessage response, HttpStatusCode expected)
        {
            if (response.StatusCode != expected)
                Assert.Fail($"Expected {(int)expected} {expected} but got {(int)response.StatusCode} {response.StatusCode}: {response.Content.ReadAsStringAsync().Result}");
        }

        public static async Task<HttpResponseMessage> PostJsonAsync(this HttpClient client, string url, object body) =>
            await client.PostAsJsonAsync(url, body);

        public static async Task<HttpResponseMessage> PutJsonAsync(this HttpClient client, string url, object body) =>
            await client.PutAsJsonAsync(url, body);
    }
}
