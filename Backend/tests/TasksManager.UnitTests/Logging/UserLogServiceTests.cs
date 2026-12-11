using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Enums;
using TasksManager.Shared.Services.Logging;
using TasksManager.Shared.Services.Logging.EntityLogs;

namespace TasksManager.UnitTests.Logging
{
    public class UserLogServiceTests
    {
        private static (UserLogService Service, TasksManagerDbContext Db) Create()
        {
            var db = TestDb.Create();
            var logService = new LogService(db, Substitute.For<IHttpContextAccessor>());
            return (new UserLogService(new FieldChangeLogService(logService), logService), db);
        }

        [Fact]
        public async Task Created_RecordsTheUser_ButNotThePassword()
        {
            var (service, db) = Create();
            var userId = Guid.NewGuid();

            await service.LogCreatedAsync(Guid.NewGuid(), userId, "Jane", "jane@example.com", UserProfileEnum.Admin);

            var log = await db.Logs.Include(l => l.LogDetails).SingleAsync();
            Assert.Equal(userId, log.AffectedUserId);
            var details = log.LogDetails.Single().Details;
            Assert.Contains("jane@example.com", details);
            Assert.Contains("Admin", details);
            Assert.False(JsonDocument.Parse(details).RootElement.GetProperty("password").TryGetProperty("new_value", out _));
        }

        [Fact]
        public async Task Updated_ListsOnlyWhatChanged_AndFlagsAPasswordReset()
        {
            var (service, db) = Create();

            await service.LogUpdatedAsync(
                Guid.NewGuid(), Guid.NewGuid(),
                "Jane", "Jane Doe",
                "jane@example.com", "jane@example.com",
                UserProfileEnum.Normal, UserProfileEnum.Normal,
                true, false,
                isChangingPassword: true);

            var details = JsonDocument.Parse((await db.LogDetails.SingleAsync()).Details).RootElement;
            Assert.True(details.TryGetProperty("name", out _));
            Assert.True(details.TryGetProperty("active", out _));
            Assert.True(details.TryGetProperty("password", out _));
            Assert.False(details.TryGetProperty("email", out _));
            Assert.False(details.TryGetProperty("profile", out _));
        }

        [Fact]
        public async Task Updated_WithoutAPasswordChange_LeavesThePasswordOut()
        {
            var (service, db) = Create();

            await service.LogUpdatedAsync(
                Guid.NewGuid(), Guid.NewGuid(),
                "Jane", "Jane Doe",
                "jane@example.com", "jane@example.com",
                UserProfileEnum.Normal, UserProfileEnum.Normal,
                true, true,
                isChangingPassword: false);

            var details = JsonDocument.Parse((await db.LogDetails.SingleAsync()).Details).RootElement;
            Assert.False(details.TryGetProperty("password", out _));
        }

        [Fact]
        public async Task Deleted_IsAWarning_NamingTheUser()
        {
            var (service, db) = Create();
            var userId = Guid.NewGuid();

            await service.LogDeletedAsync(Guid.NewGuid(), userId, "Jane");

            var log = await db.Logs.SingleAsync();
            Assert.Equal((int)LogSeverityEnum.Warning, log.Severity);
            Assert.Equal((int)LogSubTypeEnum.Deleted, log.SubType);
            Assert.Equal(userId, log.AffectedUserId);
            Assert.Contains("Jane", log.Message);
        }
    }
}
