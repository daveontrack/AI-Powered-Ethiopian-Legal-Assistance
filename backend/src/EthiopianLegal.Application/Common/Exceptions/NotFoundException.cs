namespace EthiopianLegal.Application.Common.Exceptions;

/// <summary>
/// Raised when a requested resource does not exist. The API maps it to HTTP 404.
/// </summary>
public class NotFoundException : Exception
{
    /// <summary>Initializes a new instance with a message.</summary>
    public NotFoundException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance for a named resource.</summary>
    public NotFoundException(string resource, object identifier)
        : base($"{resource} '{identifier}' was not found.")
    {
    }
}
