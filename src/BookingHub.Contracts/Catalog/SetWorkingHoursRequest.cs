using System.Collections.Generic;

namespace BookingHub.Contracts.Catalog
{
    public sealed record SetWorkingHoursRequest
    {
        public IReadOnlyList<WorkingIntervalDto> Intervals { get; init; } = new List<WorkingIntervalDto>();
    }
}
