using FluentValidation;
using MediatR;
using TasksManager.API.Behaviors;

namespace TasksManager.UnitTests.Behaviors
{
    public class ValidationBehaviorTests
    {
        public record Ping(string Name) : IRequest<string>;

        private class NameRequired : AbstractValidator<Ping>
        {
            public NameRequired() => RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
        }

        private class NameTooLong : AbstractValidator<Ping>
        {
            public NameTooLong() => RuleFor(x => x.Name).MaximumLength(3).WithMessage("Name is too long.");
        }

        private static (RequestHandlerDelegate<string> Next, Func<int> Calls) Next()
        {
            var calls = 0;
            return (() => { calls++; return Task.FromResult("handled"); }, () => calls);
        }

        [Fact]
        public async Task NoValidators_RunsTheHandler()
        {
            var (next, calls) = Next();
            var behavior = new ValidationBehavior<Ping, string>([]);

            var result = await behavior.Handle(new Ping(""), next, CancellationToken.None);

            Assert.Equal("handled", result);
            Assert.Equal(1, calls());
        }

        [Fact]
        public async Task ValidRequest_RunsTheHandler()
        {
            var (next, calls) = Next();
            var behavior = new ValidationBehavior<Ping, string>([new NameRequired()]);

            var result = await behavior.Handle(new Ping("Jane"), next, CancellationToken.None);

            Assert.Equal("handled", result);
            Assert.Equal(1, calls());
        }

        [Fact]
        public async Task InvalidRequest_ThrowsTheFirstMessage_AndSkipsTheHandler()
        {
            var (next, calls) = Next();
            var behavior = new ValidationBehavior<Ping, string>([new NameRequired()]);

            var ex = await Assert.ThrowsAsync<ValidationException>(() => behavior.Handle(new Ping(""), next, CancellationToken.None));

            Assert.Equal("Name is required.", ex.Message);
            Assert.Equal(0, calls());
        }

        [Fact]
        public async Task SeveralValidators_AllRun_AndTheFailingOneWins()
        {
            var (next, calls) = Next();
            var behavior = new ValidationBehavior<Ping, string>([new NameRequired(), new NameTooLong()]);

            var ex = await Assert.ThrowsAsync<ValidationException>(() => behavior.Handle(new Ping("Jane"), next, CancellationToken.None));

            Assert.Equal("Name is too long.", ex.Message);
            Assert.Equal(0, calls());
        }
    }
}
