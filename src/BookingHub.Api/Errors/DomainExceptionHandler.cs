using System;
using System.Threading;
using System.Threading.Tasks;
using BookingHub.Application.Localization;
using BookingHub.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookingHub.Api.Errors
{
    /// <summary>
    /// Converts domain errors to the ProblemDetails responses, all the other errors become 500
    /// </summary>
    public sealed class DomainExceptionHandler : IExceptionHandler
    {
        private const string CODE_EXTENSION = "code";

        private readonly IProblemDetailsService _problemDetailsService;

        public DomainExceptionHandler(IProblemDetailsService problemDetailsService)
        {
            _problemDetailsService = problemDetailsService;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            if (exception is not DomainException domainException)
            {
                return false;
            }

            int statusCode = GetStatusCode(exception);
            httpContext.Response.StatusCode = statusCode;

            return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = new ProblemDetails
                {
                    Status = statusCode,
                    Detail = Messages.Get(domainException.Code.ToString(), domainException.Arguments),
                    Extensions = { [CODE_EXTENSION] = domainException.Code.ToString() }
                }
            });
        }

        private static int GetStatusCode(Exception exception)
        {
            return exception switch
            {
                NotFoundException => StatusCodes.Status404NotFound,
                ConflictException => StatusCodes.Status409Conflict,
                InvalidCredentialsException => StatusCodes.Status401Unauthorized,
                _ => StatusCodes.Status422UnprocessableEntity
            };
        }
    }
}
