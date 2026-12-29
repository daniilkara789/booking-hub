using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BookingHub.Application.Catalog;
using BookingHub.Application.Scheduling;
using BookingHub.Contracts.Catalog;
using BookingHub.Contracts.Scheduling;
using Microsoft.AspNetCore.Mvc;

namespace BookingHub.Api.Controllers
{
    [ApiController]
    [Route("api")]
    public sealed class CatalogController : ControllerBase
    {
        private readonly ICatalogService _catalogService;
        private readonly IAvailabilityService _availabilityService;

        public CatalogController(ICatalogService catalogService, IAvailabilityService availabilityService)
        {
            _catalogService = catalogService;
            _availabilityService = availabilityService;
        }

        [HttpGet("categories")]
        public async Task<ActionResult<IReadOnlyList<CategoryResponse>>> GetCategoriesAsync(CancellationToken cancellationToken)
        {
            return Ok(await _catalogService.GetCategoriesAsync(cancellationToken));
        }

        [HttpGet("organizations")]
        public async Task<ActionResult<IReadOnlyList<OrganizationResponse>>> GetOrganizationsAsync(
            [FromQuery] string? category,
            CancellationToken cancellationToken)
        {
            return Ok(await _catalogService.GetOrganizationsAsync(category, cancellationToken));
        }

        [HttpGet("organizations/{organizationId:guid}/services")]
        public async Task<ActionResult<IReadOnlyList<ServiceResponse>>> GetServicesAsync(
            Guid organizationId,
            [FromQuery] string? specialization,
            CancellationToken cancellationToken)
        {
            return Ok(await _catalogService.GetServicesAsync(organizationId, specialization, cancellationToken));
        }

        [HttpGet("organizations/{organizationId:guid}/specialists")]
        public async Task<ActionResult<IReadOnlyList<SpecialistResponse>>> GetSpecialistsAsync(
            Guid organizationId,
            [FromQuery] string? specialization,
            CancellationToken cancellationToken)
        {
            return Ok(await _catalogService.GetSpecialistsAsync(organizationId, specialization, cancellationToken));
        }

        /// <summary>
        /// Returns free slots of a specialist for a date in the time zone of the organization
        /// </summary>
        [HttpGet("specialists/{specialistId:guid}/slots")]
        public async Task<ActionResult<IReadOnlyList<SlotResponse>>> GetSlotsAsync(
            Guid specialistId,
            [FromQuery] Guid serviceId,
            [FromQuery] DateOnly date,
            CancellationToken cancellationToken)
        {
            return Ok(await _availabilityService.GetAvailableSlotsAsync(specialistId, serviceId, date, cancellationToken));
        }
    }
}
