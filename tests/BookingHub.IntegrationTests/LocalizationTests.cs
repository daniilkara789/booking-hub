using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using BookingHub.Application.Auth;
using BookingHub.Application.Bookings;
using BookingHub.Application.Catalog;
using BookingHub.Application.Scheduling;
using Xunit;

namespace BookingHub.IntegrationTests
{
    public sealed class LocalizationTests : IClassFixture<ApiFactory>
    {
        private const string CLINIC_CODE = "private-clinic";
        private const string UNKNOWN_ORGANIZATION_URL = "/api/organizations/11111111-1111-1111-1111-111111111111/services";

        private readonly ApiFactory _factory;

        public LocalizationTests(ApiFactory factory)
        {
            _factory = factory;
        }

        [Theory]
        [InlineData("en", false)]
        [InlineData("en-US,en;q=0.9,ru;q=0.8", false)]
        [InlineData("ru", true)]
        [InlineData("fr", true)]
        [InlineData(null, true)]
        public async Task CatalogIsReturnedInTheRequestedLanguageAsync(string? language, bool isRussian)
        {
            ApiClient client = ApiClient.CreateAnonymous(_factory, language);

            List<CategoryResponse> categories = await client.GetAsync<List<CategoryResponse>>("/api/categories");
            List<OrganizationResponse> organizations =
                await client.GetAsync<List<OrganizationResponse>>("/api/organizations");

            Assert.All(categories, category => Assert.Equal(isRussian, HasCyrillic(category.Name)));
            Assert.All(
                categories.SelectMany(category => category.Specializations),
                specialization => Assert.Equal(isRussian, HasCyrillic(specialization.Name)));

            for (int i = 0; i < organizations.Count; i++)
            {
                string url = $"/api/organizations/{organizations[i].Id}";
                List<ServiceResponse> services = await client.GetAsync<List<ServiceResponse>>($"{url}/services");
                List<SpecialistResponse> specialists = await client.GetAsync<List<SpecialistResponse>>($"{url}/specialists");

                Assert.Equal(isRussian, HasCyrillic(organizations[i].Name));
                Assert.Equal(isRussian, HasCyrillic(organizations[i].Address));
                Assert.All(services, service => Assert.Equal(isRussian, HasCyrillic(service.Name)));
                Assert.All(
                    services.Where(service => service.Description is not null),
                    service => Assert.Equal(isRussian, HasCyrillic(service.Description!)));
                Assert.All(specialists, specialist => Assert.Equal(isRussian, HasCyrillic(specialist.FullName)));
                Assert.All(specialists, specialist => Assert.Equal(isRussian, HasCyrillic(specialist.Bio!)));
            }
        }

        [Fact]
        public async Task QueryParameterIsStrongerThanTheHeaderAsync()
        {
            ApiClient client = ApiClient.CreateAnonymous(_factory, "ru");

            List<CategoryResponse> categories = await client.GetAsync<List<CategoryResponse>>("/api/categories?culture=en");

            Assert.All(categories, category => Assert.False(HasCyrillic(category.Name)));
        }

        [Theory]
        [InlineData("en", false)]
        [InlineData("ru", true)]
        public async Task ErrorsAreReturnedInTheRequestedLanguageAsync(string language, bool isRussian)
        {
            ApiClient client = ApiClient.CreateAnonymous(_factory, language);

            JsonElement notFound = await client.GetAsync<JsonElement>(UNKNOWN_ORGANIZATION_URL, HttpStatusCode.NotFound);
            JsonElement unauthorized = await client.GetAsync<JsonElement>("/api/bookings", HttpStatusCode.Unauthorized);
            JsonElement invalid = await client.PostAsync<JsonElement>(
                "/api/auth/register", new RegisterRequest(), HttpStatusCode.BadRequest);

            Assert.Equal("OrganizationNotFound", notFound.GetProperty("code").GetString());
            Assert.Equal(isRussian, HasCyrillic(notFound.GetProperty("detail").GetString()!));
            Assert.Equal(isRussian, HasCyrillic(notFound.GetProperty("title").GetString()!));
            Assert.Equal(isRussian, HasCyrillic(unauthorized.GetProperty("title").GetString()!));
            Assert.Equal(isRussian, HasCyrillic(invalid.GetProperty("title").GetString()!));
            Assert.Equal(
                isRussian,
                HasCyrillic(invalid.GetProperty("errors").GetProperty("Email")[0].GetString()!));
        }

        [Fact]
        public async Task BookingIsReadInAnyLanguageAsync()
        {
            ApiClient customer = await ApiClient.CreateCustomerAsync(_factory);
            (Guid specialistId, ServiceResponse service) = await customer.FindOfferAsync(CLINIC_CODE, "neurologist");
            List<SlotResponse> slots = await customer.FindSlotsAsync(specialistId, service.Id);
            BookingResponse booking = await customer.BookAsync(specialistId, service.Id, slots[0].StartsAt);
            string url = $"/api/bookings/{booking.Id}";

            BookingResponse english = await customer.GetAsync<BookingResponse>($"{url}?culture=en");
            BookingResponse russian = await customer.GetAsync<BookingResponse>($"{url}?culture=ru");

            Assert.False(HasCyrillic(english.ServiceName + english.SpecialistName + english.OrganizationName + english.Address));
            Assert.True(HasCyrillic(russian.ServiceName));
            Assert.True(HasCyrillic(russian.SpecialistName));
        }

        private static bool HasCyrillic(string text)
        {
            return text.Any(symbol => symbol is >= '\u0400' and <= '\u04FF');
        }
    }
}
