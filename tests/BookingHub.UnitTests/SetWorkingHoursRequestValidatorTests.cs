using System;
using BookingHub.Application.Catalog;
using BookingHub.Contracts.Catalog;
using Xunit;

namespace BookingHub.UnitTests
{
    public sealed class SetWorkingHoursRequestValidatorTests
    {
        [Theory]
        [InlineData(13, true)]
        [InlineData(12, false)]
        public void IntervalsOfOneDayMustNotOverlap(int secondStartHour, bool expected)
        {
            var request = new SetWorkingHoursRequest
            {
                Intervals = new[]
                {
                    CreateInterval(secondStartHour, 18),
                    CreateInterval(9, 13)
                }
            };

            Assert.Equal(expected, new SetWorkingHoursRequestValidator().Validate(request).IsValid);
        }

        private static WorkingIntervalDto CreateInterval(int startHour, int endHour)
        {
            return new WorkingIntervalDto
            {
                DayOfWeek = DayOfWeek.Monday,
                StartTime = new TimeOnly(startHour, 0),
                EndTime = new TimeOnly(endHour, 0)
            };
        }
    }
}
