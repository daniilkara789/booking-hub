using System;

namespace BookingHub.Application.Scheduling
{
    /// <summary>
    /// Free slot, the time is given with the offset of the organization
    /// </summary>
    public sealed record SlotResponse
    {
        public required DateTimeOffset StartsAt { get; init; }
        public required DateTimeOffset EndsAt { get; init; }
    }
}
