using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Enums;
using TasksManager.Shared.Services.Logging;
using TasksManager.Shared.Services.Logging.Models;

namespace TasksManager.UnitTests.Logging
{
    public class FieldChangeLogServiceTests
    {
        private static (FieldChangeLogService Service, TasksManagerDbContext Db) Create(string forwardedFor = null)
        {
            var db = TestDb.Create();
            var accessor = Substitute.For<IHttpContextAccessor>();
            if (forwardedFor is not null)
            {
                var ctx = new DefaultHttpContext();
                ctx.Request.Headers["X-Forwarded-For"] = forwardedFor;
                accessor.HttpContext.Returns(ctx);
            }
            return (new FieldChangeLogService(new LogService(db, accessor)), db);
        }

        private static async Task<(TasksManager.Database.Entities.Log Log, JsonElement Details)> ReadOnlyLog(TasksManagerDbContext db)
        {
            var log = await db.Logs.Include(l => l.LogDetails).SingleAsync();
            var detail = Assert.Single(log.LogDetails);
            Assert.Equal("LogFieldChange", detail.DetailsDataType);
            return (log, JsonDocument.Parse(detail.Details).RootElement);
        }

        [Fact]
        public async Task LogCreate_StoresTheNewValuesAsInserts()
        {
            var (service, db) = Create();
            var responsible = Guid.NewGuid();
            var userId = Guid.NewGuid();

            await service.LogCreateAsync(
                LogTypeEnum.Users, LogSubTypeEnum.Created, "User created", responsible,
                [new LogFieldInput { Key = "name", FriendlyName = "Name", NewValue = "Jane" }],
                new LogTarget(UserId: userId));

            var (log, details) = await ReadOnlyLog(db);
            Assert.Equal("User created", log.Message);
            Assert.Equal((int)LogTypeEnum.Users, log.Type);
            Assert.Equal((int)LogSubTypeEnum.Created, log.SubType);
            Assert.Equal(responsible, log.ResponsibleId);
            Assert.Equal(userId, log.AffectedUserId);
            Assert.Equal("insert", details.GetProperty("name").GetProperty("status").GetString());
            Assert.Equal("Jane", details.GetProperty("name").GetProperty("new_value").GetString());
        }

        [Fact]
        public async Task LogCreate_NeverStoresSensitiveValues()
        {
            var (service, db) = Create();

            await service.LogCreateAsync(
                LogTypeEnum.Users, LogSubTypeEnum.Created, "User created", Guid.NewGuid(),
                [new LogFieldInput { Key = "password", FriendlyName = "Password", Sensitive = true, NewValue = "hunter2-hunter2" }]);

            var detail = (await db.LogDetails.SingleAsync()).Details;
            Assert.DoesNotContain("hunter2", detail);
            Assert.False(JsonDocument.Parse(detail).RootElement.GetProperty("password").TryGetProperty("new_value", out _));
        }

        [Fact]
        public async Task LogUpdate_KeepsOnlyTheFieldsThatChanged()
        {
            var (service, db) = Create();

            await service.LogUpdateAsync(
                LogTypeEnum.Boards, LogSubTypeEnum.Updated, "Board updated", Guid.NewGuid(),
                [
                    new LogFieldInput { Key = "name", FriendlyName = "Name", OldValue = "Old", NewValue = "New" },
                    new LogFieldInput { Key = "description", FriendlyName = "Description", OldValue = "Same", NewValue = "Same" },
                ]);

            var (_, details) = await ReadOnlyLog(db);
            Assert.False(details.TryGetProperty("description", out _));
            var name = details.GetProperty("name");
            Assert.Equal("modified", name.GetProperty("status").GetString());
            Assert.Equal("Old", name.GetProperty("old_value").GetString());
            Assert.Equal("New", name.GetProperty("new_value").GetString());
        }

        [Fact]
        public async Task LogUpdate_NeverStoresSensitiveValues_ButRecordsThatTheyChanged()
        {
            var (service, db) = Create();

            await service.LogUpdateAsync(
                LogTypeEnum.Users, LogSubTypeEnum.Updated, "User updated", Guid.NewGuid(),
                [new LogFieldInput { Key = "password", FriendlyName = "Password", Sensitive = true, Changed = true, OldValue = "old-secret-1", NewValue = "new-secret-1" }]);

            var detail = (await db.LogDetails.SingleAsync()).Details;
            Assert.DoesNotContain("secret", detail);
            var password = JsonDocument.Parse(detail).RootElement.GetProperty("password");
            Assert.Equal("modified", password.GetProperty("status").GetString());
        }

        [Fact]
        public async Task LogUpdate_ASensitiveFieldMarkedUnchanged_IsLeftOut()
        {
            var (service, db) = Create();

            await service.LogUpdateAsync(
                LogTypeEnum.Users, LogSubTypeEnum.Updated, "User updated", Guid.NewGuid(),
                [
                    new LogFieldInput { Key = "name", FriendlyName = "Name", OldValue = "A", NewValue = "B" },
                    new LogFieldInput { Key = "password", FriendlyName = "Password", Sensitive = true, Changed = false },
                ]);

            var (_, details) = await ReadOnlyLog(db);
            Assert.True(details.TryGetProperty("name", out _));
            Assert.False(details.TryGetProperty("password", out _));
        }

        [Fact]
        public async Task LogUpdate_TheChangedFlagOverridesTheValueComparison()
        {
            var (service, db) = Create();

            await service.LogUpdateAsync(
                LogTypeEnum.Tasks, LogSubTypeEnum.Updated, "Task updated", Guid.NewGuid(),
                [new LogFieldInput { Key = "title", FriendlyName = "Title", OldValue = "Same", NewValue = "Same", Changed = true }]);

            var (_, details) = await ReadOnlyLog(db);
            Assert.True(details.TryGetProperty("title", out _));
        }

        [Fact]
        public async Task Targets_AreStoredOnTheLog()
        {
            var (service, db) = Create();

            await service.LogCreateAsync(
                LogTypeEnum.Tasks, LogSubTypeEnum.Created, "Task created", null,
                [new LogFieldInput { Key = "title", FriendlyName = "Title", NewValue = "T" }],
                new LogTarget(BoardId: 4, TaskId: 9));

            var log = await db.Logs.SingleAsync();
            Assert.Null(log.ResponsibleId);
            Assert.Equal(4, log.AffectedBoardId);
            Assert.Equal(9, log.AffectedTaskId);
        }

        [Fact]
        public async Task TheClientIp_ComesFromTheFirstForwardedAddress()
        {
            var (service, db) = Create(forwardedFor: "203.0.113.7, 10.0.0.1");

            await service.LogCreateAsync(
                LogTypeEnum.General, LogSubTypeEnum.Created, "x", null,
                [new LogFieldInput { Key = "k", FriendlyName = "K", NewValue = "v" }]);

            Assert.Equal("203.0.113.7", (await db.Logs.SingleAsync()).IpAddress);
        }

        [Fact]
        public async Task WithoutAnHttpContext_TheIpIsEmpty()
        {
            var (service, db) = Create();

            await service.LogCreateAsync(
                LogTypeEnum.General, LogSubTypeEnum.Created, "x", null,
                [new LogFieldInput { Key = "k", FriendlyName = "K", NewValue = "v" }]);

            Assert.Null((await db.Logs.SingleAsync()).IpAddress);
        }
    }
}
