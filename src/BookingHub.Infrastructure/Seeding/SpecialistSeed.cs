using System.Collections.Generic;
using BookingHub.Contracts.Localization;

namespace BookingHub.Infrastructure.Seeding
{
    public sealed record SpecialistSeed
    {
        public required string Specialization { get; init; }
        public required LocalizedTextDto FullName { get; init; }
        public LocalizedTextDto? Bio { get; init; }
        public required IReadOnlyList<ScheduleSeed> Schedule { get; init; }
    }
}
