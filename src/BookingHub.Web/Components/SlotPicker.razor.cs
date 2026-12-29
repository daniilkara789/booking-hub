using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BookingHub.Contracts.Scheduling;
using Microsoft.AspNetCore.Components;

namespace BookingHub.Web.Components
{
    /// <summary>
    /// Choice of a free time of a specialist
    /// </summary>
    public partial class SlotPicker : ApiComponentBase
    {
        private const int DAYS_IN_WEEK = 7;
        private const int DAYS_TO_SEARCH = 14;

        private readonly DateOnly _today = DateOnly.FromDateTime(DateTime.Now);
        private (Guid SpecialistId, Guid ServiceId) _loadedFor;
        private List<SlotResponse> _slots = new List<SlotResponse>();
        private DateOnly _date;
        private DateOnly _weekStart;
        private int _requestNumber;

        [Parameter, EditorRequired]
        public Guid SpecialistId { get; set; }

        [Parameter, EditorRequired]
        public Guid ServiceId { get; set; }

        [Parameter]
        public int MaxAdvanceDays { get; set; } = 365;

        [Parameter]
        public DateTimeOffset? Selected { get; set; }

        [Parameter]
        public EventCallback<DateTimeOffset?> SelectedChanged { get; set; }

        private DateOnly LastDate { get { return _today.AddDays(MaxAdvanceDays); } }

        public SlotPicker()
        {
            _date = _today;
            _weekStart = _today;
        }

        protected override async Task OnParametersSetAsync()
        {
            if (_loadedFor == (SpecialistId, ServiceId))
            {
                return;
            }

            _loadedFor = (SpecialistId, ServiceId);
            await LoadAsync(_today, DAYS_TO_SEARCH);
        }

        private async Task SelectDateAsync(DateOnly date)
        {
            await SelectedChanged.InvokeAsync(null);
            await LoadAsync(date, 1);
        }

        private async Task MoveWeekAsync(int direction)
        {
            DateOnly start = _weekStart.AddDays(direction * DAYS_IN_WEEK);
            await SelectedChanged.InvokeAsync(null);
            await LoadAsync(start < _today ? _today : start, DAYS_IN_WEEK);
        }

        /// <summary>
        /// Shows the first date with a free time
        /// </summary>
        /// <param name="from">Date to start from</param>
        /// <param name="daysToSearch">Number of dates to check</param>
        private async Task LoadAsync(DateOnly from, int daysToSearch)
        {
            int requestNumber = ++_requestNumber;

            await RunAsync(async () =>
            {
                var slots = new List<SlotResponse>();
                DateOnly date = from;

                for (int i = 0; i < daysToSearch && slots.Count == 0 && from.AddDays(i) <= LastDate; i++)
                {
                    date = from.AddDays(i);
                    slots = await Api.GetSlotsAsync(SpecialistId, ServiceId, date);

                    // another date or specialist has been chosen while the response was on its way
                    if (requestNumber != _requestNumber)
                    {
                        return;
                    }
                }

                _slots = slots;
                _date = slots.Count > 0 ? date : from;
                int weekOffset = (_date.DayNumber - _today.DayNumber) / DAYS_IN_WEEK * DAYS_IN_WEEK;
                _weekStart = _today.AddDays(weekOffset);
            });
        }
    }
}
