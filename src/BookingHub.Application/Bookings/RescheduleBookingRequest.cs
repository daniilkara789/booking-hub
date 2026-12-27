using System;

namespace BookingHub.Application.Bookings
{
    public sealed record RescheduleBookingRequest
    {
        public DateTimeOffset StartsAt { get; init; }
    }
}
