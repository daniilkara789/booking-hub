using System;
using System.Collections.Generic;

namespace BookingHub.Application.Catalog
{
    public sealed record CategoryResponse
    {
        public required Guid Id { get; init; }
        public required string Code { get; init; }
        public required string Name { get; init; }
        public required int SlotStepMinutes { get; init; }
        public required int MinLeadTimeMinutes { get; init; }
        public required int ChangeDeadlineMinutes { get; init; }
        public required int MaxAdvanceDays { get; init; }
        public required IReadOnlyList<SpecializationResponse> Specializations { get; init; }
    }
}
