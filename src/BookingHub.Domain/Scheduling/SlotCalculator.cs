using System;
using System.Collections.Generic;
using System.Linq;
using BookingHub.Domain.Entities;

namespace BookingHub.Domain.Scheduling
{
    public static class SlotCalculator
    {
        /// <summary>
        /// Builds all the slots of a day from the working hours, existing bookings are not considered
        /// </summary>
        /// <param name="date">Date in the time zone of the organization</param>
        /// <param name="workingHours">Weekly schedule of the specialist</param>
        /// <param name="durationMinutes">Duration of the service</param>
        /// <param name="stepMinutes">Distance between the starts of the neighbouring slots</param>
        /// <param name="timeZone">Time zone of the organization</param>
        /// <returns>Slots in UTC ordered by time</returns>
        public static List<TimeRange> BuildSlots(
            DateOnly date,
            IEnumerable<WorkingInterval> workingHours,
            int durationMinutes,
            int stepMinutes,
            TimeZoneInfo timeZone)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(durationMinutes);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(stepMinutes);

            var slots = new List<TimeRange>();
            WorkingInterval[] intervals = workingHours
                .Where(interval => interval.DayOfWeek == date.DayOfWeek)
                .OrderBy(interval => interval.StartTime)
                .ToArray();

            for (int i = 0; i < intervals.Length; i++)
            {
                DateTime intervalEnd = date.ToDateTime(intervals[i].EndTime);
                DateTime localStart = date.ToDateTime(intervals[i].StartTime);

                while (localStart.AddMinutes(durationMinutes) <= intervalEnd)
                {
                    // the hour skipped by the daylight saving time shift does not exist
                    if (!timeZone.IsInvalidTime(localStart))
                    {
                        var start = new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(localStart, timeZone));
                        slots.Add(new TimeRange(start, start.AddMinutes(durationMinutes)));
                    }

                    localStart = localStart.AddMinutes(stepMinutes);
                }
            }

            return slots;
        }
    }
}
