using System;

namespace BookingHub.Application.Catalog
{
    public sealed record ServiceResponse
    {
        public required Guid Id { get; init; }
        public required string Name { get; init; }
        public required string? Description { get; init; }
        public required string SpecializationCode { get; init; }
        public required int DurationMinutes { get; init; }
        public required decimal Price { get; init; }
        public required string CurrencyCode { get; init; }
    }
}
