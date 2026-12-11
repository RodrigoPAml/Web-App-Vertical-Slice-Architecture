using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;

namespace TasksManager.UnitTests
{
    /// <summary>A fresh in-memory database per test, so tests never see each other's data.</summary>
    internal static class TestDb
    {
        public static TasksManagerDbContext Create() =>
            new(new DbContextOptionsBuilder<TasksManagerDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options);
    }
}
