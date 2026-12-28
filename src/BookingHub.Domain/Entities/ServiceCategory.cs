using System;
using System.Collections.Generic;
using BookingHub.Domain.Localization;

namespace BookingHub.Domain.Entities
{
    /// <summary>
    /// A line of business (barbershop, private clinic, ...) together with its booking rules.
    /// A new line of business is added as data and needs no code changes
    /// </summary>
    public class ServiceCategory
    {
        public Guid Id { get; private set; }
        public string Code { get; private set; } = string.Empty;
        public LocalizedText Name { get; private set; } = null!;

        /// <summary>
        /// Distance between the neighbouring slots in the schedule
        /// </summary>
        public int SlotStepMinutes { get; private set; }

        /// <summary>
        /// Minimal time between the moment of booking and the start of the visit
        /// </summary>
        public int MinLeadTimeMinutes { get; private set; }

        /// <summary>
        /// A customer can not cancel or move a booking later than this time before the visit
        /// </summary>
        public int ChangeDeadlineMinutes { get; private set; }

        public int MaxAdvanceDays { get; private set; }

        public List<Specialization> Specializations { get; private set; } = new List<Specialization>();

        private ServiceCategory()
        {
        }

        public ServiceCategory(
            string code,
            LocalizedText name,
            int slotStepMinutes,
            int minLeadTimeMinutes,
            int changeDeadlineMinutes,
            int maxAdvanceDays)
        {
            Id = Guid.CreateVersion7();
            Code = code;
            Name = name;
            SlotStepMinutes = slotStepMinutes;
            MinLeadTimeMinutes = minLeadTimeMinutes;
            ChangeDeadlineMinutes = changeDeadlineMinutes;
            MaxAdvanceDays = maxAdvanceDays;
        }
    }
}
