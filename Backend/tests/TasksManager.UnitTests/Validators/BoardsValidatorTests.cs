using TasksManager.API.Features.Boards.CreateBoard;
using TasksManager.API.Features.Boards.CreateStep;
using TasksManager.API.Features.Boards.GetBoardAccess;
using TasksManager.API.Features.Boards.GetBoardTasks;
using TasksManager.API.Features.Boards.ReorderSteps;
using TasksManager.API.Features.Boards.SetBoardAccess;
using TasksManager.API.Features.Boards.UpdateBoard;
using TasksManager.API.Features.Boards.UpdateStep;
using TasksManager.Database.Enums;

namespace TasksManager.UnitTests.Validators
{
    public class CreateBoardValidatorTests
    {
        private readonly CreateBoardValidator _validator = new();

        [Fact]
        public void NameOnly_Passes() =>
            ValidationAssert.Valid(_validator, new CreateBoardCommand { Name = "Roadmap" });

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void MissingName_Fails(string name) =>
            ValidationAssert.Invalid(_validator, new CreateBoardCommand { Name = name }, "Name is required.");

        [Fact]
        public void NameOver255_Fails() =>
            ValidationAssert.Invalid(_validator, new CreateBoardCommand { Name = new string('a', 256) }, "Name is too long.");

        [Fact]
        public void DescriptionOver5000_Fails() =>
            ValidationAssert.Invalid(_validator, new CreateBoardCommand { Name = "Roadmap", Description = new string('a', 5001) }, "Description is too long.");
    }

    public class UpdateBoardValidatorTests
    {
        private readonly UpdateBoardValidator _validator = new();

        [Fact]
        public void ValidCommand_Passes() =>
            ValidationAssert.Valid(_validator, new UpdateBoardCommand { BoardId = 1, Name = "Roadmap", Description = "Plan" });

        [Fact]
        public void MissingName_Fails() =>
            ValidationAssert.Invalid(_validator, new UpdateBoardCommand { BoardId = 1, Name = " " }, "Name is required.");

        [Fact]
        public void DescriptionOver5000_Fails() =>
            ValidationAssert.Invalid(_validator, new UpdateBoardCommand { BoardId = 1, Name = "Roadmap", Description = new string('a', 5001) }, "Description is too long.");
    }

    public class StepNameValidatorTests
    {
        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void CreateStep_MissingName_Fails(string name) =>
            ValidationAssert.Invalid(new CreateStepValidator(), new CreateStepCommand { BoardId = 1, Name = name }, "Name is required.");

        [Fact]
        public void CreateStep_NameOver255_Fails() =>
            ValidationAssert.Invalid(new CreateStepValidator(), new CreateStepCommand { BoardId = 1, Name = new string('a', 256) }, "Name is too long.");

        [Fact]
        public void CreateStep_ValidName_Passes() =>
            ValidationAssert.Valid(new CreateStepValidator(), new CreateStepCommand { BoardId = 1, Name = "Review" });

        [Fact]
        public void UpdateStep_MissingName_Fails() =>
            ValidationAssert.Invalid(new UpdateStepValidator(), new UpdateStepCommand { BoardId = 1, StepId = 1, Name = "" }, "Name is required.");

        [Fact]
        public void UpdateStep_ValidName_Passes() =>
            ValidationAssert.Valid(new UpdateStepValidator(), new UpdateStepCommand { BoardId = 1, StepId = 1, Name = "Review" });
    }

    public class ReorderStepsValidatorTests
    {
        private readonly ReorderStepsValidator _validator = new();

        [Fact]
        public void UniqueIds_Pass() =>
            ValidationAssert.Valid(_validator, new ReorderStepsCommand { BoardId = 1, StepIds = [3, 1, 2] });

        [Fact]
        public void NullList_Fails() =>
            ValidationAssert.Invalid(_validator, new ReorderStepsCommand { BoardId = 1, StepIds = null }, "Step ids are required.");

        [Fact]
        public void DuplicateIds_Fail() =>
            ValidationAssert.Invalid(_validator, new ReorderStepsCommand { BoardId = 1, StepIds = [1, 2, 2] }, "Step ids must be unique.");

        [Fact]
        public void MoreThan200Ids_Fail() =>
            ValidationAssert.Invalid(
                _validator,
                new ReorderStepsCommand { BoardId = 1, StepIds = Enumerable.Range(1, 201).Select(i => (long)i).ToList() },
                "Too many steps.");
    }

    public class BoardIdValidatorTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void GetBoardTasks_NonPositiveId_Fails(long id) =>
            ValidationAssert.Invalid(new GetBoardTasksValidator(), new GetBoardTasksQuery { BoardId = id }, "Invalid board.");

        [Fact]
        public void GetBoardTasks_PositiveId_Passes() =>
            ValidationAssert.Valid(new GetBoardTasksValidator(), new GetBoardTasksQuery { BoardId = 1 });

        [Fact]
        public void GetBoardAccess_NonPositiveId_Fails() =>
            ValidationAssert.Invalid(new GetBoardAccessValidator(), new GetBoardAccessQuery { BoardId = 0 }, "Invalid board.");

        [Fact]
        public void GetBoardAccess_PositiveId_Passes() =>
            ValidationAssert.Valid(new GetBoardAccessValidator(), new GetBoardAccessQuery { BoardId = 1 });
    }

    public class SetBoardAccessValidatorTests
    {
        private readonly SetBoardAccessValidator _validator = new();

        private static SetBoardAccessCommand Command(BoardAccessLevelEnum? level) =>
            new() { BoardId = 1, UserId = Guid.NewGuid(), AccessLevel = level };

        [Theory]
        [InlineData(BoardAccessLevelEnum.Read)]
        [InlineData(BoardAccessLevelEnum.Write)]
        public void ValidLevels_Pass(BoardAccessLevelEnum level) =>
            ValidationAssert.Valid(_validator, Command(level));

        [Fact]
        public void NullLevel_MeansRemoveAccess_AndPasses() =>
            ValidationAssert.Valid(_validator, Command(null));

        [Fact]
        public void UnknownLevel_Fails() =>
            ValidationAssert.Invalid(_validator, Command((BoardAccessLevelEnum)7), "Invalid access level.");

        [Fact]
        public void EmptyUserId_Fails() =>
            ValidationAssert.Invalid(_validator, new SetBoardAccessCommand { BoardId = 1, UserId = Guid.Empty, AccessLevel = BoardAccessLevelEnum.Read }, "Invalid user.");

        [Fact]
        public void NonPositiveBoardId_Fails() =>
            ValidationAssert.Invalid(_validator, new SetBoardAccessCommand { BoardId = 0, UserId = Guid.NewGuid(), AccessLevel = BoardAccessLevelEnum.Read }, "Invalid board.");
    }
}
