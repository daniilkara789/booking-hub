using System;
using BookingHub.Domain.Enums;

namespace BookingHub.Application.Bookings
{
    public sealed record BookingListRequest
    {
        private const int DEFAULT_PAGE_SIZE = 20;

        public Guid? OrganizationId { get; init; }
        public BookingStatus? Status { get; init; }
        public int Page { get; init; } = 1;
        public int PageSize { get; init; } = DEFAULT_PAGE_SIZE;
    }
}
