using System;
using BookingHub.Application.Localization;
using BookingHub.Domain.Entities;
using BookingHub.Domain.Enums;

namespace BookingHub.Application.Bookings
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

        public static BookingResponse FromEntity(Booking booking)
        {
            Organization organization = booking.Specialist.Organization;
            TimeZoneInfo timeZone = organization.GetTimeZone();

            return new BookingResponse
            {
                Id = booking.Id,
                OrganizationName = organization.Name.Localize(),
                Address = organization.Address.Localize(),
                SpecialistId = booking.SpecialistId,
                SpecialistName = booking.Specialist.FullName.Localize(),
                ServiceId = booking.ServiceId,
                ServiceName = booking.Service.Name.Localize(),
                CustomerName = booking.Customer.FullName,
                StartsAt = TimeZoneInfo.ConvertTime(booking.StartsAt, timeZone),
                EndsAt = TimeZoneInfo.ConvertTime(booking.EndsAt, timeZone),
                Price = booking.Price,
                CurrencyCode = organization.CurrencyCode,
                Comment = booking.Comment,
                Status = booking.Status
            };
        }
    }
}
