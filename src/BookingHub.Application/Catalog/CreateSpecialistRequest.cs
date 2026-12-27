using System;

namespace BookingHub.Application.Catalog
{
    public sealed record CreateSpecialistRequest
    {
        public Guid SpecializationId { get; init; }
        public string FullName { get; init; } = string.Empty;
        public string? Bio { get; init; }
    }
}
