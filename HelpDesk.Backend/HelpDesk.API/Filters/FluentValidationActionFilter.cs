using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HelpDesk.API.Filters;

public class FluentValidationActionFilter : IAsyncActionFilter
{
    private readonly IServiceProvider _serviceProvider;

    public FluentValidationActionFilter(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        foreach (var argument in context.ActionArguments.Values)
        {
            if (argument == null)
                continue;

            var argumentType = argument.GetType();

            var validatorType = typeof(IValidator<>)
                .MakeGenericType(argumentType);

            var validator = _serviceProvider.GetService(validatorType);

            if (validator == null)
                continue;

            var validationContextType = typeof(ValidationContext<>)
                .MakeGenericType(argumentType);

            var validationContext = Activator.CreateInstance(
                validationContextType,
                argument)!;

            var validateMethod = validatorType.GetMethod(
                "ValidateAsync",
                new[] { validationContextType, typeof(CancellationToken) });

            var validationTask = (Task<ValidationResult>)validateMethod!
                .Invoke(
                    validator,
                    new[] { validationContext, context.HttpContext.RequestAborted })!;

            var result = await validationTask;

            if (!result.IsValid)
            {
                var errors = result.Errors
                    .GroupBy(x => x.PropertyName)
                    .ToDictionary(
                        x => x.Key,
                        x => x.Select(e => e.ErrorMessage).ToArray());

                context.Result = new BadRequestObjectResult(
                    new ValidationProblemDetails(errors)
                    {
                        Status = StatusCodes.Status400BadRequest
                    });

                return;
            }
        }

        await next();
    }
}