namespace TodoApp.Exceptions;

/// <summary>
/// Exception thrown when user input fails validation rules.
/// </summary>
public class ValidationException : Exception
{
    public ValidationException(string message) : base(message)
    {
    }

    public ValidationException(string message, Exception innerException) 
        : base(message, innerException)
    {
    }
}
