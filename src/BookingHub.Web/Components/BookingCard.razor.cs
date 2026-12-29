using System;
using System.Threading.Tasks;
using BookingHub.Contracts.Bookings;
using Microsoft.AspNetCore.Components;

namespace BookingHub.Web.Components
{
    /// <summary>
    /// Booking with the actions which are available to the current user
    /// </summary>
    public partial class BookingCard : ApiComponentBase
    {
        private Mode _mode;
        private DateTimeOffset? _newStart;

        [Parameter, EditorRequired]
        public BookingResponse Booking { get; set; } = null!;

        [Parameter]
        public bool IsAdministrator { get; set; }

        [Parameter]
        public EventCallback<BookingResponse> OnChanged { get; set; }

        private void SetMode(Mode mode)
        {
            _mode = mode;
            _newStart = null;
            _error = null;
        }

        private Task CancelAsync()
        {
            return ApplyAsync(() => Api.CancelBookingAsync(Booking.Id));
        }

        private Task CompleteAsync()
        {
            return ApplyAsync(() => Api.CompleteBookingAsync(Booking.Id));
        }

        private Task RescheduleAsync()
        {
            var request = new RescheduleBookingRequest { StartsAt = _newStart!.Value };

            return ApplyAsync(() => Api.RescheduleBookingAsync(Booking.Id, request));
        }

        private async Task ApplyAsync(Func<Task<BookingResponse>> change)
        {
            BookingResponse? changed = null;

            if (await RunAsync(async () => changed = await change()))
            {
                SetMode(Mode.View);
                await OnChanged.InvokeAsync(changed);
            }
        }

        private enum Mode
        {
            View,
            Cancel,
            Reschedule
        }
    }
}
