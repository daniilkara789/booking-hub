using System;

namespace BookingHub.Application.Catalog
{
    public sealed record CreateServiceRequest
    {
        public Guid SpecializationId { get; init; }
        public string Name { get; init; } = string.Empty;
        public string? Description { get; init; }
        public int DurationMinutes { get; init; }
        public decimal Price { get; init; }
    }
}
