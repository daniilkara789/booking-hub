using System;
using System.Collections.Generic;
using BookingHub.Domain.Entities;
using BookingHub.Domain.Scheduling;
using Xunit;

namespace BookingHub.UnitTests
{
    public sealed class SlotCalculatorTests
    {
        private static readonly DateOnly _monday = new DateOnly(2026, 6, 1);

        [Fact]
        public void SlotsDoNotCrossTheBreak()
        {
            var workingHours = new List<WorkingInterval>
            {
                new WorkingInterval(DayOfWeek.Monday, new TimeOnly(14, 0), new TimeOnly(15, 0)),
                new WorkingInterval(DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(11, 0))
            };

            List<TimeRange> slots = SlotCalculator.BuildSlots(_monday, workingHours, 60, 30, TimeZoneInfo.Utc);

            Assert.Equal(new[] { "09:00", "09:30", "10:00", "14:00" }, GetStartTimes(slots));
        }

        [Fact]
        public void DayOffHasNoSlots()
        {
            var workingHours = new List<WorkingInterval>
            {
                new WorkingInterval(DayOfWeek.Tuesday, new TimeOnly(9, 0), new TimeOnly(18, 0))
            };

            Assert.Empty(SlotCalculator.BuildSlots(_monday, workingHours, 60, 30, TimeZoneInfo.Utc));
        }

        [Fact]
        public void WorkingHoursAreConvertedFromLocalTimeToUtc()
        {
            TimeZoneInfo moscow = TimeZoneInfo.FindSystemTimeZoneById("Europe/Moscow");
            var workingHours = new List<WorkingInterval>
            {
                new WorkingInterval(DayOfWeek.Monday, new TimeOnly(10, 0), new TimeOnly(11, 0))
            };

            List<TimeRange> slots = SlotCalculator.BuildSlots(_monday, workingHours, 60, 60, moscow);

            Assert.Equal(new DateTimeOffset(2026, 6, 1, 7, 0, 0, TimeSpan.Zero), Assert.Single(slots).Start);
        }

        [Fact]
        public void HourSkippedByDaylightSavingTimeHasNoSlots()
        {
            // the clock in Berlin goes from 02:00 to 03:00 on this Sunday
            var date = new DateOnly(2026, 3, 29);
            TimeZoneInfo berlin = TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");
            var workingHours = new List<WorkingInterval>
            {
                new WorkingInterval(DayOfWeek.Sunday, new TimeOnly(1, 0), new TimeOnly(4, 0))
            };

            List<TimeRange> slots = SlotCalculator.BuildSlots(date, workingHours, 60, 60, berlin);

            Assert.Equal(new[] { "00:00", "01:00" }, GetStartTimes(slots));
        }

        private static string[] GetStartTimes(List<TimeRange> slots)
        {
            return slots.ConvertAll(slot => slot.Start.ToString("HH:mm")).ToArray();
        }
    }
}
