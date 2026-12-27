using BookingHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingHub.Infrastructure.Persistence.Configurations
{
    public sealed class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.Property(booking => booking.Id).ValueGeneratedNever();
            builder.Property(booking => booking.Price).HasPrecision(10, 2);
            builder.Property(booking => booking.Comment).HasMaxLength(1000);
            builder.Property(booking => booking.Status).HasConversion<string>().HasMaxLength(20);

            // optimistic concurrency based on the system column xmin
            builder.Property<uint>("Version").IsRowVersion();

            builder.HasIndex(booking => new { booking.SpecialistId, booking.StartsAt });
            builder.HasIndex(booking => new { booking.CustomerId, booking.StartsAt });

            builder.HasOne(booking => booking.Customer)
                .WithMany()
                .HasForeignKey(booking => booking.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(booking => booking.Specialist)
                .WithMany()
                .HasForeignKey(booking => booking.SpecialistId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(booking => booking.Service)
                .WithMany()
                .HasForeignKey(booking => booking.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
