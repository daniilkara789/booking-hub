using System;
using BookingHub.Domain.Entities;
using BookingHub.Domain.Enums;
using BookingHub.Domain.Exceptions;
using BookingHub.Domain.Localization;
using BookingHub.Domain.Scheduling;
using Xunit;

namespace BookingHub.UnitTests
{
    public sealed class BookingTests
    {
        private static readonly DateTimeOffset _visitStart = new DateTimeOffset(2026, 6, 1, 12, 0, 0, TimeSpan.Zero);
        private static readonly TimeSpan _deadline = TimeSpan.FromHours(2);

        [Fact]
        public void CustomerCanCancelBeforeTheDeadline()
        {
            Booking booking = CreateBooking();

            booking.Cancel(_visitStart - _deadline, _deadline);

            Assert.Equal(BookingStatus.Cancelled, booking.Status);
        }

        [Fact]
        public void CustomerCanNotCancelAfterTheDeadline()
        {
            Booking booking = CreateBooking();

            Assert.Throws<BusinessRuleException>(
                () => booking.Cancel(_visitStart - _deadline + TimeSpan.FromMinutes(1), _deadline));
            Assert.Equal(BookingStatus.Confirmed, booking.Status);
        }

        [Fact]
        public void CancellationWithoutDeadlineIsAlwaysAllowed()
        {
            Booking booking = CreateBooking();

            booking.Cancel(_visitStart, null);

            Assert.Equal(BookingStatus.Cancelled, booking.Status);
        }

        [Fact]
        public void CancelledBookingCanNotBeMoved()
        {
            Booking booking = CreateBooking();
            booking.Cancel(_visitStart, null);
            var newSlot = new TimeRange(_visitStart.AddDays(1), _visitStart.AddDays(1).AddHours(1));

            Assert.Throws<BusinessRuleException>(() => booking.Reschedule(newSlot, _visitStart.AddDays(-1), null));
        }

        [Fact]
        public void VisitCanNotBeCompletedBeforeItStarts()
        {
            Booking booking = CreateBooking();

            Assert.Throws<BusinessRuleException>(() => booking.Complete(_visitStart.AddMinutes(-1)));
        }

        [Fact]
        public void SpecialistMustProvideTheService()
        {
            Guid organizationId = Guid.NewGuid();
            var cardiologist = new Specialist(organizationId, Guid.NewGuid(), new LocalizedText("Cardiologist", null), null);
            var dentistService = new ServiceOffering(organizationId, Guid.NewGuid(), new LocalizedText("Cleaning", null), null, 60, 100m);

            Assert.Throws<BusinessRuleException>(() => CreateBooking(cardiologist, dentistService));
        }

        private static Booking CreateBooking()
        {
            Guid organizationId = Guid.NewGuid();
            Guid specializationId = Guid.NewGuid();
            var specialist = new Specialist(organizationId, specializationId, new LocalizedText("Barber", null), null);
            var service = new ServiceOffering(organizationId, specializationId, new LocalizedText("Haircut", null), null, 60, 100m);

            return CreateBooking(specialist, service);
        }

        private static Booking CreateBooking(Specialist specialist, ServiceOffering service)
        {
            var slot = new TimeRange(_visitStart, _visitStart.AddHours(1));

            return new Booking(Guid.NewGuid(), specialist, service, slot, null, _visitStart.AddDays(-7));
        }
    }
}
