using System.Collections.Generic;
using BookingHub.Application.Localization;

namespace BookingHub.Infrastructure.Seeding
{
    public sealed record OrganizationSeed
    {
        public required LocalizedTextDto Name { get; init; }
        public required LocalizedTextDto Address { get; init; }
        public required string TimeZoneId { get; init; }
        public required string CurrencyCode { get; init; }
        public required IReadOnlyList<ServiceSeed> Services { get; init; }
        public required IReadOnlyList<SpecialistSeed> Specialists { get; init; }
    }
}
