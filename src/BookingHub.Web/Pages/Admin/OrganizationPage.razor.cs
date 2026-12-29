using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BookingHub.Contracts.Catalog;
using BookingHub.Web.Components;
using Microsoft.AspNetCore.Components;

namespace BookingHub.Web.Pages.Admin
{
    /// <summary>
    /// Services, specialists and schedules of one organization
    /// </summary>
    public partial class OrganizationPage : ApiComponentBase
    {
        private OrganizationResponse? _organization;
        private CategoryResponse? _category;
        private List<ServiceResponse> _services = new List<ServiceResponse>();
        private List<SpecialistResponse> _specialists = new List<SpecialistResponse>();
        private bool _isServiceFormOpen;
        private bool _isSpecialistFormOpen;
        private Guid? _scheduleOf;

        [Parameter]
        public Guid OrganizationId { get; set; }

        protected override async Task OnInitializedAsync()
        {
            await RunAsync(async () =>
            {
                List<OrganizationResponse> organizations = await Api.GetOrganizationsAsync();
                OrganizationResponse? organization = organizations.Find(candidate => candidate.Id == OrganizationId);

                if (organization is null)
                {
                    return;
                }

                List<CategoryResponse> categories = await Api.GetCategoriesAsync();
                _services = await Api.GetServicesAsync(OrganizationId);
                _specialists = await Api.GetSpecialistsAsync(OrganizationId);
                _category = categories.Find(category => category.Code == organization.CategoryCode);
                _organization = organization;
            });
        }

        private async Task ReloadServicesAsync()
        {
            _isServiceFormOpen = false;
            await RunAsync(async () => _services = await Api.GetServicesAsync(OrganizationId));
        }

        /// <summary>
        /// Shows the new specialist and opens the schedule, a specialist without it can not be booked
        /// </summary>
        /// <param name="specialistId">Identifier of the new specialist</param>
        private async Task ReloadSpecialistsAsync(Guid specialistId)
        {
            _isSpecialistFormOpen = false;
            _scheduleOf = specialistId;
            await RunAsync(async () => _specialists = await Api.GetSpecialistsAsync(OrganizationId));
        }

        private void ToggleSchedule(Guid specialistId)
        {
            _scheduleOf = _scheduleOf == specialistId ? null : specialistId;
        }

        private string GetSpecializationName(string code)
        {
            return _category!.Specializations.FirstOrDefault(item => item.Code == code)?.Name ?? code;
        }
    }
}
