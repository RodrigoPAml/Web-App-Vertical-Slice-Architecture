using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using TasksManager.API.Services;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;
using TasksManager.Database.Enums;

namespace TasksManager.UnitTests.Services
{
    public class UserContextTests
    {
        private static User NewUser(UserProfileEnum profile = UserProfileEnum.Normal, bool active = true, bool deleted = false) => new()
        {
            Id = Guid.NewGuid(),
            Name = "User",
            Email = $"{Guid.NewGuid():N}@example.com",
            Password = "hash",
            Profile = (int)profile,
            Active = active,
            Deleted = deleted,
        };

        private static Board NewBoard(bool deleted = false) => new() { Name = "Board", Deleted = deleted };

        private static UserContext ContextFor(TasksManagerDbContext db, Guid? userId)
        {
            var http = new DefaultHttpContext();
            if (userId.HasValue)
                http.User = new ClaimsPrincipal(new ClaimsIdentity([new Claim(JwtRegisteredClaimNames.Sub, userId.Value.ToString())], "test"));
            var accessor = Substitute.For<IHttpContextAccessor>();
            accessor.HttpContext.Returns(http);
            return new UserContext(accessor, db);
        }

        private static async Task Grant(TasksManagerDbContext db, User user, Board board, BoardAccessLevelEnum level)
        {
            db.UserBoards.Add(new UserBoard { UserId = user.Id, BoardId = board.Id, AccessLevel = (int)level });
            await db.SaveChangesAsync();
        }

        [Fact]
        public async Task TheUserIdAndNameComeFromTheClaims()
        {
            var db = TestDb.Create();
            var id = Guid.NewGuid();
            var http = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(
                [
                    new Claim(JwtRegisteredClaimNames.Sub, id.ToString()),
                    new Claim(JwtRegisteredClaimNames.Name, "Jane"),
                    new Claim(JwtRegisteredClaimNames.Email, "jane@example.com"),
                ], "test")),
            };
            var accessor = Substitute.For<IHttpContextAccessor>();
            accessor.HttpContext.Returns(http);

            var context = new UserContext(accessor, db);

            Assert.Equal(id, context.UserId);
            Assert.Equal("Jane", context.Name);
            Assert.Equal("jane@example.com", context.Email);
            await Task.CompletedTask;
        }

        [Fact]
        public async Task WithoutALogin_NothingIsAllowed()
        {
            var db = TestDb.Create();
            var board = NewBoard();
            db.Boards.Add(board);
            await db.SaveChangesAsync();
            var context = ContextFor(db, null);

            Assert.Null(context.UserId);
            Assert.False(await context.IsValidUser());
            Assert.False(await context.IsAdmin());
            Assert.Null(await context.GetBoardAccessAsync(board.Id));
        }

        [Fact]
        public async Task ATokenForAnUnknownUser_IsNotValid()
        {
            var db = TestDb.Create();

            Assert.False(await ContextFor(db, Guid.NewGuid()).IsValidUser());
        }

        [Theory]
        [InlineData(true, false, true)]
        [InlineData(false, false, false)]
        [InlineData(true, true, false)]
        public async Task IsValidUser_NeedsAnActiveUndeletedUser(bool active, bool deleted, bool expected)
        {
            var db = TestDb.Create();
            var user = NewUser(active: active, deleted: deleted);
            db.Users.Add(user);
            await db.SaveChangesAsync();

            Assert.Equal(expected, await ContextFor(db, user.Id).IsValidUser());
        }

        [Fact]
        public async Task IsAdmin_IsTrueOnlyForAnActiveAdmin()
        {
            var db = TestDb.Create();
            var admin = NewUser(UserProfileEnum.Admin);
            var normal = NewUser();
            var inactiveAdmin = NewUser(UserProfileEnum.Admin, active: false);
            var deletedAdmin = NewUser(UserProfileEnum.Admin, deleted: true);
            db.Users.AddRange(admin, normal, inactiveAdmin, deletedAdmin);
            await db.SaveChangesAsync();

            Assert.True(await ContextFor(db, admin.Id).IsAdmin());
            Assert.False(await ContextFor(db, normal.Id).IsAdmin());
            Assert.False(await ContextFor(db, inactiveAdmin.Id).IsAdmin());
            Assert.False(await ContextFor(db, deletedAdmin.Id).IsAdmin());
        }

        [Fact]
        public async Task AnAdmin_HasWriteAccessToEveryExistingBoard_WithoutAnAccessRow()
        {
            var db = TestDb.Create();
            var admin = NewUser(UserProfileEnum.Admin);
            var board = NewBoard();
            db.Users.Add(admin);
            db.Boards.Add(board);
            await db.SaveChangesAsync();

            Assert.Equal(BoardAccessLevelEnum.Write, await ContextFor(db, admin.Id).GetBoardAccessAsync(board.Id));
        }

        [Fact]
        public async Task AnAdmin_HasNoAccessToADeletedOrMissingBoard()
        {
            var db = TestDb.Create();
            var admin = NewUser(UserProfileEnum.Admin);
            var deleted = NewBoard(deleted: true);
            db.Users.Add(admin);
            db.Boards.Add(deleted);
            await db.SaveChangesAsync();
            var context = ContextFor(db, admin.Id);

            Assert.Null(await context.GetBoardAccessAsync(deleted.Id));
            Assert.Null(await context.GetBoardAccessAsync(12345));
        }

        [Theory]
        [InlineData(BoardAccessLevelEnum.Read)]
        [InlineData(BoardAccessLevelEnum.Write)]
        public async Task ANormalUser_GetsExactlyTheLevelTheyWereGiven(BoardAccessLevelEnum level)
        {
            var db = TestDb.Create();
            var user = NewUser();
            var board = NewBoard();
            db.Users.Add(user);
            db.Boards.Add(board);
            await db.SaveChangesAsync();
            await Grant(db, user, board, level);

            Assert.Equal(level, await ContextFor(db, user.Id).GetBoardAccessAsync(board.Id));
        }

        [Fact]
        public async Task ANormalUser_HasNoAccessToABoardTheyWereNotGiven()
        {
            var db = TestDb.Create();
            var user = NewUser();
            var other = NewUser();
            var board = NewBoard();
            db.Users.AddRange(user, other);
            db.Boards.Add(board);
            await db.SaveChangesAsync();
            await Grant(db, other, board, BoardAccessLevelEnum.Write);

            Assert.Null(await ContextFor(db, user.Id).GetBoardAccessAsync(board.Id));
        }

        [Fact]
        public async Task ANormalUser_LosesAccessWhenTheBoardIsDeleted()
        {
            var db = TestDb.Create();
            var user = NewUser();
            var board = NewBoard(deleted: true);
            db.Users.Add(user);
            db.Boards.Add(board);
            await db.SaveChangesAsync();
            await Grant(db, user, board, BoardAccessLevelEnum.Write);

            Assert.Null(await ContextFor(db, user.Id).GetBoardAccessAsync(board.Id));
        }

        [Theory]
        [InlineData(false, false)]
        [InlineData(true, true)]
        public async Task AnInactiveOrDeletedUser_LosesTheirBoardAccess(bool active, bool deleted)
        {
            var db = TestDb.Create();
            var user = NewUser(active: active, deleted: deleted);
            var board = NewBoard();
            db.Users.Add(user);
            db.Boards.Add(board);
            await db.SaveChangesAsync();
            await Grant(db, user, board, BoardAccessLevelEnum.Write);

            Assert.Null(await ContextFor(db, user.Id).GetBoardAccessAsync(board.Id));
        }
    }
}
