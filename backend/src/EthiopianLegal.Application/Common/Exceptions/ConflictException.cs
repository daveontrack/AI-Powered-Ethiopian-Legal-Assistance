namespace EthiopianLegal.Application.Common.Exceptions;

/// <summary>
/// Raised when a request conflicts with the current state or with an existing record.
/// The API maps it to HTTP 409.
/// </summary>
public class ConflictException : Exception
{
    /// <summary>Initializes a new instance with a message.</summary>
    public ConflictException(string message)
        : base(message)
    {
    }
}
