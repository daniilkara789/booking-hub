using System;
using BookingHub.Application.Localization;

namespace BookingHub.Application.Catalog
{
    public sealed record CreateServiceRequest
    {
        public Guid SpecializationId { get; init; }
        public LocalizedTextDto Name { get; init; } = new LocalizedTextDto();
        public LocalizedTextDto? Description { get; init; }
        public int DurationMinutes { get; init; }
        public decimal Price { get; init; }
    }
}
