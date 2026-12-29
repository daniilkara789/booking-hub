using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BookingHub.Application.Catalog;
using BookingHub.Contracts.Catalog;
using BookingHub.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookingHub.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = nameof(UserRole.Administrator))]
    [Route("api/admin")]
    public sealed class AdminCatalogController : ControllerBase
    {
        private readonly ICatalogAdminService _catalogAdminService;

        public AdminCatalogController(ICatalogAdminService catalogAdminService)
        {
            _catalogAdminService = catalogAdminService;
        }

        [HttpPost("categories")]
        [ProducesResponseType<CreatedResponse>(StatusCodes.Status201Created)]
        public async Task<ActionResult<CreatedResponse>> CreateCategoryAsync(
            CreateCategoryRequest request,
            CancellationToken cancellationToken)
        {
            return CreatedWithId(await _catalogAdminService.CreateCategoryAsync(request, cancellationToken));
        }

        [HttpPost("categories/{categoryId:guid}/specializations")]
        [ProducesResponseType<CreatedResponse>(StatusCodes.Status201Created)]
        public async Task<ActionResult<CreatedResponse>> CreateSpecializationAsync(
            Guid categoryId,
            CreateSpecializationRequest request,
            CancellationToken cancellationToken)
        {
            return CreatedWithId(await _catalogAdminService.CreateSpecializationAsync(categoryId, request, cancellationToken));
        }

        [HttpPost("organizations")]
        [ProducesResponseType<CreatedResponse>(StatusCodes.Status201Created)]
        public async Task<ActionResult<CreatedResponse>> CreateOrganizationAsync(
            CreateOrganizationRequest request,
            CancellationToken cancellationToken)
        {
            return CreatedWithId(await _catalogAdminService.CreateOrganizationAsync(request, cancellationToken));
        }

        [HttpPost("organizations/{organizationId:guid}/services")]
        [ProducesResponseType<CreatedResponse>(StatusCodes.Status201Created)]
        public async Task<ActionResult<CreatedResponse>> CreateServiceAsync(
            Guid organizationId,
            CreateServiceRequest request,
            CancellationToken cancellationToken)
        {
            return CreatedWithId(await _catalogAdminService.CreateServiceAsync(organizationId, request, cancellationToken));
        }

        [HttpPost("organizations/{organizationId:guid}/specialists")]
        [ProducesResponseType<CreatedResponse>(StatusCodes.Status201Created)]
        public async Task<ActionResult<CreatedResponse>> CreateSpecialistAsync(
            Guid organizationId,
            CreateSpecialistRequest request,
            CancellationToken cancellationToken)
        {
            return CreatedWithId(await _catalogAdminService.CreateSpecialistAsync(organizationId, request, cancellationToken));
        }

        [HttpGet("specialists/{specialistId:guid}/working-hours")]
        public async Task<ActionResult<IReadOnlyList<WorkingIntervalDto>>> GetWorkingHoursAsync(
            Guid specialistId,
            CancellationToken cancellationToken)
        {
            return Ok(await _catalogAdminService.GetWorkingHoursAsync(specialistId, cancellationToken));
        }

        /// <summary>
        /// Replaces the weekly schedule of a specialist, existing bookings are kept
        /// </summary>
        [HttpPut("specialists/{specialistId:guid}/working-hours")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> SetWorkingHoursAsync(
            Guid specialistId,
            SetWorkingHoursRequest request,
            CancellationToken cancellationToken)
        {
            await _catalogAdminService.SetWorkingHoursAsync(specialistId, request, cancellationToken);

            return NoContent();
        }

        private ObjectResult CreatedWithId(Guid id)
        {
            return StatusCode(StatusCodes.Status201Created, new CreatedResponse { Id = id });
        }
    }
}
