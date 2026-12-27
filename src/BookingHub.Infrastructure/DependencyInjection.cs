using System;
using System.Text;
using BookingHub.Application.Auth;
using BookingHub.Application.Common;
using BookingHub.Infrastructure.Auth;
using BookingHub.Infrastructure.Persistence;
using BookingHub.Infrastructure.Seeding;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace BookingHub.Infrastructure
{
    public static class DependencyInjection
    {
        private const string CONNECTION_STRING_NAME = "BookingDb";

        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<BookingDbContext>(
                options => options.UseNpgsql(configuration.GetConnectionString(CONNECTION_STRING_NAME)));
            services.AddScoped<IBookingDbContext>(provider => provider.GetRequiredService<BookingDbContext>());

            services.Configure<SeedOptions>(configuration.GetSection(SeedOptions.SECTION_NAME));
            services.AddScoped<DatabaseInitializer>();

            services.AddSingleton(TimeProvider.System);
            services.AddSingleton<IPasswordHasher, IdentityPasswordHasher>();
            services.AddSingleton<ITokenProvider, JwtTokenProvider>();
            services.AddJwtAuthentication(configuration);

            return services;
        }

        private static void AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<JwtOptions>()
                .Bind(configuration.GetSection(JwtOptions.SECTION_NAME))
                .Validate(
                    options => Encoding.UTF8.GetByteCount(options.SigningKey) >= JwtOptions.MIN_KEY_BYTES,
                    $"{JwtOptions.SECTION_NAME}:{nameof(JwtOptions.SigningKey)} must contain at least {JwtOptions.MIN_KEY_BYTES} bytes.")
                .ValidateOnStart();

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
            services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
                .Configure<IOptions<JwtOptions>>((bearerOptions, jwtOptions) =>
                {
                    bearerOptions.MapInboundClaims = false;
                    bearerOptions.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidIssuer = jwtOptions.Value.Issuer,
                        ValidAudience = jwtOptions.Value.Audience,
                        IssuerSigningKey = jwtOptions.Value.GetSecurityKey(),
                        NameClaimType = ClaimNames.USER_ID,
                        RoleClaimType = ClaimNames.ROLE,
                        ClockSkew = TimeSpan.FromSeconds(30)
                    };
                });
        }
    }
}
