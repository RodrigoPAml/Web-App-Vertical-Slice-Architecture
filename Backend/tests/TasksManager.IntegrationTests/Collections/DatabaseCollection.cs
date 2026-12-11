namespace TasksManager.IntegrationTests.Collections
{
    [CollectionDefinition("Database")]
    public class DatabaseCollection : ICollectionFixture<WebApiSetup>
    {
        public const string Name = "Database";
    }
}
