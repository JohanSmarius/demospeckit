using MediatR;
using TodoApp.Models;

namespace TodoApp.Queries;

/// <summary>
/// Query to retrieve all todo items.
/// </summary>
public record GetAllTodosQuery : IRequest<IReadOnlyList<TodoItem>>;
