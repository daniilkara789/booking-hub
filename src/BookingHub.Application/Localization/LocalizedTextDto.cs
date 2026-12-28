using BookingHub.Domain.Localization;

namespace BookingHub.Application.Localization
{
    /// <summary>
    /// Text in Russian (required) and in English (optional)
    /// </summary>
    public sealed record LocalizedTextDto
    {
        public string Ru { get; init; } = string.Empty;
        public string? En { get; init; }

        public LocalizedText ToText()
        {
            return new LocalizedText(Ru, En);
        }
    }
}
