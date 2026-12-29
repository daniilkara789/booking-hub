using System.Collections.Generic;
using BookingHub.Contracts.Catalog;

namespace BookingHub.Infrastructure.Seeding
{
    public sealed record CategorySeed
    {
        public required CreateCategoryRequest Category { get; init; }
        public required IReadOnlyList<CreateSpecializationRequest> Specializations { get; init; }
        public required IReadOnlyList<OrganizationSeed> Organizations { get; init; }
    }
}
