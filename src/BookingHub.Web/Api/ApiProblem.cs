using System.Collections.Generic;

namespace BookingHub.Web.Api
{
    /// <summary>
    /// Part of the Problem Details response which is shown to the user
    /// </summary>
    public sealed record ApiProblem
    {
        public string? Title { get; init; }
        public string? Detail { get; init; }
        public Dictionary<string, string[]>? Errors { get; init; }
    }
}
