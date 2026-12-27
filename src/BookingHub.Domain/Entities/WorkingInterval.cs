using System;
using BookingHub.Domain.Exceptions;

namespace BookingHub.Domain.Entities
{
    /// <summary>
    /// A continuous period of work. A day with a break consists of several intervals
    /// </summary>
    public class WorkingInterval
    {
        public DayOfWeek DayOfWeek { get; private set; }
        public TimeOnly StartTime { get; private set; }
        public TimeOnly EndTime { get; private set; }

        private WorkingInterval()
        {
        }

        public WorkingInterval(DayOfWeek dayOfWeek, TimeOnly startTime, TimeOnly endTime)
        {
            if (startTime >= endTime)
            {
                throw new BusinessRuleException("Working interval must end after it starts.");
            }

            DayOfWeek = dayOfWeek;
            StartTime = startTime;
            EndTime = endTime;
        }
    }
}
