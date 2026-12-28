using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using BookingHub.Application.Auth;
using BookingHub.Application.Catalog;
using BookingHub.Domain.Entities;
using BookingHub.Domain.Enums;
using BookingHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BookingHub.Infrastructure.Seeding
{
    /// <summary>
    /// Applies migrations and fills an empty database with the catalog from catalog.json
    /// </summary>
    public sealed class DatabaseInitializer
    {
        private const string CATALOG_RESOURCE = "catalog.json";

        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter() }
        };

        private readonly BookingDbContext _dbContext;
        private readonly IPasswordHasher _passwordHasher;
        private readonly SeedOptions _options;
        private readonly ILogger<DatabaseInitializer> _logger;

        public DatabaseInitializer(
            BookingDbContext dbContext,
            IPasswordHasher passwordHasher,
            IOptions<SeedOptions> options,
            ILogger<DatabaseInitializer> logger)
        {
            _dbContext = dbContext;
            _passwordHasher = passwordHasher;
            _options = options.Value;
            _logger = logger;
        }

        public async Task InitializeAsync(CancellationToken cancellationToken)
        {
            if (!_options.Enabled)
            {
                return;
            }

            await _dbContext.Database.MigrateAsync(cancellationToken);
            await SeedAdministratorAsync(cancellationToken);
            await SeedCatalogAsync(cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        private async Task SeedAdministratorAsync(CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(_options.AdminEmail) || string.IsNullOrEmpty(_options.AdminPassword))
            {
                return;
            }

            if (await _dbContext.Users.AnyAsync(user => user.Role == UserRole.Administrator, cancellationToken))
            {
                return;
            }

            _dbContext.Users.Add(new User(
                _options.AdminEmail,
                _passwordHasher.Hash(_options.AdminPassword),
                "Administrator",
                null,
                UserRole.Administrator));
        }

        private async Task SeedCatalogAsync(CancellationToken cancellationToken)
        {
            if (await _dbContext.Categories.AnyAsync(cancellationToken))
            {
                return;
            }

            IReadOnlyList<CategorySeed> seeds = await ReadCatalogAsync(cancellationToken);

            for (int i = 0; i < seeds.Count; i++)
            {
                AddCategory(seeds[i]);
            }

            _logger.LogInformation("The catalog is filled, categories: {CategoryCount}", seeds.Count);
        }

        private static async Task<IReadOnlyList<CategorySeed>> ReadCatalogAsync(CancellationToken cancellationToken)
        {
            await using Stream stream = typeof(DatabaseInitializer).Assembly.GetManifestResourceStream(CATALOG_RESOURCE)
                ?? throw new InvalidOperationException($"Resource '{CATALOG_RESOURCE}' is missing.");

            return await JsonSerializer.DeserializeAsync<List<CategorySeed>>(stream, _jsonOptions, cancellationToken)
                ?? throw new InvalidOperationException($"Resource '{CATALOG_RESOURCE}' is empty.");
        }

        private void AddCategory(CategorySeed seed)
        {
            CreateCategoryRequest source = seed.Category;
            var category = new ServiceCategory(
                source.Code,
                source.Name.ToText(),
                source.SlotStepMinutes,
                source.MinLeadTimeMinutes,
                source.ChangeDeadlineMinutes,
                source.MaxAdvanceDays);

            Dictionary<string, Specialization> specializations = seed.Specializations.ToDictionary(
                specialization => specialization.Code,
                specialization => new Specialization(category.Id, specialization.Code, specialization.Name.ToText()));

            _dbContext.Categories.Add(category);
            _dbContext.Specializations.AddRange(specializations.Values);

            for (int i = 0; i < seed.Organizations.Count; i++)
            {
                AddOrganization(category, specializations, seed.Organizations[i]);
            }
        }

        private void AddOrganization(
            ServiceCategory category,
            Dictionary<string, Specialization> specializations,
            OrganizationSeed seed)
        {
            var organization = new Organization(
                category.Id,
                seed.Name.ToText(),
                seed.Address.ToText(),
                seed.TimeZoneId,
                seed.CurrencyCode);
            _dbContext.Organizations.Add(organization);

            _dbContext.Services.AddRange(seed.Services.Select(service => new ServiceOffering(
                organization.Id,
                specializations[service.Specialization].Id,
                service.Name.ToText(),
                service.Description?.ToText(),
                service.DurationMinutes,
                service.Price)));

            for (int i = 0; i < seed.Specialists.Count; i++)
            {
                SpecialistSeed source = seed.Specialists[i];
                var specialist = new Specialist(
                    organization.Id,
                    specializations[source.Specialization].Id,
                    source.FullName.ToText(),
                    source.Bio?.ToText());

                specialist.SetWorkingHours(source.Schedule.SelectMany(schedule => schedule.Days.Select(
                    day => new WorkingInterval(day, schedule.StartTime, schedule.EndTime))));

                _dbContext.Specialists.Add(specialist);
            }
        }
    }
}
