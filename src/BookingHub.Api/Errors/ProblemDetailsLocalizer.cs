using BookingHub.Application.Localization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookingHub.Api.Errors
{
    public static class ProblemDetailsLocalizer
    {
        private const string TITLE_PREFIX = "Status";

        /// <summary>
        /// Replaces the standard English title with the title in the language of the request
        /// </summary>
        /// <param name="context">Response which is being written</param>
        public static void LocalizeTitle(ProblemDetailsContext context)
        {
            ProblemDetails details = context.ProblemDetails;

            if (details is HttpValidationProblemDetails or ValidationProblemDetails)
            {
                details.Title = Messages.Get(Messages.VALIDATION_FAILED);

                return;
            }

            details.Title = Messages.Find($"{TITLE_PREFIX}{details.Status}") ?? details.Title;
        }
    }
}
