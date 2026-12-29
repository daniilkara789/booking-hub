using System;
using System.Threading.Tasks;
using BookingHub.Contracts.Bookings;
using BookingHub.Contracts.Common;
using BookingHub.Domain.Enums;
using Microsoft.AspNetCore.Components;

namespace BookingHub.Web.Components
{
    /// <summary>
    /// Bookings which are visible to the current user, page by page
    /// </summary>
    public partial class BookingList : ApiComponentBase
    {
        private PagedResponse<BookingResponse>? _bookings;
        private int _page = 1;

        [Parameter]
        public Guid? OrganizationId { get; set; }

        [Parameter]
        public BookingStatus? Status { get; set; }

        [Parameter]
        public bool IsAdministrator { get; set; }

        [Parameter]
        public RenderFragment? Empty { get; set; }

        private int PageCount
        {
            get { return (_bookings!.TotalCount + _bookings.PageSize - 1) / _bookings.PageSize; }
        }

        protected override Task OnInitializedAsync()
        {
            return LoadAsync();
        }

        private Task OpenAsync(int page)
        {
            _page = page;

            return LoadAsync();
        }

        private async Task LoadAsync()
        {
            await RunAsync(async () => _bookings = await Api.GetBookingsAsync(_page, OrganizationId, Status));
        }
    }
}
