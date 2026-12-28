using System;
using BookingHub.Domain.Localization;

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
        public LocalizedText Name { get; private set; } = null!;
        public LocalizedText? Description { get; private set; }
        public int DurationMinutes { get; private set; }
        public decimal Price { get; private set; }

        private ServiceOffering()
        {
        }

        public ServiceOffering(
            Guid organizationId,
            Guid specializationId,
            LocalizedText name,
            LocalizedText? description,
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
