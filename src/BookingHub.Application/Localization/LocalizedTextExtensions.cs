using System.Globalization;
using BookingHub.Domain.Localization;

namespace BookingHub.Application.Localization
{
    public static class LocalizedTextExtensions
    {
        /// <summary>
        /// Returns the text in the language of the current request
        /// </summary>
        /// <param name="text">Text of the catalog</param>
        public static string Localize(this LocalizedText text)
        {
            return text.GetText(CultureInfo.CurrentUICulture);
        }
    }
}
