namespace TodoApp.Models;

/// <summary>
/// Validation result for todo item descriptions.
/// </summary>
public record ValidationResult(bool IsSuccess, string? Message, string? SanitizedValue)
{
    public static ValidationResult Success(string value) => new(true, null, value);
    public static ValidationResult Failure(string message) => new(false, message, null);
}

/// <summary>
/// Validates todo item properties.
/// </summary>
public static class TodoItemValidator
{
    private const int MaxDescriptionLength = 500;

    /// <summary>
    /// Validates a todo description.
    /// </summary>
    /// <param name="description">The description to validate</param>
    /// <returns>Validation result with sanitized value if successful</returns>
    public static ValidationResult Validate(string? description)
    {
        description = description?.Trim() ?? string.Empty;
        
        if (string.IsNullOrWhiteSpace(description))
        {
            return ValidationResult.Failure("Todo description cannot be empty");
        }
        
        if (description.Length > MaxDescriptionLength)
        {
            return ValidationResult.Failure($"Todo description cannot exceed {MaxDescriptionLength} characters");
        }
        
        return ValidationResult.Success(description);
    }
}
