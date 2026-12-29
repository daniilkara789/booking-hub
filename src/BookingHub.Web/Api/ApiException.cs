using System;

namespace BookingHub.Web.Api
{
    /// <summary>
    /// Error with a message which can be shown to the user
    /// </summary>
    public sealed class ApiException : Exception
    {
        public ApiException(string message, Exception? innerException = null)
            : base(message, innerException)
        {
        }
    }
}
