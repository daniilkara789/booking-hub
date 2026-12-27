using System;
using FluentValidation;

namespace BookingHub.Application.Catalog
{
    public sealed class CreateOrganizationRequestValidator : AbstractValidator<CreateOrganizationRequest>
    {
        public CreateOrganizationRequestValidator()
        {
            RuleFor(request => request.CategoryId).NotEmpty();
            RuleFor(request => request.Name).NotEmpty().MaximumLength(200);
            RuleFor(request => request.Address).NotEmpty().MaximumLength(500);
            RuleFor(request => request.CurrencyCode).NotEmpty().Matches("^[A-Z]{3}$");
            RuleFor(request => request.TimeZoneId)
                .NotEmpty()
                .MaximumLength(100)
                .Must(timeZoneId => TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId, out TimeZoneInfo? _))
                .WithMessage("Unknown time zone.");
        }
    }
}
