using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using BookingHub.Contracts.Auth;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;

namespace BookingHub.Web.Auth
{
    /// <summary>
    /// Keeps the token until the browser tab is closed. The role from the token only selects the interface,
    /// the rights are always checked by the API
    /// </summary>
    public sealed class SessionAuthenticationStateProvider : AuthenticationStateProvider
    {
        private const string STORAGE_KEY = "bookinghub.session";
        private const string EMAIL_CLAIM = "email";
        private const string ROLE_CLAIM = "role";
        private const string AUTHENTICATION_TYPE = "jwt";

        private static readonly AuthenticationState _anonymous =
            new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));

        private readonly IJSRuntime _jsRuntime;
        private readonly TimeProvider _timeProvider = TimeProvider.System;

        public SessionAuthenticationStateProvider(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            string? token = await GetTokenAsync();

            return token is null ? _anonymous : CreateState(token);
        }

        /// <summary>
        /// Returns the token, or null when the user is not signed in or the token has expired
        /// </summary>
        public async Task<string?> GetTokenAsync()
        {
            string? json = await _jsRuntime.InvokeAsync<string?>("sessionStorage.getItem", STORAGE_KEY);

            if (string.IsNullOrEmpty(json))
            {
                return null;
            }

            AuthResponse? session = JsonSerializer.Deserialize<AuthResponse>(json);

            return session is null || session.ExpiresAt <= _timeProvider.GetUtcNow() ? null : session.AccessToken;
        }

        public async Task SignInAsync(AuthResponse session)
        {
            await _jsRuntime.InvokeVoidAsync("sessionStorage.setItem", STORAGE_KEY, JsonSerializer.Serialize(session));
            NotifyAuthenticationStateChanged(Task.FromResult(CreateState(session.AccessToken)));
        }

        public async Task SignOutAsync()
        {
            await _jsRuntime.InvokeVoidAsync("sessionStorage.removeItem", STORAGE_KEY);
            NotifyAuthenticationStateChanged(Task.FromResult(_anonymous));
        }

        private static AuthenticationState CreateState(string token)
        {
            using JsonDocument payload = JsonDocument.Parse(DecodePayload(token));
            var claims = new List<Claim>
            {
                new Claim(EMAIL_CLAIM, payload.RootElement.GetProperty(EMAIL_CLAIM).GetString() ?? string.Empty),
                new Claim(ROLE_CLAIM, payload.RootElement.GetProperty(ROLE_CLAIM).GetString() ?? string.Empty)
            };

            return new AuthenticationState(
                new ClaimsPrincipal(new ClaimsIdentity(claims, AUTHENTICATION_TYPE, EMAIL_CLAIM, ROLE_CLAIM)));
        }

        private static byte[] DecodePayload(string token)
        {
            string payload = token.Split('.')[1].Replace('-', '+').Replace('_', '/');
            int paddedLength = (payload.Length + 3) / 4 * 4;

            return Convert.FromBase64String(payload.PadRight(paddedLength, '='));
        }
    }
}
