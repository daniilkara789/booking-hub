using BookingHub.Contracts.Auth;
using BookingHub.Domain.Entities;

namespace BookingHub.Application.Auth
{
    public interface ITokenProvider
    {
        AuthResponse CreateToken(User user);
    }
}
