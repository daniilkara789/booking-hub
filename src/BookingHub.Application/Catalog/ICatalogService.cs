using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BookingHub.Contracts.Catalog;

namespace BookingHub.Application.Catalog
{
    public interface ICatalogService
    {
        Task<IReadOnlyList<CategoryResponse>> GetCategoriesAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<OrganizationResponse>> GetOrganizationsAsync(string? categoryCode, CancellationToken cancellationToken);
        Task<IReadOnlyList<ServiceResponse>> GetServicesAsync(Guid organizationId, string? specializationCode, CancellationToken cancellationToken);
        Task<IReadOnlyList<SpecialistResponse>> GetSpecialistsAsync(Guid organizationId, string? specializationCode, CancellationToken cancellationToken);
    }
}
