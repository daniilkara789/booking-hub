using System;
using System.Threading;
using System.Threading.Tasks;
using BookingHub.Application.Bookings;
using BookingHub.Contracts.Bookings;
using BookingHub.Contracts.Common;
using BookingHub.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookingHub.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/bookings")]
    public sealed class BookingsController : ControllerBase
    {
        private const string GET_BOOKING_ROUTE = "GetBooking";

        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpPost]
        [ProducesResponseType<BookingResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
        public async Task<ActionResult<BookingResponse>> CreateAsync(
            CreateBookingRequest request,
            CancellationToken cancellationToken)
        {
            BookingResponse booking = await _bookingService.CreateAsync(request, cancellationToken);

            return CreatedAtRoute(GET_BOOKING_ROUTE, new { bookingId = booking.Id }, booking);
        }

        [HttpGet("{bookingId:guid}", Name = GET_BOOKING_ROUTE)]
        public async Task<ActionResult<BookingResponse>> GetAsync(Guid bookingId, CancellationToken cancellationToken)
        {
            return Ok(await _bookingService.GetAsync(bookingId, cancellationToken));
        }

        /// <summary>
        /// Returns own bookings to a customer and all the bookings to an administrator
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<PagedResponse<BookingResponse>>> GetListAsync(
            [FromQuery] BookingListRequest request,
            CancellationToken cancellationToken)
        {
            return Ok(await _bookingService.GetListAsync(request, cancellationToken));
        }

        [HttpPost("{bookingId:guid}/reschedule")]
        public async Task<ActionResult<BookingResponse>> RescheduleAsync(
            Guid bookingId,
            RescheduleBookingRequest request,
            CancellationToken cancellationToken)
        {
            return Ok(await _bookingService.RescheduleAsync(bookingId, request, cancellationToken));
        }

        [HttpPost("{bookingId:guid}/cancel")]
        public async Task<ActionResult<BookingResponse>> CancelAsync(Guid bookingId, CancellationToken cancellationToken)
        {
            return Ok(await _bookingService.CancelAsync(bookingId, cancellationToken));
        }

        [HttpPost("{bookingId:guid}/complete")]
        [Authorize(Roles = nameof(UserRole.Administrator))]
        public async Task<ActionResult<BookingResponse>> CompleteAsync(Guid bookingId, CancellationToken cancellationToken)
        {
            return Ok(await _bookingService.CompleteAsync(bookingId, cancellationToken));
        }
    }
}
