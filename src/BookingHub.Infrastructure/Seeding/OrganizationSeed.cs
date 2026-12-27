using System.Collections.Generic;

namespace BookingHub.Infrastructure.Seeding
{
    public sealed record OrganizationSeed
    {
        public required string Name { get; init; }
        public required string Address { get; init; }
        public required string TimeZoneId { get; init; }
        public required string CurrencyCode { get; init; }
        public required IReadOnlyList<ServiceSeed> Services { get; init; }
        public required IReadOnlyList<SpecialistSeed> Specialists { get; init; }
    }
}
