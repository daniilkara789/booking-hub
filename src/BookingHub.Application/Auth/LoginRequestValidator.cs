using BookingHub.Contracts.Auth;
using FluentValidation;

namespace BookingHub.Application.Auth
{
    public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(request => request.Email).NotEmpty().MaximumLength(256);
            RuleFor(request => request.Password).NotEmpty().MaximumLength(128);
        }
    }
}
