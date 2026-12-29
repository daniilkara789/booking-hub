using BookingHub.Contracts.Bookings;
using FluentValidation;

namespace BookingHub.Application.Bookings
{
    public sealed class BookingListRequestValidator : AbstractValidator<BookingListRequest>
    {
        private const int MAX_PAGE = 100_000;
        private const int MAX_PAGE_SIZE = 100;

        public BookingListRequestValidator()
        {
            RuleFor(request => request.Status).IsInEnum();
            RuleFor(request => request.Page).InclusiveBetween(1, MAX_PAGE);
            RuleFor(request => request.PageSize).InclusiveBetween(1, MAX_PAGE_SIZE);
        }
    }
}
