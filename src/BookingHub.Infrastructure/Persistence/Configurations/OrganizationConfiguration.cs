using BookingHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingHub.Infrastructure.Persistence.Configurations
{
    public sealed class OrganizationConfiguration : IEntityTypeConfiguration<Organization>
    {
        public void Configure(EntityTypeBuilder<Organization> builder)
        {
            builder.Property(organization => organization.Id).ValueGeneratedNever();
            builder.Property(organization => organization.Name).HasMaxLength(200);
            builder.Property(organization => organization.Address).HasMaxLength(500);
            builder.Property(organization => organization.TimeZoneId).HasMaxLength(100);
            builder.Property(organization => organization.CurrencyCode).HasMaxLength(3);
            builder.HasOne(organization => organization.Category)
                .WithMany()
                .HasForeignKey(organization => organization.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
