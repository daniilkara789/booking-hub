using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BookingHub.Application.Common;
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
            return await _dbContext.Categories
                .AsNoTracking()
                .OrderBy(category => category.Name)
                .Select(category => new CategoryResponse
                {
                    Id = category.Id,
                    Code = category.Code,
                    Name = category.Name,
                    SlotStepMinutes = category.SlotStepMinutes,
                    MinLeadTimeMinutes = category.MinLeadTimeMinutes,
                    ChangeDeadlineMinutes = category.ChangeDeadlineMinutes,
                    MaxAdvanceDays = category.MaxAdvanceDays,
                    Specializations = category.Specializations
                        .OrderBy(specialization => specialization.Name)
                        .Select(specialization => new SpecializationResponse
                        {
                            Id = specialization.Id,
                            Code = specialization.Code,
                            Name = specialization.Name
                        })
                        .ToList()
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<OrganizationResponse>> GetOrganizationsAsync(
            string? categoryCode,
            CancellationToken cancellationToken)
        {
            return await _dbContext.Organizations
                .AsNoTracking()
                .Where(organization => categoryCode == null || organization.Category.Code == categoryCode)
                .OrderBy(organization => organization.Name)
                .Select(organization => new OrganizationResponse
                {
                    Id = organization.Id,
                    CategoryCode = organization.Category.Code,
                    Name = organization.Name,
                    Address = organization.Address,
                    TimeZoneId = organization.TimeZoneId,
                    CurrencyCode = organization.CurrencyCode
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<ServiceResponse>> GetServicesAsync(
            Guid organizationId,
            string? specializationCode,
            CancellationToken cancellationToken)
        {
            await EnsureOrganizationExistsAsync(organizationId, cancellationToken);

            return await _dbContext.Services
                .AsNoTracking()
                .Where(service => service.OrganizationId == organizationId)
                .Where(service => specializationCode == null || service.Specialization.Code == specializationCode)
                .OrderBy(service => service.Name)
                .Select(service => new ServiceResponse
                {
                    Id = service.Id,
                    Name = service.Name,
                    Description = service.Description,
                    SpecializationCode = service.Specialization.Code,
                    DurationMinutes = service.DurationMinutes,
                    Price = service.Price,
                    CurrencyCode = service.Organization.CurrencyCode
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<SpecialistResponse>> GetSpecialistsAsync(
            Guid organizationId,
            string? specializationCode,
            CancellationToken cancellationToken)
        {
            await EnsureOrganizationExistsAsync(organizationId, cancellationToken);

            return await _dbContext.Specialists
                .AsNoTracking()
                .Where(specialist => specialist.OrganizationId == organizationId)
                .Where(specialist => specializationCode == null || specialist.Specialization.Code == specializationCode)
                .OrderBy(specialist => specialist.FullName)
                .Select(specialist => new SpecialistResponse
                {
                    Id = specialist.Id,
                    FullName = specialist.FullName,
                    Bio = specialist.Bio,
                    SpecializationCode = specialist.Specialization.Code,
                    SpecializationName = specialist.Specialization.Name
                })
                .ToListAsync(cancellationToken);
        }

        private async Task EnsureOrganizationExistsAsync(Guid organizationId, CancellationToken cancellationToken)
        {
            if (!await _dbContext.Organizations.AnyAsync(organization => organization.Id == organizationId, cancellationToken))
            {
                throw new NotFoundException(nameof(Organization), organizationId);
            }
        }
    }
}
