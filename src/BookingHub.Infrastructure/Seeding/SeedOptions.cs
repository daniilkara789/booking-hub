namespace BookingHub.Infrastructure.Seeding
{
    public sealed class SeedOptions
    {
        public const string SECTION_NAME = "Seed";

        /// <summary>
        /// Applies migrations and fills an empty database at the start of the application
        /// </summary>
        public bool Enabled { get; set; }

        public string? AdminEmail { get; set; }
        public string? AdminPassword { get; set; }
    }
}
