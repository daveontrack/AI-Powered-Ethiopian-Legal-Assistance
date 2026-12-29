namespace EthiopianLegal.Application.Common.Exceptions;

/// <summary>
/// Raised when a request fails input validation. The API maps it to HTTP 422
/// and returns the field errors in the ProblemDetails document.
/// </summary>
public class ValidationException : Exception
{
    public ValidationException()
        : this(new Dictionary<string, string[]>())
    {
    }

    public ValidationException(string field, string message)
        : this(new Dictionary<string, string[]> { [field] = [message] })
    {
    }

    public ValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = errors;
    }

    /// <summary>Gets the validation errors, grouped by field name.</summary>
    public IReadOnlyDictionary<string, string[]> Errors { get; }
}
