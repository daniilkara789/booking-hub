using System;
using System.Collections.Generic;
using BookingHub.Application.Auth;
using BookingHub.Contracts.Auth;
using BookingHub.Domain.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace BookingHub.Infrastructure.Auth
{
    public sealed class JwtTokenProvider : ITokenProvider
    {
        private readonly JwtOptions _options;
        private readonly TimeProvider _timeProvider;

        public JwtTokenProvider(IOptions<JwtOptions> options, TimeProvider timeProvider)
        {
            _options = options.Value;
            _timeProvider = timeProvider;
        }

        public AuthResponse CreateToken(User user)
        {
            DateTimeOffset now = _timeProvider.GetUtcNow();
            DateTimeOffset expiresAt = now.AddMinutes(_options.LifetimeMinutes);

            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = _options.Issuer,
                Audience = _options.Audience,
                IssuedAt = now.UtcDateTime,
                NotBefore = now.UtcDateTime,
                Expires = expiresAt.UtcDateTime,
                SigningCredentials = new SigningCredentials(_options.GetSecurityKey(), SecurityAlgorithms.HmacSha256),
                Claims = new Dictionary<string, object>
                {
                    [ClaimNames.USER_ID] = user.Id.ToString(),
                    [ClaimNames.EMAIL] = user.Email,
                    [ClaimNames.ROLE] = user.Role.ToString()
                }
            };

            return new AuthResponse
            {
                AccessToken = new JsonWebTokenHandler().CreateToken(descriptor),
                ExpiresAt = expiresAt
            };
        }
    }
}
