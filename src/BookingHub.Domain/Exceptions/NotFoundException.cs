using System;

namespace BookingHub.Domain.Exceptions
{
    public sealed class NotFoundException : DomainException
    {
        public NotFoundException(ErrorCode code, Guid id)
            : base(code, new object[] { id })
        {
        }
    }
}
