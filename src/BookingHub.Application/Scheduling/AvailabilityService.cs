using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BookingHub.Application.Common;
using BookingHub.Domain.Entities;
using BookingHub.Domain.Enums;
using BookingHub.Domain.Exceptions;
using BookingHub.Domain.Scheduling;
using Microsoft.EntityFrameworkCore;

namespace BookingHub.Application.Scheduling
{
    public sealed class AvailabilityService : IAvailabilityService
    {
        private readonly IBookingDbContext _dbContext;
        private readonly TimeProvider _timeProvider;

        public AvailabilityService(IBookingDbContext dbContext, TimeProvider timeProvider)
        {
            _dbContext = dbContext;
            _timeProvider = timeProvider;
        }

        public async Task<IReadOnlyList<SlotResponse>> GetAvailableSlotsAsync(
            Guid specialistId,
            Guid serviceId,
            DateOnly date,
            CancellationToken cancellationToken)
        {
            Specialist specialist = await _dbContext.Specialists
                .AsNoTracking()
                .Include(candidate => candidate.Organization)
                .ThenInclude(organization => organization.Category)
                .SingleOrDefaultAsync(candidate => candidate.Id == specialistId, cancellationToken)
                ?? throw new NotFoundException(nameof(Specialist), specialistId);

            ServiceOffering service = await _dbContext.Services
                .AsNoTracking()
                .SingleOrDefaultAsync(candidate => candidate.Id == serviceId, cancellationToken)
                ?? throw new NotFoundException(nameof(ServiceOffering), serviceId);

            if (!specialist.CanProvide(service))
            {
                throw new BusinessRuleException("The specialist does not provide this service.");
            }

            var available = new List<SlotResponse>();
            TimeZoneInfo timeZone = specialist.Organization.GetTimeZone();
            TimeRange bookingWindow = GetBookingWindow(specialist.Organization.Category);
            List<TimeRange> slots = BuildSlots(specialist, service, date);

            if (slots.Count == 0)
            {
                return available;
            }

            var wholeDay = new TimeRange(slots[0].Start, slots[^1].End);
            TimeRange[] busy = await GetBusyRangesAsync(specialist.Id, wholeDay, null, cancellationToken);

            for (int i = 0; i < slots.Count; i++)
            {
                if (IsInsideWindow(slots[i], bookingWindow) && !slots[i].OverlapsAny(busy))
                {
                    available.Add(new SlotResponse
                    {
                        StartsAt = TimeZoneInfo.ConvertTime(slots[i].Start, timeZone),
                        EndsAt = TimeZoneInfo.ConvertTime(slots[i].End, timeZone)
                    });
                }
            }

            return available;
        }

        public async Task<TimeRange> GetSlotForBookingAsync(
            Specialist specialist,
            ServiceOffering service,
            DateTimeOffset startsAt,
            Guid? ignoredBookingId,
            CancellationToken cancellationToken)
        {
            DateTimeOffset localStart = TimeZoneInfo.ConvertTime(startsAt, specialist.Organization.GetTimeZone());
            List<TimeRange> slots = BuildSlots(specialist, service, DateOnly.FromDateTime(localStart.DateTime));
            int index = slots.FindIndex(slot => slot.Start == startsAt);

            if (index < 0)
            {
                throw new BusinessRuleException("The requested time is not in the schedule of the specialist.");
            }

            TimeRange requested = slots[index];

            if (!IsInsideWindow(requested, GetBookingWindow(specialist.Organization.Category)))
            {
                throw new BusinessRuleException("The requested time is too soon or too far in the future.");
            }

            TimeRange[] busy = await GetBusyRangesAsync(specialist.Id, requested, ignoredBookingId, cancellationToken);

            if (busy.Length > 0)
            {
                throw new ConflictException("The requested time is already taken.");
            }

            return requested;
        }

        private static List<TimeRange> BuildSlots(Specialist specialist, ServiceOffering service, DateOnly date)
        {
            return SlotCalculator.BuildSlots(
                date,
                specialist.WorkingHours,
                service.DurationMinutes,
                specialist.Organization.Category.SlotStepMinutes,
                specialist.Organization.GetTimeZone());
        }

        private static bool IsInsideWindow(TimeRange slot, TimeRange window)
        {
            return slot.Start >= window.Start && slot.Start <= window.End;
        }

        private TimeRange GetBookingWindow(ServiceCategory category)
        {
            DateTimeOffset now = _timeProvider.GetUtcNow();
            DateTimeOffset earliestStart = now.AddMinutes(category.MinLeadTimeMinutes);

            return new TimeRange(earliestStart, earliestStart.AddDays(category.MaxAdvanceDays));
        }

        private async Task<TimeRange[]> GetBusyRangesAsync(
            Guid specialistId,
            TimeRange period,
            Guid? ignoredBookingId,
            CancellationToken cancellationToken)
        {
            return await _dbContext.Bookings
                .AsNoTracking()
                .Where(booking => booking.SpecialistId == specialistId && booking.Status != BookingStatus.Cancelled)
                .Where(booking => booking.StartsAt < period.End && booking.EndsAt > period.Start)
                .Where(booking => ignoredBookingId == null || booking.Id != ignoredBookingId)
                .Select(booking => new TimeRange(booking.StartsAt, booking.EndsAt))
                .ToArrayAsync(cancellationToken);
        }
    }
}
