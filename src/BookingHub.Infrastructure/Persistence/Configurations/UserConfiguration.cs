using BookingHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingHub.Infrastructure.Persistence.Configurations
{
    public sealed class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(user => user.Id).ValueGeneratedNever();
            builder.Property(user => user.Email).HasMaxLength(256);
            builder.Property(user => user.PasswordHash).HasMaxLength(500);
            builder.Property(user => user.FullName).HasMaxLength(200);
            builder.Property(user => user.Phone).HasMaxLength(20);
            builder.Property(user => user.Role).HasConversion<string>().HasMaxLength(20);
            builder.HasIndex(user => user.Email).IsUnique();
        }
    }
}
