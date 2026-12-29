using BookingHub.Application.Localization;
using BookingHub.Contracts.Catalog;
using FluentValidation;

namespace BookingHub.Application.Catalog
{
    public sealed class CreateSpecializationRequestValidator : AbstractValidator<CreateSpecializationRequest>
    {
        public CreateSpecializationRequestValidator()
        {
            RuleFor(request => request.Code).NotEmpty().MaximumLength(50).Matches("^[a-z0-9-]+$");
            RuleFor(request => request.Name).NotNull().SetValidator(new LocalizedTextValidator(200));
        }
    }
}
