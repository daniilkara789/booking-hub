using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BookingHub.Contracts.Catalog;
using BookingHub.Domain.Enums;
using BookingHub.Web.Components;

namespace BookingHub.Web.Pages.Admin
{
    public partial class AdminBookingsPage : ApiComponentBase
    {
        private List<OrganizationResponse> _organizations = new List<OrganizationResponse>();
        private Guid? _organizationId;
        private BookingStatus? _status;

        protected override async Task OnInitializedAsync()
        {
            await RunAsync(async () => _organizations = await Api.GetOrganizationsAsync());
        }
    }
}
