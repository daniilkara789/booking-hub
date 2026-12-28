using System;
using BookingHub.Application.Localization;

namespace BookingHub.Application.Catalog
{
    public sealed record CreateSpecialistRequest
    {
        public Guid SpecializationId { get; init; }
        public LocalizedTextDto FullName { get; init; } = new LocalizedTextDto();
        public LocalizedTextDto? Bio { get; init; }
    }
}
