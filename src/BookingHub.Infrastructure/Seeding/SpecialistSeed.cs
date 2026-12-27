using System.Collections.Generic;

namespace BookingHub.Infrastructure.Seeding
{
    public sealed record SpecialistSeed
    {
        public required string Specialization { get; init; }
        public required string FullName { get; init; }
        public string? Bio { get; init; }
        public required IReadOnlyList<ScheduleSeed> Schedule { get; init; }
    }
}
