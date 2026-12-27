using System.Threading;
using System.Threading.Tasks;
using BookingHub.Application.Common;
using BookingHub.Domain.Entities;
using BookingHub.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace BookingHub.Infrastructure.Persistence
{
    public class BookingDbContext : DbContext, IBookingDbContext
    {
        public DbSet<ServiceCategory> Categories => Set<ServiceCategory>();
        public DbSet<Specialization> Specializations => Set<Specialization>();
        public DbSet<Organization> Organizations => Set<Organization>();
        public DbSet<ServiceOffering> Services => Set<ServiceOffering>();
        public DbSet<Specialist> Specialists => Set<Specialist>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<User> Users => Set<User>();

        public BookingDbContext(DbContextOptions<BookingDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Saves the changes and translates the errors of the database constraints to the domain errors
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await base.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException exception)
            {
                throw new ConflictException("The record was changed by another request.", exception);
            }
            catch (DbUpdateException exception) when (HasSqlState(exception, PostgresErrorCodes.ExclusionViolation))
            {
                throw new ConflictException("The requested time is already taken.", exception);
            }
            catch (DbUpdateException exception) when (HasSqlState(exception, PostgresErrorCodes.UniqueViolation))
            {
                throw new ConflictException("Such a record already exists.", exception);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // btree_gist is required by the exclusion constraint of the bookings
            modelBuilder.HasPostgresExtension("btree_gist");
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(BookingDbContext).Assembly);
        }

        private static bool HasSqlState(DbUpdateException exception, string sqlState)
        {
            return exception.InnerException is PostgresException postgresException
                && postgresException.SqlState == sqlState;
        }
    }
}
