using BookingHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingHub.Infrastructure.Persistence.Configurations
{
    public sealed class ServiceOfferingConfiguration : IEntityTypeConfiguration<ServiceOffering>
    {
        public void Configure(EntityTypeBuilder<ServiceOffering> builder)
        {
            builder.Property(service => service.Id).ValueGeneratedNever();
            builder.Property(service => service.Name).HasMaxLength(200);
            builder.Property(service => service.Description).HasMaxLength(1000);
            builder.Property(service => service.Price).HasPrecision(10, 2);
            builder.HasOne(service => service.Organization)
                .WithMany()
                .HasForeignKey(service => service.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(service => service.Specialization)
                .WithMany()
                .HasForeignKey(service => service.SpecializationId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
