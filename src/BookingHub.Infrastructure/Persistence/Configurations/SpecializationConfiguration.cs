using BookingHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingHub.Infrastructure.Persistence.Configurations
{
    public sealed class SpecializationConfiguration : IEntityTypeConfiguration<Specialization>
    {
        public void Configure(EntityTypeBuilder<Specialization> builder)
        {
            builder.Property(specialization => specialization.Id).ValueGeneratedNever();
            builder.Property(specialization => specialization.Code).HasMaxLength(50);
            builder.Property(specialization => specialization.Name).HasMaxLength(200);
            builder.HasIndex(specialization => new { specialization.CategoryId, specialization.Code }).IsUnique();
        }
    }
}
