using Blazored.LocalStorage;
using MediatR;
using TodoApp.Commands;
using TodoApp.Exceptions;
using TodoApp.Models;

namespace TodoApp.Handlers;

public class CompleteTodoCommandHandler : IRequestHandler<CompleteTodoCommand, Unit>
{
    private readonly ILocalStorageService _localStorage;

    public CompleteTodoCommandHandler(ILocalStorageService localStorage)
    {
        _localStorage = localStorage;
    }

    public async Task<Unit> Handle(CompleteTodoCommand request, CancellationToken cancellationToken)
    {
        var todos = await _localStorage.GetItemAsync<List<TodoItem>>("todos", cancellationToken) ?? new List<TodoItem>();
        
        var todo = todos.FirstOrDefault(t => t.Id == request.Id);
        if (todo == null)
        {
            throw new NotFoundException($"Todo with ID {request.Id} not found");
        }
        
        // Update the todo's completion status
        var updatedTodo = todo with { IsComplete = request.IsComplete };
        var index = todos.IndexOf(todo);
        todos[index] = updatedTodo;
        
        await _localStorage.SetItemAsync("todos", todos, cancellationToken);
        
        return Unit.Value;
    }
}
