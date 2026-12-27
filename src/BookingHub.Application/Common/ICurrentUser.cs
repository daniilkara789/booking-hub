using System;

namespace BookingHub.Application.Common
{
    public interface ICurrentUser
    {
        Guid Id { get; }
        bool IsAdministrator { get; }
    }
}
