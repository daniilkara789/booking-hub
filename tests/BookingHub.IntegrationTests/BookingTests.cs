using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using BookingHub.Application.Bookings;
using BookingHub.Application.Catalog;
using BookingHub.Application.Common;
using BookingHub.Application.Scheduling;
using BookingHub.Domain.Enums;
using Xunit;

namespace BookingHub.IntegrationTests
{
    public sealed class BookingTests : IClassFixture<ApiFactory>
    {
        private const string BOOKINGS_URL = "/api/bookings";

        private readonly ApiFactory _factory;

        public BookingTests(ApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task OnlyOneOfSimultaneousRequestsGetsTheSlotAsync()
        {
            const int CUSTOMER_COUNT = 10;
            var customers = new List<ApiClient>();

            for (int i = 0; i < CUSTOMER_COUNT; i++)
            {
                customers.Add(await ApiClient.CreateCustomerAsync(_factory));
            }

            (Guid specialistId, ServiceResponse service) = await customers[0].FindOfferAsync("barbershop", "barber");
            List<SlotResponse> slots = await customers[0].FindSlotsAsync(specialistId, service.Id);
            CreateBookingRequest request = CreateRequest(specialistId, service.Id, slots[0].StartsAt);

            HttpStatusCode[] statuses = await Task.WhenAll(
                customers.Select(customer => customer.PostStatusAsync(BOOKINGS_URL, request)));

            Assert.Single(statuses, status => status == HttpStatusCode.Created);
            Assert.Equal(CUSTOMER_COUNT - 1, statuses.Count(status => status == HttpStatusCode.Conflict));
        }

        [Fact]
        public async Task CancelledBookingReleasesTheSlotAsync()
        {
            ApiClient customer = await ApiClient.CreateCustomerAsync(_factory);
            (Guid specialistId, ServiceResponse service) = await customer.FindOfferAsync("private-clinic", "therapist");
            List<SlotResponse> slots = await customer.FindSlotsAsync(specialistId, service.Id);
            DateTimeOffset startsAt = slots[0].StartsAt;
            DateOnly date = DateOnly.FromDateTime(startsAt.DateTime);

            BookingResponse booking = await customer.BookAsync(specialistId, service.Id, startsAt);
            Assert.DoesNotContain(
                await customer.GetSlotsAsync(specialistId, service.Id, date),
                slot => slot.StartsAt == startsAt);

            BookingResponse cancelled = await customer.PostAsync<BookingResponse>(
                $"{BOOKINGS_URL}/{booking.Id}/cancel", null, HttpStatusCode.OK);
            Assert.Equal(BookingStatus.Cancelled, cancelled.Status);
            Assert.Contains(
                await customer.GetSlotsAsync(specialistId, service.Id, date),
                slot => slot.StartsAt == startsAt);

            await customer.BookAsync(specialistId, service.Id, startsAt);
        }

        [Fact]
        public async Task BookingCanBeMovedToTheOverlappingSlotAsync()
        {
            ApiClient customer = await ApiClient.CreateCustomerAsync(_factory);
            (Guid specialistId, ServiceResponse service) = await customer.FindOfferAsync("private-clinic", "cardiologist");
            List<SlotResponse> slots = await customer.FindSlotsAsync(specialistId, service.Id);
            BookingResponse booking = await customer.BookAsync(specialistId, service.Id, slots[0].StartsAt);

            // the step is shorter than the visit, so the new time overlaps the old one
            Assert.True(slots[1].StartsAt < booking.EndsAt);

            BookingResponse moved = await customer.PostAsync<BookingResponse>(
                $"{BOOKINGS_URL}/{booking.Id}/reschedule",
                new RescheduleBookingRequest { StartsAt = slots[1].StartsAt },
                HttpStatusCode.OK);

            Assert.Equal(slots[1].StartsAt, moved.StartsAt);
        }

        [Fact]
        public async Task CustomerDoesNotSeeForeignBookingsAsync()
        {
            ApiClient owner = await ApiClient.CreateCustomerAsync(_factory);
            ApiClient stranger = await ApiClient.CreateCustomerAsync(_factory);
            ApiClient admin = await ApiClient.CreateAdministratorAsync(_factory);
            (Guid specialistId, ServiceResponse service) = await owner.FindOfferAsync("private-clinic", "dentist");
            List<SlotResponse> slots = await owner.FindSlotsAsync(specialistId, service.Id);
            BookingResponse booking = await owner.BookAsync(specialistId, service.Id, slots[0].StartsAt);
            string bookingUrl = $"{BOOKINGS_URL}/{booking.Id}";

            Assert.Equal(HttpStatusCode.NotFound, await stranger.GetStatusAsync(bookingUrl));
            Assert.Equal(HttpStatusCode.NotFound, await stranger.PostStatusAsync($"{bookingUrl}/cancel", null));
            Assert.Equal(HttpStatusCode.OK, await admin.GetStatusAsync(bookingUrl));

            PagedResponse<BookingResponse> strangerBookings =
                await stranger.GetAsync<PagedResponse<BookingResponse>>(BOOKINGS_URL);
            PagedResponse<BookingResponse> ownerBookings =
                await owner.GetAsync<PagedResponse<BookingResponse>>($"{BOOKINGS_URL}?status=Confirmed");
            Assert.Empty(strangerBookings.Items);
            Assert.Equal(booking.Id, Assert.Single(ownerBookings.Items).Id);
        }

        [Fact]
        public async Task InvalidRequestsAreRejectedAsync()
        {
            ApiClient anonymous = ApiClient.CreateAnonymous(_factory);
            ApiClient customer = await ApiClient.CreateCustomerAsync(_factory);
            (Guid specialistId, ServiceResponse service) = await customer.FindOfferAsync("barbershop", "colorist");
            (Guid _, ServiceResponse barberService) = await customer.FindOfferAsync("barbershop", "barber");
            List<SlotResponse> slots = await customer.FindSlotsAsync(specialistId, service.Id);
            DateTimeOffset startsAt = slots[^1].StartsAt;

            CreateBookingRequest valid = CreateRequest(specialistId, service.Id, startsAt);
            CreateBookingRequest offGrid = CreateRequest(specialistId, service.Id, startsAt.AddMinutes(7));
            CreateBookingRequest past = CreateRequest(specialistId, service.Id, startsAt.AddDays(-28));
            CreateBookingRequest foreignService = CreateRequest(specialistId, barberService.Id, startsAt);
            CreateBookingRequest unknownSpecialist = CreateRequest(Guid.NewGuid(), service.Id, startsAt);

            Assert.Equal(HttpStatusCode.Unauthorized, await anonymous.PostStatusAsync(BOOKINGS_URL, valid));
            Assert.Equal(HttpStatusCode.BadRequest, await customer.PostStatusAsync(BOOKINGS_URL, new CreateBookingRequest()));
            Assert.Equal(HttpStatusCode.UnprocessableEntity, await customer.PostStatusAsync(BOOKINGS_URL, offGrid));
            Assert.Equal(HttpStatusCode.UnprocessableEntity, await customer.PostStatusAsync(BOOKINGS_URL, past));
            Assert.Equal(HttpStatusCode.UnprocessableEntity, await customer.PostStatusAsync(BOOKINGS_URL, foreignService));
            Assert.Equal(HttpStatusCode.NotFound, await customer.PostStatusAsync(BOOKINGS_URL, unknownSpecialist));
        }

        private static CreateBookingRequest CreateRequest(Guid specialistId, Guid serviceId, DateTimeOffset startsAt)
        {
            return new CreateBookingRequest { SpecialistId = specialistId, ServiceId = serviceId, StartsAt = startsAt };
        }
    }
}
