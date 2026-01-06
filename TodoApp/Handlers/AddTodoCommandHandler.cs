using Blazored.LocalStorage;
using MediatR;
using TodoApp.Commands;
using TodoApp.Exceptions;
using TodoApp.Models;

namespace TodoApp.Handlers;

public class AddTodoCommandHandler : IRequestHandler<AddTodoCommand, Guid>
{
    private readonly ILocalStorageService _localStorage;
    
    public AddTodoCommandHandler(ILocalStorageService localStorage)
    {
        _localStorage = localStorage;
    }
    
    public async Task<Guid> Handle(AddTodoCommand request, CancellationToken cancellationToken)
    {
        // Validate
        var validationResult = TodoItemValidator.Validate(request.Description);
        if (!validationResult.IsSuccess)
            throw new ValidationException(validationResult.Message!);
        
        // Create todo
        var todo = new TodoItem
        {
            Id = Guid.NewGuid(),
            Description = validationResult.SanitizedValue!,
            IsComplete = false,
            CreatedAt = DateTime.UtcNow
        };
        
        // Load, add, save
        var todos = await _localStorage.GetItemAsync<List<TodoItem>>("todos", cancellationToken) ?? new();
        todos.Add(todo);
        await _localStorage.SetItemAsync("todos", todos, cancellationToken);
        
        return todo.Id;
    }
}
