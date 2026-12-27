using System;
using System.Threading;
using System.Threading.Tasks;

namespace BookingHub.Application.Catalog
{
    /// <summary>
    /// Filling of the catalog. Create methods return the identifier of the new record
    /// </summary>
    public interface ICatalogAdminService
    {
        Task<Guid> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken cancellationToken);
        Task<Guid> CreateSpecializationAsync(Guid categoryId, CreateSpecializationRequest request, CancellationToken cancellationToken);
        Task<Guid> CreateOrganizationAsync(CreateOrganizationRequest request, CancellationToken cancellationToken);
        Task<Guid> CreateServiceAsync(Guid organizationId, CreateServiceRequest request, CancellationToken cancellationToken);
        Task<Guid> CreateSpecialistAsync(Guid organizationId, CreateSpecialistRequest request, CancellationToken cancellationToken);
        Task SetWorkingHoursAsync(Guid specialistId, SetWorkingHoursRequest request, CancellationToken cancellationToken);
    }
}
