using BookingHub.Application.Auth;
using BookingHub.Application.Bookings;
using BookingHub.Application.Catalog;
using BookingHub.Application.Scheduling;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BookingHub.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ICatalogService, CatalogService>();
            services.AddScoped<ICatalogAdminService, CatalogAdminService>();
            services.AddScoped<IAvailabilityService, AvailabilityService>();
            services.AddScoped<IBookingService, BookingService>();

            return services;
        }
    }
}
