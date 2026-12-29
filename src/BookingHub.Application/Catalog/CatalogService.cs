using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BookingHub.Application.Common;
using BookingHub.Application.Localization;
using BookingHub.Contracts.Catalog;
using BookingHub.Domain.Entities;
using BookingHub.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace BookingHub.Application.Catalog
{
    public sealed class CatalogService : ICatalogService
    {
        private readonly IBookingDbContext _dbContext;

        public CatalogService(IBookingDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyList<CategoryResponse>> GetCategoriesAsync(CancellationToken cancellationToken)
        {
            List<ServiceCategory> categories = await _dbContext.Categories
                .AsNoTracking()
                .Include(category => category.Specializations)
                .ToListAsync(cancellationToken);

            return categories
                .Select(category => new CategoryResponse
                {
                    Id = category.Id,
                    Code = category.Code,
                    Name = category.Name.Localize(),
                    SlotStepMinutes = category.SlotStepMinutes,
                    MinLeadTimeMinutes = category.MinLeadTimeMinutes,
                    ChangeDeadlineMinutes = category.ChangeDeadlineMinutes,
                    MaxAdvanceDays = category.MaxAdvanceDays,
                    Specializations = category.Specializations
                        .Select(specialization => new SpecializationResponse
                        {
                            Id = specialization.Id,
                            Code = specialization.Code,
                            Name = specialization.Name.Localize()
                        })
                        .OrderBy(specialization => specialization.Name, StringComparer.CurrentCulture)
                        .ToList()
                })
                .OrderBy(category => category.Name, StringComparer.CurrentCulture)
                .ToList();
        }

        public async Task<IReadOnlyList<OrganizationResponse>> GetOrganizationsAsync(
            string? categoryCode,
            CancellationToken cancellationToken)
        {
            List<Organization> organizations = await _dbContext.Organizations
                .AsNoTracking()
                .Include(organization => organization.Category)
                .Where(organization => categoryCode == null || organization.Category.Code == categoryCode)
                .ToListAsync(cancellationToken);

            return organizations
                .Select(organization => new OrganizationResponse
                {
                    Id = organization.Id,
                    CategoryCode = organization.Category.Code,
                    Name = organization.Name.Localize(),
                    Address = organization.Address.Localize(),
                    TimeZoneId = organization.TimeZoneId,
                    CurrencyCode = organization.CurrencyCode
                })
                .OrderBy(organization => organization.Name, StringComparer.CurrentCulture)
                .ToList();
        }

        public async Task<IReadOnlyList<ServiceResponse>> GetServicesAsync(
            Guid organizationId,
            string? specializationCode,
            CancellationToken cancellationToken)
        {
            await EnsureOrganizationExistsAsync(organizationId, cancellationToken);

            List<ServiceOffering> services = await _dbContext.Services
                .AsNoTracking()
                .Include(service => service.Organization)
                .Include(service => service.Specialization)
                .Where(service => service.OrganizationId == organizationId)
                .Where(service => specializationCode == null || service.Specialization.Code == specializationCode)
                .ToListAsync(cancellationToken);

            return services
                .Select(service => new ServiceResponse
                {
                    Id = service.Id,
                    Name = service.Name.Localize(),
                    Description = service.Description?.Localize(),
                    SpecializationCode = service.Specialization.Code,
                    DurationMinutes = service.DurationMinutes,
                    Price = service.Price,
                    CurrencyCode = service.Organization.CurrencyCode
                })
                .OrderBy(service => service.Name, StringComparer.CurrentCulture)
                .ToList();
        }

        public async Task<IReadOnlyList<SpecialistResponse>> GetSpecialistsAsync(
            Guid organizationId,
            string? specializationCode,
            CancellationToken cancellationToken)
        {
            await EnsureOrganizationExistsAsync(organizationId, cancellationToken);

            List<Specialist> specialists = await _dbContext.Specialists
                .AsNoTracking()
                .Include(specialist => specialist.Specialization)
                .Where(specialist => specialist.OrganizationId == organizationId)
                .Where(specialist => specializationCode == null || specialist.Specialization.Code == specializationCode)
                .ToListAsync(cancellationToken);

            return specialists
                .Select(specialist => new SpecialistResponse
                {
                    Id = specialist.Id,
                    FullName = specialist.FullName.Localize(),
                    Bio = specialist.Bio?.Localize(),
                    SpecializationCode = specialist.Specialization.Code,
                    SpecializationName = specialist.Specialization.Name.Localize()
                })
                .OrderBy(specialist => specialist.FullName, StringComparer.CurrentCulture)
                .ToList();
        }

        private async Task EnsureOrganizationExistsAsync(Guid organizationId, CancellationToken cancellationToken)
        {
            if (!await _dbContext.Organizations.AnyAsync(organization => organization.Id == organizationId, cancellationToken))
            {
                throw new NotFoundException(ErrorCode.OrganizationNotFound, organizationId);
            }
        }
    }
}
