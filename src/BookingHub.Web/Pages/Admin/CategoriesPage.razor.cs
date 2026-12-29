using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BookingHub.Contracts.Catalog;
using BookingHub.Web.Components;

namespace BookingHub.Web.Pages.Admin
{
    public partial class CategoriesPage : ApiComponentBase
    {
        private List<CategoryResponse> _categories = new List<CategoryResponse>();
        private Guid? _specializationFormOf;
        private bool _isFormOpen;

        protected override Task OnInitializedAsync()
        {
            return ReloadAsync();
        }

        private async Task ReloadAsync()
        {
            _isFormOpen = false;
            _specializationFormOf = null;
            await RunAsync(async () => _categories = await Api.GetCategoriesAsync());
        }
    }
}
