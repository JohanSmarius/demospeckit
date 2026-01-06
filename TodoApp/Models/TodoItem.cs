namespace TodoApp.Models;

/// <summary>
/// Represents a single todo item in the user's task list.
/// </summary>
public record TodoItem
{
    /// <summary>
    /// Unique identifier for this todo item.
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// The task description text.
    /// </summary>
    public required string Description { get; init; }

    /// <summary>
    /// Indicates whether the task has been completed.
    /// </summary>
    public required bool IsComplete { get; init; }

    /// <summary>
    /// UTC timestamp when the todo was created.
    /// </summary>
    public required DateTime CreatedAt { get; init; }
}
