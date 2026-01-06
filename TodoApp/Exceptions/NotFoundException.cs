namespace TodoApp.Exceptions;

/// <summary>
/// Exception thrown when a command references a non-existent entity.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }

    public NotFoundException(string message, Exception innerException) 
        : base(message, innerException)
    {
    }
}
