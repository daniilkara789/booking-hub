using System.Collections.Generic;
using System.Linq;
using BookingHub.Application.Localization;
using BookingHub.Contracts.Catalog;
using FluentValidation;

namespace BookingHub.Application.Catalog
{
    public sealed class SetWorkingHoursRequestValidator : AbstractValidator<SetWorkingHoursRequest>
    {
        public SetWorkingHoursRequestValidator()
        {
            RuleForEach(request => request.Intervals).ChildRules(interval =>
            {
                interval.RuleFor(item => item.DayOfWeek).IsInEnum();
                interval.RuleFor(item => item.EndTime).GreaterThan(item => item.StartTime);
            });

            RuleFor(request => request.Intervals)
                .NotNull()
                .Must(HaveNoOverlaps)
                .WithMessage(_ => Messages.Get(Messages.OVERLAPPING_INTERVALS));
        }

        private static bool HaveNoOverlaps(IReadOnlyList<WorkingIntervalDto>? intervals)
        {
            if (intervals is null)
            {
                return true;
            }

            WorkingIntervalDto[] ordered = intervals
                .OrderBy(interval => interval.DayOfWeek)
                .ThenBy(interval => interval.StartTime)
                .ToArray();

            for (int i = 1; i < ordered.Length; i++)
            {
                if (ordered[i].DayOfWeek == ordered[i - 1].DayOfWeek && ordered[i].StartTime < ordered[i - 1].EndTime)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
