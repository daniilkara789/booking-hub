using System;
using System.Collections.Generic;

namespace BookingHub.Infrastructure.Seeding
{
    public sealed record ScheduleSeed
    {
        public required IReadOnlyList<DayOfWeek> Days { get; init; }
        public required TimeOnly StartTime { get; init; }
        public required TimeOnly EndTime { get; init; }
    }
}
