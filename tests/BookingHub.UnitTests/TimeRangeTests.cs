using System;
using BookingHub.Domain.Scheduling;
using Xunit;

namespace BookingHub.UnitTests
{
    public sealed class TimeRangeTests
    {
        [Theory]
        [InlineData(8, 9, false)]
        [InlineData(8, 10, true)]
        [InlineData(9, 11, true)]
        [InlineData(8, 12, true)]
        [InlineData(11, 12, false)]
        public void OverlapsExcludesTouchingRanges(int startHour, int endHour, bool expected)
        {
            TimeRange range = CreateRange(9, 11);

            Assert.Equal(expected, range.Overlaps(CreateRange(startHour, endHour)));
        }

        private static TimeRange CreateRange(int startHour, int endHour)
        {
            var midnight = new DateTimeOffset(2026, 6, 1, 0, 0, 0, TimeSpan.Zero);

            return new TimeRange(midnight.AddHours(startHour), midnight.AddHours(endHour));
        }
    }
}
