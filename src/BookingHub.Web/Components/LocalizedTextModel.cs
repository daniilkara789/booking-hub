using BookingHub.Contracts.Localization;

namespace BookingHub.Web.Components
{
    /// <summary>
    /// Editable text in two languages
    /// </summary>
    public sealed class LocalizedTextModel
    {
        public string Ru { get; set; } = string.Empty;
        public string En { get; set; } = string.Empty;

        public LocalizedTextDto ToDto()
        {
            return new LocalizedTextDto
            {
                Ru = Ru.Trim(),
                En = string.IsNullOrWhiteSpace(En) ? null : En.Trim()
            };
        }

        public LocalizedTextDto? ToOptionalDto()
        {
            return string.IsNullOrWhiteSpace(Ru) && string.IsNullOrWhiteSpace(En) ? null : ToDto();
        }
    }
}
