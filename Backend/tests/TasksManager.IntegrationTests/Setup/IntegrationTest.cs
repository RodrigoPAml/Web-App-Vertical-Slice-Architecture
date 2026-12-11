using TasksManager.IntegrationTests.Collections;

namespace TasksManager.IntegrationTests
{
    /// <summary>Base class: every test starts from an empty schema with the seeded users.</summary>
    [Collection(DatabaseCollection.Name)]
    public abstract class IntegrationTest(WebApiSetup setup) : IAsyncLifetime
    {
        protected WebApiSetup Setup { get; } = setup;

        protected HttpClient Anonymous => Setup.CreateAnonymousClient();
        protected HttpClient AsAdmin => Setup.CreateClientFor(WebApiSetup.Admin);
        protected HttpClient AsAlice => Setup.CreateClientFor(WebApiSetup.Alice);
        protected HttpClient AsBob => Setup.CreateClientFor(WebApiSetup.Bob);

        public Task InitializeAsync() => Setup.ResetAsync();

        public Task DisposeAsync() => Task.CompletedTask;
    }
}
