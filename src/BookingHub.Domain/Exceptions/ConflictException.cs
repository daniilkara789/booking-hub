using System;

namespace BookingHub.Domain.Exceptions
{
    public sealed class ConflictException : DomainException
    {
        public ConflictException(ErrorCode code, Exception? innerException = null)
            : base(code, Array.Empty<object>(), innerException)
        {
        }
    }
}
