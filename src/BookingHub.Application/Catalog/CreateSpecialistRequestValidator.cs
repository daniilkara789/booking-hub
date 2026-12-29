using BookingHub.Application.Localization;
using BookingHub.Contracts.Catalog;
using FluentValidation;

namespace BookingHub.Application.Catalog
{
    public sealed class CreateSpecialistRequestValidator : AbstractValidator<CreateSpecialistRequest>
    {
        public CreateSpecialistRequestValidator()
        {
            RuleFor(request => request.SpecializationId).NotEmpty();
            RuleFor(request => request.FullName).NotNull().SetValidator(new LocalizedTextValidator(200));
            RuleFor(request => request.Bio!)
                .SetValidator(new LocalizedTextValidator(1000))
                .When(request => request.Bio is not null);
        }
    }
}
