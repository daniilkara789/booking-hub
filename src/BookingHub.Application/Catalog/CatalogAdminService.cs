using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BookingHub.Application.Common;
using BookingHub.Contracts.Catalog;
using BookingHub.Domain.Entities;
using BookingHub.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace BookingHub.Application.Catalog
{
    public sealed class CatalogAdminService : ICatalogAdminService
    {
        private readonly IBookingDbContext _dbContext;

        public CatalogAdminService(IBookingDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Guid> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken cancellationToken)
        {
            var category = new ServiceCategory(
                request.Code,
                request.Name.ToText(),
                request.SlotStepMinutes,
                request.MinLeadTimeMinutes,
                request.ChangeDeadlineMinutes,
                request.MaxAdvanceDays);

            _dbContext.Categories.Add(category);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return category.Id;
        }

        public async Task<Guid> CreateSpecializationAsync(
            Guid categoryId,
            CreateSpecializationRequest request,
            CancellationToken cancellationToken)
        {
            await EnsureCategoryExistsAsync(categoryId, cancellationToken);

            var specialization = new Specialization(categoryId, request.Code, request.Name.ToText());
            _dbContext.Specializations.Add(specialization);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return specialization.Id;
        }

        public async Task<Guid> CreateOrganizationAsync(
            CreateOrganizationRequest request,
            CancellationToken cancellationToken)
        {
            await EnsureCategoryExistsAsync(request.CategoryId, cancellationToken);

            var organization = new Organization(
                request.CategoryId,
                request.Name.ToText(),
                request.Address.ToText(),
                request.TimeZoneId,
                request.CurrencyCode);

            _dbContext.Organizations.Add(organization);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return organization.Id;
        }

        public async Task<Guid> CreateServiceAsync(
            Guid organizationId,
            CreateServiceRequest request,
            CancellationToken cancellationToken)
        {
            await EnsureSpecializationFitsAsync(organizationId, request.SpecializationId, cancellationToken);

            var service = new ServiceOffering(
                organizationId,
                request.SpecializationId,
                request.Name.ToText(),
                request.Description?.ToText(),
                request.DurationMinutes,
                request.Price);

            _dbContext.Services.Add(service);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return service.Id;
        }

        public async Task<Guid> CreateSpecialistAsync(
            Guid organizationId,
            CreateSpecialistRequest request,
            CancellationToken cancellationToken)
        {
            await EnsureSpecializationFitsAsync(organizationId, request.SpecializationId, cancellationToken);

            var specialist = new Specialist(
                organizationId,
                request.SpecializationId,
                request.FullName.ToText(),
                request.Bio?.ToText());
            _dbContext.Specialists.Add(specialist);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return specialist.Id;
        }

        public async Task<IReadOnlyList<WorkingIntervalDto>> GetWorkingHoursAsync(
            Guid specialistId,
            CancellationToken cancellationToken)
        {
            Specialist specialist = await _dbContext.Specialists
                .AsNoTracking()
                .SingleOrDefaultAsync(candidate => candidate.Id == specialistId, cancellationToken)
                ?? throw new NotFoundException(ErrorCode.SpecialistNotFound, specialistId);

            return specialist.WorkingHours
                .OrderBy(interval => interval.DayOfWeek)
                .ThenBy(interval => interval.StartTime)
                .Select(interval => new WorkingIntervalDto
                {
                    DayOfWeek = interval.DayOfWeek,
                    StartTime = interval.StartTime,
                    EndTime = interval.EndTime
                })
                .ToList();
        }

        public async Task SetWorkingHoursAsync(
            Guid specialistId,
            SetWorkingHoursRequest request,
            CancellationToken cancellationToken)
        {
            Specialist specialist = await _dbContext.Specialists
                .SingleOrDefaultAsync(candidate => candidate.Id == specialistId, cancellationToken)
                ?? throw new NotFoundException(ErrorCode.SpecialistNotFound, specialistId);

            specialist.SetWorkingHours(request.Intervals.Select(
                interval => new WorkingInterval(interval.DayOfWeek, interval.StartTime, interval.EndTime)));

            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        private async Task EnsureCategoryExistsAsync(Guid categoryId, CancellationToken cancellationToken)
        {
            if (!await _dbContext.Categories.AnyAsync(category => category.Id == categoryId, cancellationToken))
            {
                throw new NotFoundException(ErrorCode.CategoryNotFound, categoryId);
            }
        }

        /// <summary>
        /// Checks that the specialization belongs to the category of the organization,
        /// so that a dentist can not appear in a barbershop
        /// </summary>
        /// <param name="organizationId">Organization which is being filled</param>
        /// <param name="specializationId">Specialization of the new service or specialist</param>
        /// <param name="cancellationToken">Cancellation token</param>
        private async Task EnsureSpecializationFitsAsync(
            Guid organizationId,
            Guid specializationId,
            CancellationToken cancellationToken)
        {
            Organization organization = await _dbContext.Organizations
                .AsNoTracking()
                .SingleOrDefaultAsync(candidate => candidate.Id == organizationId, cancellationToken)
                ?? throw new NotFoundException(ErrorCode.OrganizationNotFound, organizationId);

            Specialization specialization = await _dbContext.Specializations
                .AsNoTracking()
                .SingleOrDefaultAsync(candidate => candidate.Id == specializationId, cancellationToken)
                ?? throw new NotFoundException(ErrorCode.SpecializationNotFound, specializationId);

            if (specialization.CategoryId != organization.CategoryId)
            {
                throw new BusinessRuleException(ErrorCode.SpecializationFromAnotherCategory);
            }
        }
    }
}
