using System;

namespace BookingHub.Application.Catalog
{
    public sealed record SpecialistResponse
    {
        public required Guid Id { get; init; }
        public required string FullName { get; init; }
        public required string? Bio { get; init; }
        public required string SpecializationCode { get; init; }
        public required string SpecializationName { get; init; }
    }
}
