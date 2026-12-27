using System;

namespace BookingHub.Application.Catalog
{
    public sealed record WorkingIntervalDto
    {
        public DayOfWeek DayOfWeek { get; init; }
        public TimeOnly StartTime { get; init; }
        public TimeOnly EndTime { get; init; }
    }
}
