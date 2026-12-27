using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace BookingHub.Infrastructure.Auth
{
    public sealed class JwtOptions
    {
        public const string SECTION_NAME = "Jwt";
        public const int MIN_KEY_BYTES = 32;

        public string Issuer { get; set; } = "booking-hub";
        public string Audience { get; set; } = "booking-hub";
        public string SigningKey { get; set; } = string.Empty;
        public int LifetimeMinutes { get; set; } = 60;

        public SymmetricSecurityKey GetSecurityKey()
        {
            return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SigningKey));
        }
    }
}
