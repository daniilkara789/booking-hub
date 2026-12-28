using System;

namespace BookingHub.Domain.Exceptions
{
    /// <summary>
    /// Base type for the expected errors which are safe to show to the client
    /// </summary>
    public abstract class DomainException : Exception
    {
        public ErrorCode Code { get; }

        /// <summary>
        /// Values for the placeholders of the localized message
        /// </summary>
        public object[] Arguments { get; }

        protected DomainException(ErrorCode code, object[] arguments, Exception? innerException = null)
            : base(code.ToString(), innerException)
        {
            Code = code;
            Arguments = arguments;
        }
    }
}
