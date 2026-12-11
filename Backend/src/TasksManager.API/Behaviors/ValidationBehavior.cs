using FluentValidation;
using MediatR;

namespace TasksManager.API.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators) : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
        {
            if (!validators.Any())
                return await next();

            var results = await Task.WhenAll(validators.Select(v => v.ValidateAsync(request, ct)));

            var firstError = results
                .SelectMany(r => r.Errors)
                .FirstOrDefault(e => e != null)
                ?.ErrorMessage;

            if (firstError != null)
                throw new ValidationException(firstError);

            return await next();
        }
    }
}
