namespace BookingHub.Application.Catalog
{
    public sealed record CreateSpecializationRequest
    {
        public string Code { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
    }
}
