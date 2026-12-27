using System;

namespace BookingHub.Domain.Entities
{
    /// <summary>
    /// A service from the price list of an organization
    /// </summary>
    public class ServiceOffering
    {
        public Guid Id { get; private set; }
        public Guid OrganizationId { get; private set; }
        public Organization Organization { get; private set; } = null!;
        public Guid SpecializationId { get; private set; }
        public Specialization Specialization { get; private set; } = null!;
        public string Name { get; private set; } = string.Empty;
        public string? Description { get; private set; }
        public int DurationMinutes { get; private set; }
        public decimal Price { get; private set; }

        private ServiceOffering()
        {
        }

        public ServiceOffering(
            Guid organizationId,
            Guid specializationId,
            string name,
            string? description,
            int durationMinutes,
            decimal price)
        {
            Id = Guid.CreateVersion7();
            OrganizationId = organizationId;
            SpecializationId = specializationId;
            Name = name;
            Description = description;
            DurationMinutes = durationMinutes;
            Price = price;
        }
    }
}
