using System.Threading.Tasks;
using BookingHub.Api;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.PostgreSql;
using Xunit;

namespace BookingHub.IntegrationTests
{
    /// <summary>
    /// Runs the whole application against a real PostgreSQL in a container
    /// </summary>
    public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
    {
        public const string ADMIN_EMAIL = "admin@test.local";
        public const string ADMIN_PASSWORD = "Admin12345!";

        private readonly PostgreSqlContainer _database = new PostgreSqlBuilder("postgres:17-alpine").Build();

        public async Task InitializeAsync()
        {
            await _database.StartAsync();
        }

        async Task IAsyncLifetime.DisposeAsync()
        {
            await DisposeAsync();
            await _database.DisposeAsync();
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            // outside of Development the files of the site are available only after publishing
            builder.UseStaticWebAssets();
            builder.UseSetting("ConnectionStrings:BookingDb", _database.GetConnectionString());
            builder.UseSetting("Jwt:SigningKey", "integration-tests-signing-key-0123456789");
            builder.UseSetting("Seed:Enabled", "true");
            builder.UseSetting("Seed:AdminEmail", ADMIN_EMAIL);
            builder.UseSetting("Seed:AdminPassword", ADMIN_PASSWORD);
            builder.UseSetting("AuthRateLimit:PermitsPerMinute", "1000");
        }
    }
}
