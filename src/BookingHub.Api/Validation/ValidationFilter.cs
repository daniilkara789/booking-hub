using System;
using System.Threading.Tasks;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace BookingHub.Api.Validation
{
    /// <summary>
    /// Runs the FluentValidation validators registered for the arguments of an action
    /// </summary>
    public sealed class ValidationFilter : IAsyncActionFilter
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ProblemDetailsFactory _problemDetailsFactory;

        public ValidationFilter(IServiceProvider serviceProvider, ProblemDetailsFactory problemDetailsFactory)
        {
            _serviceProvider = serviceProvider;
            _problemDetailsFactory = problemDetailsFactory;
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
                    result.Errors.ForEach(
                        error => context.ModelState.AddModelError(error.PropertyName, error.ErrorMessage));
                    context.Result = new BadRequestObjectResult(
                        _problemDetailsFactory.CreateValidationProblemDetails(context.HttpContext, context.ModelState));

                    return;
                }
            }

            await next();
        }
    }
}
