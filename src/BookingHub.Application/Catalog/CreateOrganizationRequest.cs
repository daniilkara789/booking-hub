using System;

namespace BookingHub.Application.Catalog
{
    public sealed record CreateOrganizationRequest
    {
        public Guid CategoryId { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Address { get; init; } = string.Empty;
        public string TimeZoneId { get; init; } = string.Empty;
        public string CurrencyCode { get; init; } = string.Empty;
    }
}
