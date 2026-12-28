using BookingHub.Application.Localization;

namespace BookingHub.Application.Catalog
{
    public sealed record CreateCategoryRequest
    {
        public string Code { get; init; } = string.Empty;
        public LocalizedTextDto Name { get; init; } = new LocalizedTextDto();
        public int SlotStepMinutes { get; init; }
        public int MinLeadTimeMinutes { get; init; }
        public int ChangeDeadlineMinutes { get; init; }
        public int MaxAdvanceDays { get; init; }
    }
}
