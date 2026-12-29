using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BookingHub.Contracts.Bookings;
using BookingHub.Contracts.Catalog;
using BookingHub.Web.Components;

namespace BookingHub.Web.Pages
{
    /// <summary>
    /// Booking step by step: every choice opens the next step and resets the later ones
    /// </summary>
    public partial class BookPage : ApiComponentBase
    {
        private List<CategoryResponse> _categories = new List<CategoryResponse>();
        private List<OrganizationResponse> _organizations = new List<OrganizationResponse>();
        private List<ServiceResponse> _services = new List<ServiceResponse>();
        private List<SpecialistResponse> _specialists = new List<SpecialistResponse>();
        private CategoryResponse? _category;
        private OrganizationResponse? _organization;
        private SpecializationResponse? _specialization;
        private ServiceResponse? _service;
        private SpecialistResponse? _specialist;
        private DateTimeOffset? _startsAt;
        private BookingResponse? _created;
        private string _comment = string.Empty;
        private int _slotPickerKey;

        private IEnumerable<SpecializationResponse> AvailableSpecializations
        {
            get
            {
                return _category!.Specializations.Where(
                    specialization => _services.Any(service => service.SpecializationCode == specialization.Code));
            }
        }

        private IEnumerable<ServiceResponse> VisibleServices
        {
            get
            {
                return _services.Where(
                    service => _specialization is null || service.SpecializationCode == _specialization.Code);
            }
        }

        private IEnumerable<SpecialistResponse> SuitableSpecialists
        {
            get { return _specialists.Where(specialist => specialist.SpecializationCode == _service!.SpecializationCode); }
        }

        protected override async Task OnInitializedAsync()
        {
            await RunAsync(async () => _categories = await Api.GetCategoriesAsync());
        }

        private async Task SelectCategoryAsync(CategoryResponse category)
        {
            _category = category;
            _organization = null;
            _organizations.Clear();
            SelectSpecialization(null);

            await RunAsync(async () =>
            {
                List<OrganizationResponse> organizations = await Api.GetOrganizationsAsync(category.Code);

                if (category == _category)
                {
                    _organizations = organizations;
                }
            });

            if (category == _category && _organizations.Count == 1)
            {
                await SelectOrganizationAsync(_organizations[0]);
            }
        }

        private async Task SelectOrganizationAsync(OrganizationResponse organization)
        {
            _organization = organization;
            _services.Clear();
            _specialists.Clear();
            SelectSpecialization(null);

            await RunAsync(async () =>
            {
                List<ServiceResponse> services = await Api.GetServicesAsync(organization.Id);
                List<SpecialistResponse> specialists = await Api.GetSpecialistsAsync(organization.Id);

                if (organization == _organization)
                {
                    _services = services;
                    _specialists = specialists;
                }
            });
        }

        private void SelectSpecialization(SpecializationResponse? specialization)
        {
            _specialization = specialization;
            _service = null;
            SelectSpecialist(null);
        }

        private void SelectService(ServiceResponse service)
        {
            _service = service;
            SpecialistResponse[] suitable = SuitableSpecialists.ToArray();
            SelectSpecialist(suitable.Length == 1 ? suitable[0] : null);
        }

        private void SelectSpecialist(SpecialistResponse? specialist)
        {
            _specialist = specialist;
            _startsAt = null;
            _error = null;
        }

        private async Task BookAsync()
        {
            var request = new CreateBookingRequest
            {
                SpecialistId = _specialist!.Id,
                ServiceId = _service!.Id,
                StartsAt = _startsAt!.Value,
                Comment = string.IsNullOrWhiteSpace(_comment) ? null : _comment.Trim()
            };

            if (!await RunAsync(async () => _created = await Api.CreateBookingAsync(request)))
            {
                // the time could have been taken by someone else, so the list is loaded again
                _startsAt = null;
                _slotPickerKey++;
            }
        }

        private async Task StartOverAsync()
        {
            _created = null;
            _comment = string.Empty;
            await SelectCategoryAsync(_category!);
        }
    }
}
