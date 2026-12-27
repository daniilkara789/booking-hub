using FluentValidation;

namespace BookingHub.Application.Catalog
{
    public sealed class CreateServiceRequestValidator : AbstractValidator<CreateServiceRequest>
    {
        public CreateServiceRequestValidator()
        {
            RuleFor(request => request.SpecializationId).NotEmpty();
            RuleFor(request => request.Name).NotEmpty().MaximumLength(200);
            RuleFor(request => request.Description).MaximumLength(1000);
            RuleFor(request => request.DurationMinutes).InclusiveBetween(5, 720);
            RuleFor(request => request.Price).GreaterThanOrEqualTo(0).PrecisionScale(10, 2, true);
        }
    }
}
