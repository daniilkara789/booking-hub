using BookingHub.Contracts.Bookings;
using FluentValidation;

namespace BookingHub.Application.Bookings
{
    public sealed class RescheduleBookingRequestValidator : AbstractValidator<RescheduleBookingRequest>
    {
        public RescheduleBookingRequestValidator()
        {
            RuleFor(request => request.StartsAt).NotEmpty();
        }
    }
}
