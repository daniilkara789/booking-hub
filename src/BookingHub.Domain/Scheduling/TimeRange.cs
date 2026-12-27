using System;

namespace BookingHub.Domain.Scheduling
{
    /// <summary>
    /// Half-open time range [Start, End)
    /// </summary>
    public readonly record struct TimeRange
    {
        public DateTimeOffset Start { get; }
        public DateTimeOffset End { get; }

        public TimeRange(DateTimeOffset start, DateTimeOffset end)
        {
            if (start >= end)
            {
                throw new ArgumentException("Range must end after it starts.", nameof(end));
            }

            Start = start;
            End = end;
        }

        public bool Overlaps(TimeRange other)
        {
            return Start < other.End && other.Start < End;
        }

        public bool OverlapsAny(TimeRange[] others)
        {
            for (int i = 0; i < others.Length; i++)
            {
                if (Overlaps(others[i]))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
