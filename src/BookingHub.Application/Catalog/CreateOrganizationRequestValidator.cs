using System;
using BookingHub.Application.Localization;
using BookingHub.Contracts.Catalog;
using FluentValidation;

namespace BookingHub.Application.Catalog
{
    public sealed class CreateOrganizationRequestValidator : AbstractValidator<CreateOrganizationRequest>
    {
        public CreateOrganizationRequestValidator()
        {
            RuleFor(request => request.CategoryId).NotEmpty();
            RuleFor(request => request.Name).NotNull().SetValidator(new LocalizedTextValidator(200));
            RuleFor(request => request.Address).NotNull().SetValidator(new LocalizedTextValidator(500));
            RuleFor(request => request.CurrencyCode).NotEmpty().Matches("^[A-Z]{3}$");
            RuleFor(request => request.TimeZoneId)
                .NotEmpty()
                .MaximumLength(100)
                .Must(timeZoneId => TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId, out TimeZoneInfo? _))
                .WithMessage(_ => Messages.Get(Messages.UNKNOWN_TIME_ZONE));
        }
    }
}
