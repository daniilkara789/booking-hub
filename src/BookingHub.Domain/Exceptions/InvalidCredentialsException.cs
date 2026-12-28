using System;

namespace BookingHub.Domain.Exceptions
{
    public sealed class InvalidCredentialsException : DomainException
    {
        public InvalidCredentialsException()
            : base(ErrorCode.InvalidCredentials, Array.Empty<object>())
        {
        }
    }
}
