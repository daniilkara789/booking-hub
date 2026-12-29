using BookingHub.Application.Localization;
using BookingHub.Contracts.Catalog;
using FluentValidation;

namespace BookingHub.Application.Catalog
{
    public sealed class CreateCategoryRequestValidator : AbstractValidator<CreateCategoryRequest>
    {
        private const int MINUTES_IN_MONTH = 30 * 24 * 60;

        public CreateCategoryRequestValidator()
        {
            RuleFor(request => request.Code).NotEmpty().MaximumLength(50).Matches("^[a-z0-9-]+$");
            RuleFor(request => request.Name).NotNull().SetValidator(new LocalizedTextValidator(200));
            RuleFor(request => request.SlotStepMinutes).InclusiveBetween(5, 240);
            RuleFor(request => request.MinLeadTimeMinutes).InclusiveBetween(0, MINUTES_IN_MONTH);
            RuleFor(request => request.ChangeDeadlineMinutes).InclusiveBetween(0, MINUTES_IN_MONTH);
            RuleFor(request => request.MaxAdvanceDays).InclusiveBetween(1, 365);
        }
    }
}
