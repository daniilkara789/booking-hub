using System;
using BookingHub.Domain.Enums;
using BookingHub.Domain.Exceptions;
using BookingHub.Domain.Scheduling;

namespace BookingHub.Domain.Entities
{
    public class Booking
    {
        public Guid Id { get; private set; }
        public Guid CustomerId { get; private set; }
        public User Customer { get; private set; } = null!;
        public Guid SpecialistId { get; private set; }
        public Specialist Specialist { get; private set; } = null!;
        public Guid ServiceId { get; private set; }
        public ServiceOffering Service { get; private set; } = null!;
        public DateTimeOffset StartsAt { get; private set; }
        public DateTimeOffset EndsAt { get; private set; }

        /// <summary>
        /// Price at the moment of booking, later changes of the price list do not affect it
        /// </summary>
        public decimal Price { get; private set; }

        public string? Comment { get; private set; }
        public BookingStatus Status { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }

        private Booking()
        {
        }

        public Booking(
            Guid customerId,
            Specialist specialist,
            ServiceOffering service,
            TimeRange slot,
            string? comment,
            DateTimeOffset now)
        {
            if (!specialist.CanProvide(service))
            {
                throw new BusinessRuleException(ErrorCode.ServiceNotProvided);
            }

            Id = Guid.CreateVersion7();
            CustomerId = customerId;
            SpecialistId = specialist.Id;
            ServiceId = service.Id;
            Price = service.Price;
            StartsAt = slot.Start;
            EndsAt = slot.End;
            Comment = comment;
            Status = BookingStatus.Confirmed;
            CreatedAt = now;
        }

        /// <summary>
        /// Cancels the booking and releases the slot
        /// </summary>
        /// <param name="now">Current time</param>
        /// <param name="changeDeadline">Minimal time before the visit, null when there is no limit</param>
        public void Cancel(DateTimeOffset now, TimeSpan? changeDeadline)
        {
            EnsureCanBeChanged(now, changeDeadline);
            Status = BookingStatus.Cancelled;
        }

        /// <summary>
        /// Moves the booking to another slot of the same specialist
        /// </summary>
        /// <param name="slot">New time of the visit</param>
        /// <param name="now">Current time</param>
        /// <param name="changeDeadline">Minimal time before the visit, null when there is no limit</param>
        public void Reschedule(TimeRange slot, DateTimeOffset now, TimeSpan? changeDeadline)
        {
            EnsureCanBeChanged(now, changeDeadline);
            StartsAt = slot.Start;
            EndsAt = slot.End;
        }

        public void Complete(DateTimeOffset now)
        {
            EnsureConfirmed();

            if (now < StartsAt)
            {
                throw new BusinessRuleException(ErrorCode.VisitNotStarted);
            }

            Status = BookingStatus.Completed;
        }

        private void EnsureCanBeChanged(DateTimeOffset now, TimeSpan? changeDeadline)
        {
            EnsureConfirmed();

            if (changeDeadline.HasValue && StartsAt - now < changeDeadline.Value)
            {
                throw new BusinessRuleException(ErrorCode.ChangeDeadlinePassed, changeDeadline.Value.TotalMinutes);
            }
        }

        private void EnsureConfirmed()
        {
            if (Status == BookingStatus.Completed)
            {
                throw new BusinessRuleException(ErrorCode.BookingAlreadyCompleted);
            }

            if (Status == BookingStatus.Cancelled)
            {
                throw new BusinessRuleException(ErrorCode.BookingAlreadyCancelled);
            }
        }
    }
}
