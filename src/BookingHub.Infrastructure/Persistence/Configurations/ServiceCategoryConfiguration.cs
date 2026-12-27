using BookingHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingHub.Infrastructure.Persistence.Configurations
{
    public sealed class ServiceCategoryConfiguration : IEntityTypeConfiguration<ServiceCategory>
    {
        public void Configure(EntityTypeBuilder<ServiceCategory> builder)
        {
            builder.Property(category => category.Id).ValueGeneratedNever();
            builder.Property(category => category.Code).HasMaxLength(50);
            builder.Property(category => category.Name).HasMaxLength(200);
            builder.HasIndex(category => category.Code).IsUnique();
            builder.HasMany(category => category.Specializations)
                .WithOne()
                .HasForeignKey(specialization => specialization.CategoryId);
        }
    }
}
