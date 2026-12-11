using TasksManager.API.Features.Tasks.CreateTask;
using TasksManager.API.Features.Tasks.MoveTask;
using TasksManager.API.Features.Tasks.UpdateTask;

namespace TasksManager.UnitTests.Validators
{
    public class CreateTaskValidatorTests
    {
        private readonly CreateTaskValidator _validator = new();

        private static CreateTaskCommand Valid() => new() { BoardId = 1, StepId = 2, Title = "Write the docs" };

        [Fact]
        public void TitleOnly_Passes() => ValidationAssert.Valid(_validator, Valid());

        [Fact]
        public void WithAssigneeAndDueDate_Passes()
        {
            var c = Valid(); c.AssigneeId = Guid.NewGuid(); c.DueDate = new DateOnly(2026, 12, 31);
            ValidationAssert.Valid(_validator, c);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void MissingStep_Fails(long stepId)
        {
            var c = Valid(); c.StepId = stepId;
            ValidationAssert.Invalid(_validator, c, "Step is required.");
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void MissingTitle_Fails(string title)
        {
            var c = Valid(); c.Title = title;
            ValidationAssert.Invalid(_validator, c, "Title is required.");
        }

        [Fact]
        public void TitleOver255_Fails()
        {
            var c = Valid(); c.Title = new string('a', 256);
            ValidationAssert.Invalid(_validator, c, "Title is too long.");
        }

        [Fact]
        public void DescriptionOver10000_Fails()
        {
            var c = Valid(); c.Description = new string('a', 10001);
            ValidationAssert.Invalid(_validator, c, "Description is too long.");
        }

        [Fact]
        public void DescriptionAt10000_Passes()
        {
            var c = Valid(); c.Description = new string('a', 10000);
            ValidationAssert.Valid(_validator, c);
        }
    }

    public class UpdateTaskValidatorTests
    {
        private readonly UpdateTaskValidator _validator = new();

        [Fact]
        public void ValidCommand_Passes() =>
            ValidationAssert.Valid(_validator, new UpdateTaskCommand { BoardId = 1, TaskId = 1, Title = "New title" });

        [Fact]
        public void MissingTitle_Fails() =>
            ValidationAssert.Invalid(_validator, new UpdateTaskCommand { BoardId = 1, TaskId = 1, Title = "  " }, "Title is required.");

        [Fact]
        public void TitleOver255_Fails() =>
            ValidationAssert.Invalid(_validator, new UpdateTaskCommand { BoardId = 1, TaskId = 1, Title = new string('a', 256) }, "Title is too long.");

        [Fact]
        public void DescriptionOver10000_Fails() =>
            ValidationAssert.Invalid(_validator, new UpdateTaskCommand { BoardId = 1, TaskId = 1, Title = "t", Description = new string('a', 10001) }, "Description is too long.");
    }

    public class MoveTaskValidatorTests
    {
        private readonly MoveTaskValidator _validator = new();

        [Fact]
        public void NoIndex_MeansEndOfStep_AndPasses() =>
            ValidationAssert.Valid(_validator, new MoveTaskCommand { BoardId = 1, TaskId = 1, StepId = 2, Index = null });

        [Theory]
        [InlineData(0)]
        [InlineData(5)]
        public void NonNegativeIndex_Passes(int index) =>
            ValidationAssert.Valid(_validator, new MoveTaskCommand { BoardId = 1, TaskId = 1, StepId = 2, Index = index });

        [Fact]
        public void NegativeIndex_Fails() =>
            ValidationAssert.Invalid(_validator, new MoveTaskCommand { BoardId = 1, TaskId = 1, StepId = 2, Index = -1 }, "Index can't be negative.");

        [Fact]
        public void MissingStep_Fails() =>
            ValidationAssert.Invalid(_validator, new MoveTaskCommand { BoardId = 1, TaskId = 1, StepId = 0 }, "Step is required.");
    }
}
