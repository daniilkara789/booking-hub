using FluentValidation;

namespace BookingHub.Application.Catalog
{
    public sealed class CreateSpecialistRequestValidator : AbstractValidator<CreateSpecialistRequest>
    {
        public CreateSpecialistRequestValidator()
        {
            RuleFor(request => request.SpecializationId).NotEmpty();
            RuleFor(request => request.FullName).NotEmpty().MaximumLength(200);
            RuleFor(request => request.Bio).MaximumLength(1000);
        }
    }
}
