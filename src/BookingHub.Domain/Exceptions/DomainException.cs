using System;

namespace BookingHub.Domain.Exceptions
{
    /// <summary>
    /// Base type for the expected errors which are safe to show to the client
    /// </summary>
    public abstract class DomainException : Exception
    {
        protected DomainException(string message, Exception? innerException = null)
            : base(message, innerException)
        {
        }
    }
}
