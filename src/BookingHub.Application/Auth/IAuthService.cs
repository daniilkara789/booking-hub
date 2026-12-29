using System.Threading;
using System.Threading.Tasks;
using BookingHub.Contracts.Auth;

namespace BookingHub.Application.Auth
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken);
        Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    }
}
