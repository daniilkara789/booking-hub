using System;
using BookingHub.Application.Localization;

namespace BookingHub.Application.Catalog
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
