using System;

namespace BookingHub.Application.Catalog
{
    public sealed record OrganizationResponse
    {
        public required Guid Id { get; init; }
        public required string CategoryCode { get; init; }
        public required string Name { get; init; }
        public required string Address { get; init; }
        public required string TimeZoneId { get; init; }
        public required string CurrencyCode { get; init; }
    }
}
