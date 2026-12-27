using BookingHub.Application.Auth;
using Microsoft.AspNetCore.Identity;

namespace BookingHub.Infrastructure.Auth
{
    /// <summary>
    /// PBKDF2 hashing from ASP.NET Core Identity
    /// </summary>
    public sealed class IdentityPasswordHasher : IPasswordHasher
    {
        private static readonly object _user = new object();

        private readonly PasswordHasher<object> _hasher = new PasswordHasher<object>();

        public string Hash(string password)
        {
            return _hasher.HashPassword(_user, password);
        }

        public bool Verify(string passwordHash, string password)
        {
            return _hasher.VerifyHashedPassword(_user, passwordHash, password) != PasswordVerificationResult.Failed;
        }
    }
}
