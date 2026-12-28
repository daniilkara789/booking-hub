using System.Globalization;
using System.Resources;

namespace BookingHub.Application.Localization
{
    /// <summary>
    /// Texts from Messages.resx (English) and Messages.ru.resx (Russian)
    /// </summary>
    public static class Messages
    {
        public const string UNKNOWN_TIME_ZONE = "UnknownTimeZone";
        public const string OVERLAPPING_INTERVALS = "OverlappingIntervals";
        public const string VALIDATION_FAILED = "ValidationFailed";

        private static readonly ResourceManager _resources = new ResourceManager(typeof(Messages));

        /// <summary>
        /// Returns the text in the language of the current request
        /// </summary>
        /// <param name="name">Name of the resource</param>
        /// <param name="arguments">Values for the placeholders</param>
        /// <returns>Formatted text or null when there is no such resource</returns>
        public static string? Find(string name, params object[] arguments)
        {
            string? text = _resources.GetString(name, CultureInfo.CurrentUICulture);

            return text is null ? null : string.Format(CultureInfo.CurrentCulture, text, arguments);
        }

        public static string Get(string name, params object[] arguments)
        {
            return Find(name, arguments) ?? name;
        }
    }
}
