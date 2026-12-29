using System;
using BookingHub.Contracts.Localization;

namespace BookingHub.Contracts.Catalog
{
    public sealed record CreateSpecialistRequest
    {
        public Guid SpecializationId { get; init; }
        public LocalizedTextDto FullName { get; init; } = new LocalizedTextDto();
        public LocalizedTextDto? Bio { get; init; }
    }
}
