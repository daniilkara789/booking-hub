namespace BookingHub.Domain.Exceptions
{
    /// <summary>
    /// Stable codes of the expected errors, the texts for every language are in the Messages resources
    /// </summary>
    public enum ErrorCode
    {
        InvalidCredentials,
        EmailAlreadyRegistered,
        CategoryNotFound,
        SpecializationNotFound,
        OrganizationNotFound,
        ServiceNotFound,
        SpecialistNotFound,
        BookingNotFound,
        SpecializationFromAnotherCategory,
        ServiceNotProvided,
        InvalidWorkingInterval,
        TimeNotInSchedule,
        TimeOutsideBookingWindow,
        TimeAlreadyTaken,
        VisitNotStarted,
        ChangeDeadlinePassed,
        BookingAlreadyCompleted,
        BookingAlreadyCancelled,
        RecordChanged,
        RecordAlreadyExists
    }
}
