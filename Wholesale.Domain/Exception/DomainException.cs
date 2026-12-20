namespace Wholesale.Domain.Exception
{
    public class DomainException : FormatException
    {
        public DomainException(string message) : base(message)
        {
        }
    }
}
