using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BookingHub.Contracts.Scheduling;
using BookingHub.Domain.Entities;
using BookingHub.Domain.Scheduling;

namespace BookingHub.Application.Scheduling
{
    public interface IAvailabilityService
    {
        Task<IReadOnlyList<SlotResponse>> GetAvailableSlotsAsync(
            Guid specialistId,
            Guid serviceId,
            DateOnly date,
            CancellationToken cancellationToken);

        /// <summary>
        /// Checks that the visit can start at the requested time and returns the whole slot
        /// </summary>
        /// <param name="specialist">Specialist loaded with the organization and its category</param>
        /// <param name="service">Service which is being booked</param>
        /// <param name="startsAt">Requested start of the visit</param>
        /// <param name="ignoredBookingId">Booking which does not occupy time because it is being moved</param>
        /// <param name="cancellationToken">Cancellation token</param>
        Task<TimeRange> GetSlotForBookingAsync(
            Specialist specialist,
            ServiceOffering service,
            DateTimeOffset startsAt,
            Guid? ignoredBookingId,
            CancellationToken cancellationToken);
    }
}
