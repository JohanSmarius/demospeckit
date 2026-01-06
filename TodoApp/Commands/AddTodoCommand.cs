using MediatR;

namespace TodoApp.Commands;

/// <summary>
/// Command to add a new todo item to the list.
/// </summary>
/// <param name="Description">The task description (1-500 characters, trimmed)</param>
public record AddTodoCommand(string Description) : IRequest<Guid>;
