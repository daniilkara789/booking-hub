using System;
using System.Threading;
using System.Threading.Tasks;
using BookingHub.Contracts.Bookings;
using BookingHub.Contracts.Common;

namespace BookingHub.Application.Bookings
{
    public interface IBookingService
    {
        Task<BookingResponse> CreateAsync(CreateBookingRequest request, CancellationToken cancellationToken);
        Task<BookingResponse> GetAsync(Guid bookingId, CancellationToken cancellationToken);

        /// <summary>
        /// Returns bookings of the current user, an administrator sees bookings of all the users
        /// </summary>
        Task<PagedResponse<BookingResponse>> GetListAsync(BookingListRequest request, CancellationToken cancellationToken);

        Task<BookingResponse> RescheduleAsync(Guid bookingId, RescheduleBookingRequest request, CancellationToken cancellationToken);
        Task<BookingResponse> CancelAsync(Guid bookingId, CancellationToken cancellationToken);
        Task<BookingResponse> CompleteAsync(Guid bookingId, CancellationToken cancellationToken);
    }
}
