using System;
using BookingHub.Domain.Localization;

namespace BookingHub.Domain.Entities
{
    public class Organization
    {
        public Guid Id { get; private set; }
        public Guid CategoryId { get; private set; }
        public ServiceCategory Category { get; private set; } = null!;
        public LocalizedText Name { get; private set; } = null!;
        public LocalizedText Address { get; private set; } = null!;

        /// <summary>
        /// IANA time zone, working hours of the specialists are specified in it
        /// </summary>
        public string TimeZoneId { get; private set; } = string.Empty;

        public string CurrencyCode { get; private set; } = string.Empty;

        private Organization()
        {
        }

        public Organization(
            Guid categoryId,
            LocalizedText name,
            LocalizedText address,
            string timeZoneId,
            string currencyCode)
        {
            Id = Guid.CreateVersion7();
            CategoryId = categoryId;
            Name = name;
            Address = address;
            TimeZoneId = timeZoneId;
            CurrencyCode = currencyCode;
        }

        public TimeZoneInfo GetTimeZone()
        {
            return TimeZoneInfo.FindSystemTimeZoneById(TimeZoneId);
        }
    }
}
