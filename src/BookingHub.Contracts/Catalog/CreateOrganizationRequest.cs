using System;
using BookingHub.Contracts.Localization;

namespace BookingHub.Contracts.Catalog
{
    public sealed record CreateOrganizationRequest
    {
        public Guid CategoryId { get; init; }
        public LocalizedTextDto Name { get; init; } = new LocalizedTextDto();
        public LocalizedTextDto Address { get; init; } = new LocalizedTextDto();
        public string TimeZoneId { get; init; } = string.Empty;
        public string CurrencyCode { get; init; } = string.Empty;
    }
}
