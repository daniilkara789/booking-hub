using System;

namespace BookingHub.Domain.Entities
{
    /// <summary>
    /// A type of specialist inside a category: barber, cardiologist, dentist, ...
    /// </summary>
    public class Specialization
    {
        public Guid Id { get; private set; }
        public Guid CategoryId { get; private set; }
        public string Code { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;

        private Specialization()
        {
        }

        public Specialization(Guid categoryId, string code, string name)
        {
            Id = Guid.CreateVersion7();
            CategoryId = categoryId;
            Code = code;
            Name = name;
        }
    }
}
