using System;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BookingHub.Api.Auth
{
    public static class RateLimiterExtensions
    {
        public const string AUTH_POLICY = "auth";

        private const string PERMITS_KEY = "AuthRateLimit:PermitsPerMinute";
        private const int DEFAULT_PERMITS = 10;

        /// <summary>
        /// Limits login and registration attempts from one address to slow down password guessing
        /// </summary>
        /// <param name="services">Service collection</param>
        /// <param name="configuration">Application configuration</param>
        public static IServiceCollection AddAuthRateLimiter(this IServiceCollection services, IConfiguration configuration)
        {
            int permits = configuration.GetValue(PERMITS_KEY, DEFAULT_PERMITS);

            return services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.AddPolicy(AUTH_POLICY, context => RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? string.Empty,
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = permits,
                        Window = TimeSpan.FromMinutes(1)
                    }));
            });
        }
    }
}
