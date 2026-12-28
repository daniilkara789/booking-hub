using BookingHub.Application.Localization;

namespace BookingHub.Infrastructure.Seeding
{
    public sealed record ServiceSeed
    {
        public required string Specialization { get; init; }
        public required LocalizedTextDto Name { get; init; }
        public LocalizedTextDto? Description { get; init; }
        public required int DurationMinutes { get; init; }
        public required decimal Price { get; init; }
    }
}
