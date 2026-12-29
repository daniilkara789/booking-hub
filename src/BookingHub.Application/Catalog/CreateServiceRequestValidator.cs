using BookingHub.Application.Localization;
using BookingHub.Contracts.Catalog;
using FluentValidation;

namespace BookingHub.Application.Catalog
{
    public sealed class CreateServiceRequestValidator : AbstractValidator<CreateServiceRequest>
    {
        public CreateServiceRequestValidator()
        {
            RuleFor(request => request.SpecializationId).NotEmpty();
            RuleFor(request => request.Name).NotNull().SetValidator(new LocalizedTextValidator(200));
            RuleFor(request => request.Description!)
                .SetValidator(new LocalizedTextValidator(1000))
                .When(request => request.Description is not null);
            RuleFor(request => request.DurationMinutes).InclusiveBetween(5, 720);
            RuleFor(request => request.Price).GreaterThanOrEqualTo(0).PrecisionScale(10, 2, true);
        }
    }
}
