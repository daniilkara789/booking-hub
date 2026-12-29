using BookingHub.Contracts.Bookings;
using FluentValidation;

namespace BookingHub.Application.Bookings
{
    public sealed class CreateBookingRequestValidator : AbstractValidator<CreateBookingRequest>
    {
        public CreateBookingRequestValidator()
        {
            RuleFor(request => request.SpecialistId).NotEmpty();
            RuleFor(request => request.ServiceId).NotEmpty();
            RuleFor(request => request.StartsAt).NotEmpty();
            RuleFor(request => request.Comment).MaximumLength(1000);
        }
    }
}
