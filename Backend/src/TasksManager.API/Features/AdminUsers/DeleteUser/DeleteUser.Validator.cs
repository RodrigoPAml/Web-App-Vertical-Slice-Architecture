using FluentValidation;

namespace TasksManager.API.Features.AdminUsers.DeleteUser
{
    public class DeleteUserValidator : AbstractValidator<DeleteUserCommand>
    {
        public DeleteUserValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Invalid user.");
        }
    }
}
