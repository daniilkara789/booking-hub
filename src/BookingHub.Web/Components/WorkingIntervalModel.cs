using System;
using BookingHub.Contracts.Catalog;

namespace BookingHub.Web.Components
{
    /// <summary>
    /// Editable interval of the schedule
    /// </summary>
    public sealed class WorkingIntervalModel
    {
        public DayOfWeek DayOfWeek { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }

        public static WorkingIntervalModel FromDto(WorkingIntervalDto interval)
        {
            return new WorkingIntervalModel
            {
                DayOfWeek = interval.DayOfWeek,
                StartTime = interval.StartTime,
                EndTime = interval.EndTime
            };
        }

        public WorkingIntervalDto ToDto()
        {
            return new WorkingIntervalDto { DayOfWeek = DayOfWeek, StartTime = StartTime, EndTime = EndTime };
        }
    }
}
