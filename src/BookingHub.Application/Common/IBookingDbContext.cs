using System.Threading;
using System.Threading.Tasks;
using BookingHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookingHub.Application.Common
{
    public interface IBookingDbContext
    {
        DbSet<ServiceCategory> Categories { get; }
        DbSet<Specialization> Specializations { get; }
        DbSet<Organization> Organizations { get; }
        DbSet<ServiceOffering> Services { get; }
        DbSet<Specialist> Specialists { get; }
        DbSet<Booking> Bookings { get; }
        DbSet<User> Users { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
