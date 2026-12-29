using System;

namespace BookingHub.Contracts.Catalog
{
    public sealed record CreatedResponse
    {
        public required Guid Id { get; init; }
    }
}
