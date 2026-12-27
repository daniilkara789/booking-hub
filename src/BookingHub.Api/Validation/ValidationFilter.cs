using System;
using System.Threading.Tasks;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BookingHub.Api.Validation
{
    /// <summary>
    /// Runs the FluentValidation validators registered for the arguments of an action
    /// </summary>
    public sealed class ValidationFilter : IAsyncActionFilter
    {
        private readonly IServiceProvider _serviceProvider;

        public ValidationFilter(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            foreach (object? argument in context.ActionArguments.Values)
            {
                if (argument is null)
                {
                    continue;
                }

                Type validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());

                if (_serviceProvider.GetService(validatorType) is not IValidator validator)
                {
                    continue;
                }

                ValidationResult result = await validator.ValidateAsync(
                    new ValidationContext<object>(argument),
                    context.HttpContext.RequestAborted);

                if (!result.IsValid)
                {
                    context.Result = new BadRequestObjectResult(new ValidationProblemDetails(result.ToDictionary()));

                    return;
                }
            }

            await next();
        }
    }
}
