using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BookingHub.Application.Common;
using BookingHub.Application.Scheduling;
using BookingHub.Contracts.Bookings;
using BookingHub.Contracts.Common;
using BookingHub.Domain.Entities;
using BookingHub.Domain.Exceptions;
using BookingHub.Domain.Scheduling;
using Microsoft.EntityFrameworkCore;

namespace BookingHub.Application.Bookings
{
    public sealed class BookingService : IBookingService
    {
        private readonly IBookingDbContext _dbContext;
        private readonly IAvailabilityService _availabilityService;
        private readonly ICurrentUser _currentUser;
        private readonly TimeProvider _timeProvider;

        public BookingService(
            IBookingDbContext dbContext,
            IAvailabilityService availabilityService,
            ICurrentUser currentUser,
            TimeProvider timeProvider)
        {
            _dbContext = dbContext;
            _availabilityService = availabilityService;
            _currentUser = currentUser;
            _timeProvider = timeProvider;
        }

        public async Task<BookingResponse> CreateAsync(CreateBookingRequest request, CancellationToken cancellationToken)
        {
            Specialist specialist = await _dbContext.Specialists
                .Include(candidate => candidate.Organization)
                .ThenInclude(organization => organization.Category)
                .SingleOrDefaultAsync(candidate => candidate.Id == request.SpecialistId, cancellationToken)
                ?? throw new NotFoundException(ErrorCode.SpecialistNotFound, request.SpecialistId);

            ServiceOffering service = await _dbContext.Services
                .SingleOrDefaultAsync(candidate => candidate.Id == request.ServiceId, cancellationToken)
                ?? throw new NotFoundException(ErrorCode.ServiceNotFound, request.ServiceId);

            TimeRange slot = await _availabilityService.GetSlotForBookingAsync(
                specialist,
                service,
                request.StartsAt,
                null,
                cancellationToken);

            var booking = new Booking(
                _currentUser.Id,
                specialist,
                service,
                slot,
                request.Comment,
                _timeProvider.GetUtcNow());

            _dbContext.Bookings.Add(booking);

            // two simultaneous requests can both pass the check above,
            // the exclusion constraint of the database lets only one of them in
            await _dbContext.SaveChangesAsync(cancellationToken);

            return await GetAsync(booking.Id, cancellationToken);
        }

        public async Task<BookingResponse> GetAsync(Guid bookingId, CancellationToken cancellationToken)
        {
            return (await FindAsync(bookingId, cancellationToken)).ToResponse();
        }

        public async Task<PagedResponse<BookingResponse>> GetListAsync(
            BookingListRequest request,
            CancellationToken cancellationToken)
        {
            IQueryable<Booking> query = GetVisibleBookings().AsNoTracking();

            if (request.OrganizationId.HasValue)
            {
                query = query.Where(booking => booking.Specialist.OrganizationId == request.OrganizationId.Value);
            }

            if (request.Status.HasValue)
            {
                query = query.Where(booking => booking.Status == request.Status.Value);
            }

            int totalCount = await query.CountAsync(cancellationToken);
            List<Booking> bookings = await query
                .OrderByDescending(booking => booking.StartsAt)
                .ThenBy(booking => booking.Id)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            return new PagedResponse<BookingResponse>
            {
                Items = bookings.ConvertAll(booking => booking.ToResponse()),
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<BookingResponse> RescheduleAsync(
            Guid bookingId,
            RescheduleBookingRequest request,
            CancellationToken cancellationToken)
        {
            Booking booking = await FindAsync(bookingId, cancellationToken);
            TimeRange slot = await _availabilityService.GetSlotForBookingAsync(
                booking.Specialist,
                booking.Service,
                request.StartsAt,
                booking.Id,
                cancellationToken);

            booking.Reschedule(slot, _timeProvider.GetUtcNow(), GetChangeDeadline(booking));
            await _dbContext.SaveChangesAsync(cancellationToken);

            return booking.ToResponse();
        }

        public async Task<BookingResponse> CancelAsync(Guid bookingId, CancellationToken cancellationToken)
        {
            Booking booking = await FindAsync(bookingId, cancellationToken);
            booking.Cancel(_timeProvider.GetUtcNow(), GetChangeDeadline(booking));
            await _dbContext.SaveChangesAsync(cancellationToken);

            return booking.ToResponse();
        }

        public async Task<BookingResponse> CompleteAsync(Guid bookingId, CancellationToken cancellationToken)
        {
            Booking booking = await FindAsync(bookingId, cancellationToken);
            booking.Complete(_timeProvider.GetUtcNow());
            await _dbContext.SaveChangesAsync(cancellationToken);

            return booking.ToResponse();
        }

        /// <summary>
        /// The deadline limits customers only, an administrator can change a booking at any time
        /// </summary>
        /// <param name="booking">Booking loaded with the category</param>
        private TimeSpan? GetChangeDeadline(Booking booking)
        {
            if (_currentUser.IsAdministrator)
            {
                return null;
            }

            return TimeSpan.FromMinutes(booking.Specialist.Organization.Category.ChangeDeadlineMinutes);
        }

        // a foreign booking looks like a missing one, so its existence is not disclosed
        private async Task<Booking> FindAsync(Guid bookingId, CancellationToken cancellationToken)
        {
            return await GetVisibleBookings()
                .SingleOrDefaultAsync(booking => booking.Id == bookingId, cancellationToken)
                ?? throw new NotFoundException(ErrorCode.BookingNotFound, bookingId);
        }

        private IQueryable<Booking> GetVisibleBookings()
        {
            IQueryable<Booking> query = _dbContext.Bookings
                .Include(booking => booking.Customer)
                .Include(booking => booking.Service)
                .Include(booking => booking.Specialist)
                .ThenInclude(specialist => specialist.Organization)
                .ThenInclude(organization => organization.Category);

            if (_currentUser.IsAdministrator)
            {
                return query;
            }

            Guid customerId = _currentUser.Id;

            return query.Where(booking => booking.CustomerId == customerId);
        }
    }
}
