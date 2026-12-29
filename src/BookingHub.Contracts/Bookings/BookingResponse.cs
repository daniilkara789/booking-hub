using System;
using BookingHub.Domain.Enums;

namespace BookingHub.Contracts.Bookings
{
    public sealed record BookingResponse
    {
        public required Guid Id { get; init; }
        public required string OrganizationName { get; init; }
        public required string Address { get; init; }
        public required Guid SpecialistId { get; init; }
        public required string SpecialistName { get; init; }
        public required Guid ServiceId { get; init; }
        public required string ServiceName { get; init; }
        public required string CustomerName { get; init; }
        public required DateTimeOffset StartsAt { get; init; }
        public required DateTimeOffset EndsAt { get; init; }
        public required decimal Price { get; init; }
        public required string CurrencyCode { get; init; }
        public required string? Comment { get; init; }
        public required BookingStatus Status { get; init; }
    }
}
