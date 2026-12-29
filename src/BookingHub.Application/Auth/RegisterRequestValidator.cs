using BookingHub.Contracts.Auth;
using FluentValidation;

namespace BookingHub.Application.Auth
{
    public sealed class RegisterRequestValidator : AbstractValidator<RegisterRequest>
    {
        public RegisterRequestValidator()
        {
            RuleFor(request => request.Email).NotEmpty().EmailAddress().MaximumLength(256);
            RuleFor(request => request.Password).NotEmpty().MinimumLength(8).MaximumLength(128);
            RuleFor(request => request.FullName).NotEmpty().MaximumLength(200);
            RuleFor(request => request.Phone).Matches(@"^\+?[0-9]{10,15}$").When(request => request.Phone is not null);
        }
    }
}
