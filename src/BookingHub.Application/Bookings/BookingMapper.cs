using System;
using BookingHub.Application.Localization;
using BookingHub.Contracts.Bookings;
using BookingHub.Domain.Entities;

namespace BookingHub.Application.Bookings
{
    public static class BookingMapper
    {
        public static BookingResponse ToResponse(this Booking booking)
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
