using System.Collections.Generic;
using BookingHub.Application.Localization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Localization;

namespace BookingHub.Api.Localization
{
    public static class LocalizationExtensions
    {
        /// <summary>
        /// Selects the language by the parameter "culture" or by the header Accept-Language
        /// </summary>
        /// <param name="app">Application builder</param>
        public static IApplicationBuilder UseApiLocalization(this IApplicationBuilder app)
        {
            string[] languages = { SupportedLanguages.RUSSIAN, SupportedLanguages.ENGLISH };
            var options = new RequestLocalizationOptions
            {
                ApplyCurrentCultureToResponseHeaders = true
            };

            options.SetDefaultCulture(SupportedLanguages.DEFAULT)
                .AddSupportedCultures(languages)
                .AddSupportedUICultures(languages);
            options.RequestCultureProviders = new List<IRequestCultureProvider>
            {
                new QueryStringRequestCultureProvider { Options = options },
                new AcceptLanguageHeaderRequestCultureProvider { Options = options }
            };

            return app.UseRequestLocalization(options);
        }
    }
}
