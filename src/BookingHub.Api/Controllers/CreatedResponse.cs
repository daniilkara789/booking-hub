using System;

namespace BookingHub.Api.Controllers
{
    public sealed record CreatedResponse
    {
        public required Guid Id { get; init; }
    }
}
