using System;
using System.Security.Claims;
using BookingHub.Application.Common;
using BookingHub.Domain.Enums;
using BookingHub.Infrastructure.Auth;
using Microsoft.AspNetCore.Http;

namespace BookingHub.Api.Auth
{
    public sealed class HttpCurrentUser : ICurrentUser
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public Guid Id { get { return GetId(); } }
        public bool IsAdministrator { get { return GetPrincipal().IsInRole(nameof(UserRole.Administrator)); } }

        public HttpCurrentUser(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private Guid GetId()
        {
            string? value = GetPrincipal().FindFirstValue(ClaimNames.USER_ID);

            if (!Guid.TryParse(value, out Guid id))
            {
                throw new InvalidOperationException("The request is not authenticated.");
            }

            return id;
        }

        private ClaimsPrincipal GetPrincipal()
        {
            return _httpContextAccessor.HttpContext?.User
                ?? throw new InvalidOperationException("There is no active HTTP request.");
        }
    }
}
