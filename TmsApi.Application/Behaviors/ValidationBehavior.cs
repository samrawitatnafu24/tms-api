using FluentValidation;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace TmsApi.Application.Behaviors;

public class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken ct)
    {
        // 1. Short-circuit immediately if no validation rules are defined for this request type
        if (!validators.Any())
            return await next();

        // 2. Build the target validation context mapping
        var context = new ValidationContext<TRequest>(request);

        // 3. Collect validation failures across all registered validators for this model type
        var failures = validators
            .Select(v => v.Validate(context))
            .SelectMany(result => result.Errors)
            .Where(f => f is not null)
            .ToList();

        // 4. Throw a structural ValidationException if input schema errors are found
        if (failures.Count > 0)
            throw new ValidationException(failures);

        // 5. Hand execution over to the next behavior or inner command handler
        return await next(ct);
    }
}
