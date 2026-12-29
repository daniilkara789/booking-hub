using System.Threading;
using System.Threading.Tasks;
using BookingHub.Application.Common;
using BookingHub.Contracts.Auth;
using BookingHub.Domain.Entities;
using BookingHub.Domain.Enums;
using BookingHub.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace BookingHub.Application.Auth
{
    public sealed class AuthService : IAuthService
    {
        private readonly IBookingDbContext _dbContext;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenProvider _tokenProvider;

        public AuthService(IBookingDbContext dbContext, IPasswordHasher passwordHasher, ITokenProvider tokenProvider)
        {
            _dbContext = dbContext;
            _passwordHasher = passwordHasher;
            _tokenProvider = tokenProvider;
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
        {
            string email = User.NormalizeEmail(request.Email);

            if (await _dbContext.Users.AnyAsync(user => user.Email == email, cancellationToken))
            {
                throw new ConflictException(ErrorCode.EmailAlreadyRegistered);
            }

            var newUser = new User(
                email,
                _passwordHasher.Hash(request.Password),
                request.FullName,
                request.Phone,
                UserRole.Customer);

            _dbContext.Users.Add(newUser);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return _tokenProvider.CreateToken(newUser);
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
        {
            string email = User.NormalizeEmail(request.Email);
            User? user = await _dbContext.Users
                .AsNoTracking()
                .SingleOrDefaultAsync(candidate => candidate.Email == email, cancellationToken);

            if (user is null || !_passwordHasher.Verify(user.PasswordHash, request.Password))
            {
                throw new InvalidCredentialsException();
            }

            return _tokenProvider.CreateToken(user);
        }
    }
}
