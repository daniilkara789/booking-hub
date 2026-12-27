using System;

namespace BookingHub.Application.Catalog
{
    public sealed record SpecializationResponse
    {
        public required Guid Id { get; init; }
        public required string Code { get; init; }
        public required string Name { get; init; }
    }
}
