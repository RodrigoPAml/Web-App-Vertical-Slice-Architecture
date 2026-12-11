using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace TasksManager.IntegrationTests
{
    public sealed class WebApplicationFactory : Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            // Program.cs reads some settings (the JWT key, for one) while it registers services, which happens
            // before ConfigureAppConfiguration is applied. UseSetting is applied early enough, so the test
            // settings are pushed that way and the host never sees the placeholders from appsettings.json.
            var testSettings = new ConfigurationBuilder()
                .AddJsonFile(Path.Combine(AppContext.BaseDirectory, "appsettings.Testing.json"), optional: false)
                .Build();

            foreach (var (key, value) in testSettings.AsEnumerable().Where(kv => kv.Value is not null))
                builder.UseSetting(key, value);
        }
    }
}
