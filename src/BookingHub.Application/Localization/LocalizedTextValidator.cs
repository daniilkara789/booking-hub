using BookingHub.Contracts.Localization;
using FluentValidation;

namespace BookingHub.Application.Localization
{
    // internal, so that the assembly scanning does not register it: the length is specified by the parent validator
    internal sealed class LocalizedTextValidator : AbstractValidator<LocalizedTextDto>
    {
        public LocalizedTextValidator(int maxLength)
        {
            RuleFor(text => text.Ru).NotEmpty().MaximumLength(maxLength);
            RuleFor(text => text.En).MaximumLength(maxLength);
        }
    }
}
