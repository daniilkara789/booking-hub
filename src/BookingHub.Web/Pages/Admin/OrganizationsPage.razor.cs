using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BookingHub.Contracts.Catalog;
using BookingHub.Web.Components;
using Microsoft.AspNetCore.Components;

namespace BookingHub.Web.Pages.Admin
{
    public partial class OrganizationsPage : ApiComponentBase
    {
        private static readonly string[] _timeZones =
        {
            "Europe/Moscow",
            "Europe/Kaliningrad",
            "Europe/Samara",
            "Asia/Yekaterinburg",
            "Asia/Novosibirsk",
            "Asia/Vladivostok",
            "Europe/Chisinau",
            "Asia/Almaty",
            "Europe/Berlin",
            "Europe/London"
        };

        private List<CategoryResponse> _categories = new List<CategoryResponse>();
        private List<OrganizationResponse> _organizations = new List<OrganizationResponse>();
        private readonly LocalizedTextModel _name = new LocalizedTextModel();
        private readonly LocalizedTextModel _address = new LocalizedTextModel();
        private Guid? _categoryId;
        private string _timeZoneId = "Europe/Moscow";
        private string _currencyCode = "RUB";
        private bool _isFormOpen;

        [Inject]
        private NavigationManager Navigation { get; set; } = null!;

        protected override async Task OnInitializedAsync()
        {
            await RunAsync(async () =>
            {
                _categories = await Api.GetCategoriesAsync();
                _organizations = await Api.GetOrganizationsAsync();
            });
        }

        private async Task CreateAsync()
        {
            var request = new CreateOrganizationRequest
            {
                CategoryId = _categoryId.GetValueOrDefault(),
                Name = _name.ToDto(),
                Address = _address.ToDto(),
                TimeZoneId = _timeZoneId.Trim(),
                CurrencyCode = _currencyCode
            };
            CreatedResponse? created = null;

            if (await RunAsync(async () => created = await Api.CreateOrganizationAsync(request)))
            {
                // services and specialists of the new organization are filled on its own page
                Navigation.NavigateTo($"admin/organizations/{created!.Id}");
            }
        }

        private string GetCategoryName(OrganizationResponse organization)
        {
            return _categories.Find(category => category.Code == organization.CategoryCode)?.Name ?? organization.CategoryCode;
        }
    }
}
