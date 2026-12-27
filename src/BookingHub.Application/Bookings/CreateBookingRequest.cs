using System;

namespace BookingHub.Application.Bookings
{
    public sealed record CreateBookingRequest
    {
        public Guid SpecialistId { get; init; }
        public Guid ServiceId { get; init; }
        public DateTimeOffset StartsAt { get; init; }
        public string? Comment { get; init; }
    }
}
