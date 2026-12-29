using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using BookingHub.Contracts.Catalog;
using BookingHub.Contracts.Localization;
using BookingHub.Contracts.Scheduling;
using Xunit;

namespace BookingHub.IntegrationTests
{
    public sealed class CatalogTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public CatalogTests(ApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task CatalogContainsBarbershopAndClinicAsync()
        {
            ApiClient client = ApiClient.CreateAnonymous(_factory);

            List<CategoryResponse> categories = await client.GetAsync<List<CategoryResponse>>("/api/categories");

            CategoryResponse clinic = Assert.Single(categories, category => category.Code == "private-clinic");
            Assert.Contains(categories, category => category.Code == "barbershop");
            Assert.Equal(7, clinic.Specializations.Count);
        }

        [Theory]
        [InlineData("barbershop", "barber")]
        [InlineData("barbershop", "colorist")]
        [InlineData("private-clinic", "therapist")]
        [InlineData("private-clinic", "cardiologist")]
        [InlineData("private-clinic", "neurologist")]
        [InlineData("private-clinic", "dermatologist")]
        [InlineData("private-clinic", "ophthalmologist")]
        [InlineData("private-clinic", "dentist")]
        [InlineData("private-clinic", "pediatrician")]
        public async Task EverySpecializationCanBeBookedAsync(string category, string specialization)
        {
            ApiClient customer = await ApiClient.CreateCustomerAsync(_factory);
            (Guid specialistId, ServiceResponse service) = await customer.FindOfferAsync(category, specialization);
            List<SlotResponse> slots = await customer.FindSlotsAsync(specialistId, service.Id);

            await customer.BookAsync(specialistId, service.Id, slots[0].StartsAt);
        }

        [Fact]
        public async Task AdministratorCanAddNewLineOfBusinessAsync()
        {
            ApiClient admin = await ApiClient.CreateAdministratorAsync(_factory);

            Guid categoryId = await CreateAsync(admin, "/api/admin/categories", new CreateCategoryRequest
            {
                Code = "car-service",
                Name = new LocalizedTextDto { Ru = "Car service" },
                SlotStepMinutes = 60,
                MinLeadTimeMinutes = 0,
                ChangeDeadlineMinutes = 0,
                MaxAdvanceDays = 30
            });
            Guid specializationId = await CreateAsync(
                admin,
                $"/api/admin/categories/{categoryId}/specializations",
                new CreateSpecializationRequest { Code = "mechanic", Name = new LocalizedTextDto { Ru = "Mechanic" } });
            Guid organizationId = await CreateAsync(admin, "/api/admin/organizations", new CreateOrganizationRequest
            {
                CategoryId = categoryId,
                Name = new LocalizedTextDto { Ru = "Garage" },
                Address = new LocalizedTextDto { Ru = "Example street, 1" },
                TimeZoneId = "Asia/Yekaterinburg",
                CurrencyCode = "RUB"
            });
            Guid serviceId = await CreateAsync(
                admin,
                $"/api/admin/organizations/{organizationId}/services",
                new CreateServiceRequest
                {
                    SpecializationId = specializationId,
                    Name = new LocalizedTextDto { Ru = "Oil change" },
                    DurationMinutes = 60,
                    Price = 1000m
                });
            Guid specialistId = await CreateAsync(
                admin,
                $"/api/admin/organizations/{organizationId}/specialists",
                new CreateSpecialistRequest
                {
                    SpecializationId = specializationId,
                    FullName = new LocalizedTextDto { Ru = "Mechanic" }
                });

            var workingHours = new SetWorkingHoursRequest
            {
                Intervals = Enum.GetValues<DayOfWeek>()
                    .Select(day => new WorkingIntervalDto { DayOfWeek = day, StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(12, 0) })
                    .ToList()
            };
            string workingHoursUrl = $"/api/admin/specialists/{specialistId}/working-hours";
            Assert.Equal(HttpStatusCode.NoContent, await admin.PutStatusAsync(workingHoursUrl, workingHours));

            // the second call replaces the schedule instead of extending it
            Assert.Equal(HttpStatusCode.NoContent, await admin.PutStatusAsync(workingHoursUrl, workingHours));

            List<WorkingIntervalDto> savedHours = await admin.GetAsync<List<WorkingIntervalDto>>(workingHoursUrl);
            Assert.Equal(workingHours.Intervals, savedHours);

            List<SlotResponse> slots = await admin.FindSlotsAsync(specialistId, serviceId);
            Assert.Equal(3, slots.Count);
            Assert.Equal(TimeSpan.FromHours(5), slots[0].StartsAt.Offset);
            Assert.Equal(9, slots[0].StartsAt.Hour);
        }

        [Fact]
        public async Task CustomerCanNotChangeTheCatalogAsync()
        {
            ApiClient anonymous = ApiClient.CreateAnonymous(_factory);
            ApiClient customer = await ApiClient.CreateCustomerAsync(_factory);
            var request = new CreateCategoryRequest { Code = "x", Name = new LocalizedTextDto { Ru = "x" }, SlotStepMinutes = 30, MaxAdvanceDays = 1 };

            Assert.Equal(HttpStatusCode.Unauthorized, await anonymous.PostStatusAsync("/api/admin/categories", request));
            Assert.Equal(HttpStatusCode.Forbidden, await customer.PostStatusAsync("/api/admin/categories", request));
        }

        private static async Task<Guid> CreateAsync(ApiClient client, string url, object request)
        {
            CreatedResponse response = await client.PostAsync<CreatedResponse>(url, request, HttpStatusCode.Created);

            return response.Id;
        }
    }
}
