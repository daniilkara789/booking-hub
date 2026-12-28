namespace BookingHub.Domain.Exceptions
{
    public sealed class BusinessRuleException : DomainException
    {
        public BusinessRuleException(ErrorCode code, params object[] arguments)
            : base(code, arguments)
        {
        }
    }
}
