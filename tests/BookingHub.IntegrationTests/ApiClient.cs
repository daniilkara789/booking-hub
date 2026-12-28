using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using BookingHub.Application.Auth;
using BookingHub.Application.Bookings;
using BookingHub.Application.Catalog;
using BookingHub.Application.Scheduling;
using Xunit;

namespace BookingHub.IntegrationTests
{
    /// <summary>
    /// Typed calls of the API on behalf of one user
    /// </summary>
    public sealed class ApiClient
    {
        private const string PASSWORD = "Password123";

        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter() }
        };

        private readonly HttpClient _httpClient;

        private ApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public static ApiClient CreateAnonymous(ApiFactory factory, string? language = null)
        {
            HttpClient httpClient = factory.CreateClient();

            if (language is not null)
            {
                httpClient.DefaultRequestHeaders.Add("Accept-Language", language);
            }

            return new ApiClient(httpClient);
        }

        public static async Task<ApiClient> CreateCustomerAsync(ApiFactory factory)
        {
            ApiClient client = CreateAnonymous(factory);
            await client.AuthenticateAsync("/api/auth/register", new RegisterRequest
            {
                Email = $"{Guid.NewGuid():N}@test.local",
                Password = PASSWORD,
                FullName = "Test Customer"
            });

            return client;
        }

        public static async Task<ApiClient> CreateAdministratorAsync(ApiFactory factory)
        {
            ApiClient client = CreateAnonymous(factory);
            await client.AuthenticateAsync("/api/auth/login", new LoginRequest
            {
                Email = ApiFactory.ADMIN_EMAIL,
                Password = ApiFactory.ADMIN_PASSWORD
            });

            return client;
        }

        public async Task<T> GetAsync<T>(string url, HttpStatusCode expectedStatus = HttpStatusCode.OK)
        {
            using HttpResponseMessage response = await _httpClient.GetAsync(url);

            return await ReadAsync<T>(response, expectedStatus);
        }

        public async Task<T> PostAsync<T>(string url, object? body, HttpStatusCode expectedStatus)
        {
            using HttpResponseMessage response = await _httpClient.PostAsJsonAsync(url, body, _jsonOptions);

            return await ReadAsync<T>(response, expectedStatus);
        }

        public async Task<HttpStatusCode> GetStatusAsync(string url)
        {
            using HttpResponseMessage response = await _httpClient.GetAsync(url);

            return response.StatusCode;
        }

        public async Task<HttpStatusCode> PostStatusAsync(string url, object? body)
        {
            using HttpResponseMessage response = await _httpClient.PostAsJsonAsync(url, body, _jsonOptions);

            return response.StatusCode;
        }

        public async Task<HttpStatusCode> PutStatusAsync(string url, object? body)
        {
            using HttpResponseMessage response = await _httpClient.PutAsJsonAsync(url, body, _jsonOptions);

            return response.StatusCode;
        }

        /// <summary>
        /// Finds the first specialist and the first service of the given type
        /// </summary>
        /// <param name="categoryCode">Code of the category</param>
        /// <param name="specializationCode">Code of the specialization</param>
        public async Task<(Guid SpecialistId, ServiceResponse Service)> FindOfferAsync(
            string categoryCode,
            string specializationCode)
        {
            List<OrganizationResponse> organizations =
                await GetAsync<List<OrganizationResponse>>($"/api/organizations?category={categoryCode}");
            string organizationUrl = $"/api/organizations/{organizations[0].Id}";
            List<SpecialistResponse> specialists =
                await GetAsync<List<SpecialistResponse>>($"{organizationUrl}/specialists?specialization={specializationCode}");
            List<ServiceResponse> services =
                await GetAsync<List<ServiceResponse>>($"{organizationUrl}/services?specialization={specializationCode}");

            return (specialists[0].Id, services[0]);
        }

        public async Task<List<SlotResponse>> GetSlotsAsync(Guid specialistId, Guid serviceId, DateOnly date)
        {
            return await GetAsync<List<SlotResponse>>(
                $"/api/specialists/{specialistId}/slots?serviceId={serviceId}&date={date:yyyy-MM-dd}");
        }

        /// <summary>
        /// Returns free slots of the nearest working day which is at least three days ahead
        /// </summary>
        /// <param name="specialistId">Specialist</param>
        /// <param name="serviceId">Service</param>
        public async Task<List<SlotResponse>> FindSlotsAsync(Guid specialistId, Guid serviceId)
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow);

            for (int i = 3; i < 14; i++)
            {
                List<SlotResponse> slots = await GetSlotsAsync(specialistId, serviceId, today.AddDays(i));

                if (slots.Count > 0)
                {
                    return slots;
                }
            }

            throw new InvalidOperationException("The specialist has no free slots.");
        }

        public async Task<BookingResponse> BookAsync(Guid specialistId, Guid serviceId, DateTimeOffset startsAt)
        {
            return await PostAsync<BookingResponse>(
                "/api/bookings",
                new CreateBookingRequest { SpecialistId = specialistId, ServiceId = serviceId, StartsAt = startsAt },
                HttpStatusCode.Created);
        }

        private static async Task<T> ReadAsync<T>(HttpResponseMessage response, HttpStatusCode expectedStatus)
        {
            string content = await response.Content.ReadAsStringAsync();
            Assert.True(response.StatusCode == expectedStatus, $"{(int)response.StatusCode}: {content}");

            return JsonSerializer.Deserialize<T>(content, _jsonOptions)!;
        }

        private async Task AuthenticateAsync(string url, object body)
        {
            AuthResponse response = await PostAsync<AuthResponse>(url, body, HttpStatusCode.OK);
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", response.AccessToken);
        }
    }
}
