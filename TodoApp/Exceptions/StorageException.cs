namespace TodoApp.Exceptions;

/// <summary>
/// Exception thrown when LocalStorage operation fails.
/// </summary>
public class StorageException : Exception
{
    public StorageException(string message) : base(message)
    {
    }

    public StorageException(string message, Exception innerException) 
        : base(message, innerException)
    {
    }
}
