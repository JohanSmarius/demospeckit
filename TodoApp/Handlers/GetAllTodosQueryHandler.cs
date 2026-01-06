using Blazored.LocalStorage;
using MediatR;
using TodoApp.Models;
using TodoApp.Queries;

namespace TodoApp.Handlers;

public class GetAllTodosQueryHandler : IRequestHandler<GetAllTodosQuery, IReadOnlyList<TodoItem>>
{
    private readonly ILocalStorageService _localStorage;
    
    public GetAllTodosQueryHandler(ILocalStorageService localStorage)
    {
        _localStorage = localStorage;
    }
    
    public async Task<IReadOnlyList<TodoItem>> Handle(GetAllTodosQuery request, CancellationToken cancellationToken)
    {
        var todos = await _localStorage.GetItemAsync<List<TodoItem>>("todos", cancellationToken) ?? new();
        return todos.OrderByDescending(t => t.CreatedAt).ToList();
    }
}
