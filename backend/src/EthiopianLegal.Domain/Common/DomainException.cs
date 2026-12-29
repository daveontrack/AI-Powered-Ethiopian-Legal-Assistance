namespace EthiopianLegal.Domain.Common;

/// <summary>
/// Raised when a business rule is broken. The API maps it to HTTP 400.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message)
        : base(message)
    {
    }

    public DomainException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
