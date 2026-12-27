using System;
using System.Collections.Generic;

namespace BookingHub.Domain.Entities
{
    public class Specialist
    {
        public Guid Id { get; private set; }
        public Guid OrganizationId { get; private set; }
        public Organization Organization { get; private set; } = null!;
        public Guid SpecializationId { get; private set; }
        public Specialization Specialization { get; private set; } = null!;
        public string FullName { get; private set; } = string.Empty;
        public string? Bio { get; private set; }
        public List<WorkingInterval> WorkingHours { get; private set; } = new List<WorkingInterval>();

        private Specialist()
        {
        }

        public Specialist(Guid organizationId, Guid specializationId, string fullName, string? bio)
        {
            Id = Guid.CreateVersion7();
            OrganizationId = organizationId;
            SpecializationId = specializationId;
            FullName = fullName;
            Bio = bio;
        }

        public bool CanProvide(ServiceOffering service)
        {
            return service.OrganizationId == OrganizationId && service.SpecializationId == SpecializationId;
        }

        public void SetWorkingHours(IEnumerable<WorkingInterval> workingHours)
        {
            WorkingHours.Clear();
            WorkingHours.AddRange(workingHours);
        }
    }
}
