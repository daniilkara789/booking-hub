using System.Globalization;

namespace BookingHub.Domain.Localization
{
    /// <summary>
    /// Text of the catalog in Russian and, optionally, in English
    /// </summary>
    public sealed class LocalizedText
    {
        private const string ENGLISH = "en";

        public string Ru { get; private set; } = string.Empty;
        public string? En { get; private set; }

        private LocalizedText()
        {
        }

        public LocalizedText(string ru, string? en)
        {
            Ru = ru;
            En = en;
        }

        /// <summary>
        /// Returns the text in the language of the culture, Russian is used when there is no translation
        /// </summary>
        /// <param name="culture">Requested culture</param>
        public string GetText(CultureInfo culture)
        {
            if (culture.TwoLetterISOLanguageName == ENGLISH && !string.IsNullOrWhiteSpace(En))
            {
                return En;
            }

            return Ru;
        }
    }
}
