using BookingHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingHub.Infrastructure.Persistence.Configurations
{
    public sealed class SpecialistConfiguration : IEntityTypeConfiguration<Specialist>
    {
        public void Configure(EntityTypeBuilder<Specialist> builder)
        {
            builder.Property(specialist => specialist.Id).ValueGeneratedNever();
            builder.Property(specialist => specialist.FullName).HasMaxLength(200);
            builder.Property(specialist => specialist.Bio).HasMaxLength(1000);
            builder.OwnsMany(specialist => specialist.WorkingHours, interval => interval.ToTable("WorkingIntervals"));
            builder.HasOne(specialist => specialist.Organization)
                .WithMany()
                .HasForeignKey(specialist => specialist.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(specialist => specialist.Specialization)
                .WithMany()
                .HasForeignKey(specialist => specialist.SpecializationId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
