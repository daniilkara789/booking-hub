using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BookingHub.Contracts.Catalog;
using Microsoft.AspNetCore.Components;

namespace BookingHub.Web.Components
{
    /// <summary>
    /// Weekly schedule of a specialist, a day with a break has several intervals
    /// </summary>
    public partial class WorkingHoursEditor : ApiComponentBase
    {
        private static readonly DayOfWeek[] _days =
        {
            DayOfWeek.Monday,
            DayOfWeek.Tuesday,
            DayOfWeek.Wednesday,
            DayOfWeek.Thursday,
            DayOfWeek.Friday,
            DayOfWeek.Saturday,
            DayOfWeek.Sunday
        };

        private List<WorkingIntervalModel> _intervals = new List<WorkingIntervalModel>();
        private bool _isSaved;

        [Parameter, EditorRequired]
        public Guid SpecialistId { get; set; }

        protected override async Task OnInitializedAsync()
        {
            await RunAsync(async () =>
            {
                List<WorkingIntervalDto> intervals = await Api.GetWorkingHoursAsync(SpecialistId);
                _intervals = intervals.ConvertAll(WorkingIntervalModel.FromDto);
            });
        }

        private void AddInterval(DayOfWeek day)
        {
            _isSaved = false;
            _intervals.Add(new WorkingIntervalModel
            {
                DayOfWeek = day,
                StartTime = new TimeOnly(9, 0),
                EndTime = new TimeOnly(18, 0)
            });
        }

        private async Task SaveAsync()
        {
            var request = new SetWorkingHoursRequest
            {
                Intervals = _intervals.Select(interval => interval.ToDto()).ToList()
            };

            _isSaved = false;
            _isSaved = await RunAsync(() => Api.SetWorkingHoursAsync(SpecialistId, request));
        }
    }
}
