using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using BookingHub.Contracts.Auth;
using BookingHub.Contracts.Bookings;
using BookingHub.Contracts.Catalog;
using BookingHub.Contracts.Common;
using BookingHub.Contracts.Scheduling;
using BookingHub.Domain.Enums;
using BookingHub.Web.Auth;
using BookingHub.Web.Localization;
using Microsoft.Extensions.Localization;

namespace BookingHub.Web.Api
{
    /// <summary>
    /// Typed access to the BookingHub API on behalf of the current user
    /// </summary>
    public sealed class ApiClient
    {
        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter() }
        };

        private readonly HttpClient _httpClient;
        private readonly SessionAuthenticationStateProvider _session;
        private readonly IStringLocalizer<UiText> _localizer;

        public ApiClient(
            HttpClient httpClient,
            SessionAuthenticationStateProvider session,
            IStringLocalizer<UiText> localizer)
        {
            _httpClient = httpClient;
            _session = session;
            _localizer = localizer;
        }

        public Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            return SendAsync<AuthResponse>(HttpMethod.Post, "api/auth/login", request);
        }

        public Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            return SendAsync<AuthResponse>(HttpMethod.Post, "api/auth/register", request);
        }

        public Task<List<CategoryResponse>> GetCategoriesAsync()
        {
            return SendAsync<List<CategoryResponse>>(HttpMethod.Get, "api/categories");
        }

        public Task<List<OrganizationResponse>> GetOrganizationsAsync(string? categoryCode = null)
        {
            string query = categoryCode is null ? string.Empty : $"?category={Uri.EscapeDataString(categoryCode)}";

            return SendAsync<List<OrganizationResponse>>(HttpMethod.Get, $"api/organizations{query}");
        }

        public Task<List<ServiceResponse>> GetServicesAsync(Guid organizationId)
        {
            return SendAsync<List<ServiceResponse>>(HttpMethod.Get, $"api/organizations/{organizationId}/services");
        }

        public Task<List<SpecialistResponse>> GetSpecialistsAsync(Guid organizationId)
        {
            return SendAsync<List<SpecialistResponse>>(HttpMethod.Get, $"api/organizations/{organizationId}/specialists");
        }

        public Task<List<SlotResponse>> GetSlotsAsync(Guid specialistId, Guid serviceId, DateOnly date)
        {
            string day = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            return SendAsync<List<SlotResponse>>(
                HttpMethod.Get,
                $"api/specialists/{specialistId}/slots?serviceId={serviceId}&date={day}");
        }

        public Task<PagedResponse<BookingResponse>> GetBookingsAsync(int page, Guid? organizationId, BookingStatus? status)
        {
            string query = $"?page={page}";

            if (organizationId.HasValue)
            {
                query += $"&organizationId={organizationId}";
            }

            if (status.HasValue)
            {
                query += $"&status={status}";
            }

            return SendAsync<PagedResponse<BookingResponse>>(HttpMethod.Get, $"api/bookings{query}");
        }

        public Task<BookingResponse> CreateBookingAsync(CreateBookingRequest request)
        {
            return SendAsync<BookingResponse>(HttpMethod.Post, "api/bookings", request);
        }

        public Task<BookingResponse> RescheduleBookingAsync(Guid bookingId, RescheduleBookingRequest request)
        {
            return SendAsync<BookingResponse>(HttpMethod.Post, $"api/bookings/{bookingId}/reschedule", request);
        }

        public Task<BookingResponse> CancelBookingAsync(Guid bookingId)
        {
            return SendAsync<BookingResponse>(HttpMethod.Post, $"api/bookings/{bookingId}/cancel");
        }

        public Task<BookingResponse> CompleteBookingAsync(Guid bookingId)
        {
            return SendAsync<BookingResponse>(HttpMethod.Post, $"api/bookings/{bookingId}/complete");
        }

        public Task<CreatedResponse> CreateCategoryAsync(CreateCategoryRequest request)
        {
            return SendAsync<CreatedResponse>(HttpMethod.Post, "api/admin/categories", request);
        }

        public Task<CreatedResponse> CreateSpecializationAsync(Guid categoryId, CreateSpecializationRequest request)
        {
            return SendAsync<CreatedResponse>(HttpMethod.Post, $"api/admin/categories/{categoryId}/specializations", request);
        }

        public Task<CreatedResponse> CreateOrganizationAsync(CreateOrganizationRequest request)
        {
            return SendAsync<CreatedResponse>(HttpMethod.Post, "api/admin/organizations", request);
        }

        public Task<CreatedResponse> CreateServiceAsync(Guid organizationId, CreateServiceRequest request)
        {
            return SendAsync<CreatedResponse>(HttpMethod.Post, $"api/admin/organizations/{organizationId}/services", request);
        }

        public Task<CreatedResponse> CreateSpecialistAsync(Guid organizationId, CreateSpecialistRequest request)
        {
            return SendAsync<CreatedResponse>(HttpMethod.Post, $"api/admin/organizations/{organizationId}/specialists", request);
        }

        public Task<List<WorkingIntervalDto>> GetWorkingHoursAsync(Guid specialistId)
        {
            return SendAsync<List<WorkingIntervalDto>>(HttpMethod.Get, $"api/admin/specialists/{specialistId}/working-hours");
        }

        public async Task SetWorkingHoursAsync(Guid specialistId, SetWorkingHoursRequest request)
        {
            using HttpResponseMessage response = await SendCoreAsync(
                HttpMethod.Put,
                $"api/admin/specialists/{specialistId}/working-hours",
                request);
        }

        private async Task<T> SendAsync<T>(HttpMethod method, string url, object? body = null)
        {
            using HttpResponseMessage response = await SendCoreAsync(method, url, body);

            return await response.Content.ReadFromJsonAsync<T>(_jsonOptions)
                ?? throw new ApiException(_localizer["UnknownError"]);
        }

        private async Task<HttpResponseMessage> SendCoreAsync(HttpMethod method, string url, object? body)
        {
            string? token = await _session.GetTokenAsync();
            using var request = new HttpRequestMessage(method, url);
            request.Headers.AcceptLanguage.ParseAdd(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);

            if (token is not null)
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            if (body is not null)
            {
                request.Content = JsonContent.Create(body, body.GetType(), options: _jsonOptions);
            }

            HttpResponseMessage response = await SendOverNetworkAsync(request);

            if (response.IsSuccessStatusCode)
            {
                return response;
            }

            using (response)
            {
                string message = await ReadErrorAsync(response);

                // a request without a valid session means that the token has expired
                if (response.StatusCode == HttpStatusCode.Unauthorized && !url.StartsWith("api/auth", StringComparison.Ordinal))
                {
                    await _session.SignOutAsync();
                }

                throw new ApiException(message);
            }
        }

        private async Task<HttpResponseMessage> SendOverNetworkAsync(HttpRequestMessage request)
        {
            try
            {
                return await _httpClient.SendAsync(request);
            }
            catch (HttpRequestException exception)
            {
                throw new ApiException(_localizer["NetworkError"], exception);
            }
        }

        private async Task<string> ReadErrorAsync(HttpResponseMessage response)
        {
            ApiProblem? problem = null;

            try
            {
                problem = await response.Content.ReadFromJsonAsync<ApiProblem>(_jsonOptions);
            }
            catch (JsonException)
            {
                // the response is not from the API, for example an error page of a proxy
            }

            if (problem?.Errors is not null && problem.Errors.Count > 0)
            {
                return string.Join(" ", problem.Errors.Values.SelectMany(messages => messages));
            }

            return problem?.Detail ?? problem?.Title ?? _localizer["UnknownError"];
        }
    }
}
