using System;

namespace BookingHub.Contracts.Bookings
{
    public sealed record RescheduleBookingRequest
    {
        public DateTimeOffset StartsAt { get; init; }
    }
}
