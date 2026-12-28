using BookingHub.Application.Localization;

namespace BookingHub.Application.Catalog
{
    public sealed record CreateSpecializationRequest
    {
        public string Code { get; init; } = string.Empty;
        public LocalizedTextDto Name { get; init; } = new LocalizedTextDto();
    }
}
