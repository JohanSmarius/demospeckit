# CQRS Contracts: Todo Application

**Feature**: Basic Todo Application  
**Date**: 2026-01-06  
**Branch**: `001-todo-app`

## Overview

This document defines the Command and Query contracts for the Todo Application following CQRS pattern. Since this is a client-side Blazor WebAssembly application without HTTP APIs, these contracts represent MediatR requests rather than REST endpoints.

---

## Commands

Commands represent operations that modify application state. They follow the CQRS principle of separating writes from reads.

### AddTodoCommand

**Purpose**: Create a new todo item

**Request**:
```csharp
namespace TodoApp.Commands;

/// <summary>
/// Command to add a new todo item to the list.
/// </summary>
/// <param name="Description">The task description (1-500 characters, trimmed)</param>
public record AddTodoCommand(string Description) : IRequest<Guid>;
```

**Response**:
```csharp
Guid // The ID of the newly created todo item
```

**Validation Rules**:
- Description: Required, 1-500 characters after trimming
- Description: Cannot be empty or whitespace-only
- Description: Leading/trailing whitespace automatically trimmed

**Exceptions**:
- `ValidationException`: Description is invalid
- `StorageException`: LocalStorage operation failed

**Side Effects**:
- New TodoItem added to in-memory list
- Updated list persisted to LocalStorage
- Storage event triggered (notifies other tabs)

**Example Usage**:
```csharp
var todoId = await _mediator.Send(new AddTodoCommand("Buy groceries"));
```

---

### CompleteTodoCommand

**Purpose**: Mark a todo item as complete or incomplete

**Request**:
```csharp
namespace TodoApp.Commands;

/// <summary>
/// Command to toggle the completion status of a todo item.
/// </summary>
/// <param name="Id">The unique identifier of the todo item</param>
/// <param name="IsComplete">True to mark complete, false to mark incomplete</param>
public record CompleteTodoCommand(Guid Id, bool IsComplete) : IRequest;
```

**Response**:
```csharp
Unit // MediatR's void equivalent
```

**Validation Rules**:
- Id: Must reference an existing todo item

**Exceptions**:
- `NotFoundException`: Todo with specified ID does not exist
- `StorageException`: LocalStorage operation failed

**Side Effects**:
- TodoItem's IsComplete property updated in-memory
- Updated list persisted to LocalStorage
- Storage event triggered (notifies other tabs)

**Example Usage**:
```csharp
// Mark as complete
await _mediator.Send(new CompleteTodoCommand(todoId, isComplete: true));

// Mark as incomplete (toggle back)
await _mediator.Send(new CompleteTodoCommand(todoId, isComplete: false));
```

---

### DeleteTodoCommand

**Purpose**: Permanently remove a todo item from the list

**Request**:
```csharp
namespace TodoApp.Commands;

/// <summary>
/// Command to delete a todo item permanently.
/// </summary>
/// <param name="Id">The unique identifier of the todo item to delete</param>
public record DeleteTodoCommand(Guid Id) : IRequest;
```

**Response**:
```csharp
Unit // MediatR's void equivalent
```

**Validation Rules**:
- Id: Must reference an existing todo item

**Exceptions**:
- `NotFoundException`: Todo with specified ID does not exist
- `StorageException`: LocalStorage operation failed

**Side Effects**:
- TodoItem removed from in-memory list
- Updated list persisted to LocalStorage
- Storage event triggered (notifies other tabs)
- **No undo capability** (permanent deletion per spec)

**Example Usage**:
```csharp
await _mediator.Send(new DeleteTodoCommand(todoId));
```

---

## Queries

Queries represent read-only operations that return data without modifying state.

### GetAllTodosQuery

**Purpose**: Retrieve all todo items from storage

**Request**:
```csharp
namespace TodoApp.Queries;

/// <summary>
/// Query to retrieve all todo items.
/// </summary>
public record GetAllTodosQuery : IRequest<IReadOnlyList<TodoItem>>;
```

**Response**:
```csharp
IReadOnlyList<TodoItem> // Sorted by CreatedAt descending (newest first)
```

**Filtering**: None (returns all todos)

**Sorting**: Always sorted by CreatedAt descending (newest first)

**Pagination**: Not implemented (maximum 100 todos per FR-008)

**Exceptions**:
- `StorageException`: LocalStorage operation failed

**Side Effects**: None (read-only operation)

**Example Usage**:
```csharp
var todos = await _mediator.Send(new GetAllTodosQuery());
```

**Performance Characteristics**:
- Reads from LocalStorage (not cached in query handler)
- Expected response time: <50ms for 100 todos
- Should be called sparingly (cache result in component state)

---

## Handler Interfaces

All command and query handlers implement MediatR's `IRequestHandler<TRequest, TResponse>` interface.

### Command Handler Pattern

```csharp
using MediatR;
using TodoApp.Commands;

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
        // Implementation details in data-model.md
    }
}
```

### Query Handler Pattern

```csharp
using MediatR;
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
        // Implementation details in data-model.md
    }
}
```

---

## Exception Types

### ValidationException

**When Thrown**: User input fails validation rules

**Properties**:
- `Message`: Human-readable error message for UI display
- `Errors`: Dictionary of field-level errors (optional)

**Example**:
```csharp
throw new ValidationException("Todo description cannot be empty");
```

### NotFoundException

**When Thrown**: Command references non-existent entity

**Properties**:
- `Message`: Human-readable error message
- `EntityType`: Type name of missing entity (e.g., "TodoItem")
- `EntityId`: ID of missing entity

**Example**:
```csharp
throw new NotFoundException($"Todo with ID {id} not found");
```

### StorageException

**When Thrown**: LocalStorage operation fails

**Properties**:
- `Message`: Human-readable error message
- `InnerException`: Original exception from LocalStorage API

**Example**:
```csharp
throw new StorageException("LocalStorage is disabled or unavailable", ex);
```

---

## CQRS Principles Compliance

### ✅ Command-Query Separation
- Commands (AddTodo, CompleteTodo, DeleteTodo) modify state and return minimal data
- Query (GetAllTodos) reads state and never modifies

### ✅ Single Responsibility
- Each command/query has one clear purpose
- Handlers are focused and testable in isolation

### ✅ Immutability
- Request records are immutable (init-only properties)
- Handlers create new instances rather than mutating existing

### ✅ Explicit Intent
- Command/Query names clearly express user intent
- No ambiguous "Update" methods (use specific CompleteTodo, DeleteTodo)

### ✅ Dependency Injection
- All handlers receive dependencies via constructor
- Testable via interface mocking

---

## Testing Contracts

### Command Testing Example

```csharp
[Fact]
public async Task AddTodoCommand_ValidDescription_ReturnsTodoId()
{
    // Arrange
    var localStorage = new MockLocalStorageService();
    var handler = new AddTodoCommandHandler(localStorage);
    var command = new AddTodoCommand("Buy groceries");
    
    // Act
    var todoId = await handler.Handle(command, CancellationToken.None);
    
    // Assert
    todoId.Should().NotBeEmpty();
    localStorage.StoredTodos.Should().HaveCount(1);
    localStorage.StoredTodos[0].Description.Should().Be("Buy groceries");
}

[Fact]
public async Task AddTodoCommand_EmptyDescription_ThrowsValidationException()
{
    // Arrange
    var localStorage = new MockLocalStorageService();
    var handler = new AddTodoCommandHandler(localStorage);
    var command = new AddTodoCommand("   "); // Whitespace only
    
    // Act & Assert
    await handler.Invoking(h => h.Handle(command, CancellationToken.None))
        .Should().ThrowAsync<ValidationException>()
        .WithMessage("*cannot be empty*");
}
```

### Query Testing Example

```csharp
[Fact]
public async Task GetAllTodosQuery_ReturnsAllTodosSortedByNewest()
{
    // Arrange
    var localStorage = new MockLocalStorageService();
    await localStorage.SetItemAsync("todos", new List<TodoItem>
    {
        new() { Id = Guid.NewGuid(), Description = "Older", IsComplete = false, CreatedAt = DateTime.UtcNow.AddDays(-1) },
        new() { Id = Guid.NewGuid(), Description = "Newer", IsComplete = false, CreatedAt = DateTime.UtcNow }
    });
    var handler = new GetAllTodosQueryHandler(localStorage);
    var query = new GetAllTodosQuery();
    
    // Act
    var todos = await handler.Handle(query, CancellationToken.None);
    
    // Assert
    todos.Should().HaveCount(2);
    todos[0].Description.Should().Be("Newer"); // Newest first
    todos[1].Description.Should().Be("Older");
}
```

---

## Component Integration

### How Components Use Contracts

**TodoList.razor** (Parent component):
```csharp
@inject IMediator Mediator

private List<TodoItem> _todos = new();

protected override async Task OnInitializedAsync()
{
    // Query on load
    _todos = (await Mediator.Send(new GetAllTodosQuery())).ToList();
}

private async Task HandleTodoAdded()
{
    // Reload after command
    _todos = (await Mediator.Send(new GetAllTodosQuery())).ToList();
}
```

**TodoInput.razor** (Add component):
```csharp
@inject IMediator Mediator

private string _newTodoDescription = string.Empty;

private async Task AddTodo()
{
    try
    {
        await Mediator.Send(new AddTodoCommand(_newTodoDescription));
        _newTodoDescription = string.Empty;
        await OnTodoAdded.InvokeAsync(); // Notify parent to reload
    }
    catch (ValidationException ex)
    {
        ShowErrorMessage(ex.Message);
    }
}
```

**TodoItem.razor** (Individual item):
```csharp
@inject IMediator Mediator

[Parameter] public required TodoItem Item { get; set; }
[Parameter] public EventCallback OnChanged { get; set; }

private async Task ToggleComplete()
{
    await Mediator.Send(new CompleteTodoCommand(Item.Id, !Item.IsComplete));
    await OnChanged.InvokeAsync();
}

private async Task Delete()
{
    await Mediator.Send(new DeleteTodoCommand(Item.Id));
    await OnChanged.InvokeAsync();
}
```

---

## Performance Considerations

### Command Execution Time

| Command | Expected Duration | Notes |
|---------|------------------|-------|
| AddTodoCommand | <50ms | LocalStorage write for 1 item |
| CompleteTodoCommand | <50ms | LocalStorage write (update in-place) |
| DeleteTodoCommand | <50ms | LocalStorage write (remove item) |

**All meet FR-011 requirement (<200ms)**

### Query Execution Time

| Query | Expected Duration | Notes |
|-------|------------------|-------|
| GetAllTodosQuery | <50ms | LocalStorage read + sort |

**Meets FR-011 requirement (<200ms)**

### Optimization Strategies

1. **Component-Level Caching**: Load todos once in component state, reload only on mutations
2. **Batching**: Not needed (single operations sufficient)
3. **Lazy Loading**: Not needed (max 100 todos)
4. **Pagination**: Not implemented (not needed for 100 items)

---

## Future Enhancements

### Potential New Commands

- `EditTodoDescriptionCommand`: Modify todo text (currently not supported)
- `BulkCompleteTodosCommand`: Mark multiple todos complete at once
- `BulkDeleteTodosCommand`: Delete multiple todos

### Potential New Queries

- `GetTodoByIdQuery`: Retrieve single todo (currently unnecessary)
- `GetCompleteTodosQuery`: Filter by completion status
- `SearchTodosQuery`: Full-text search in descriptions

### Backend Migration Path

If requirements change to add server-side persistence:

1. Keep contracts identical (MediatR requests)
2. Update handlers to call HTTP client instead of LocalStorage
3. Add server-side controllers that map HTTP → MediatR
4. Maintain CQRS separation on both client and server

**Example**:
```csharp
// Client handler becomes HTTP wrapper
public class AddTodoCommandHandler : IRequestHandler<AddTodoCommand, Guid>
{
    private readonly HttpClient _httpClient;
    
    public async Task<Guid> Handle(AddTodoCommand request, CancellationToken cancellationToken)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/todos", request, cancellationToken);
        return await response.Content.ReadFromJsonAsync<Guid>(cancellationToken);
    }
}

// Server endpoint
[HttpPost("/api/todos")]
public async Task<Guid> AddTodo([FromBody] AddTodoCommand command)
{
    return await _mediator.Send(command);
}
```

---

## Summary

### Contract Count

- **Commands**: 3 (Add, Complete, Delete)
- **Queries**: 1 (GetAll)
- **Total Contracts**: 4

### Handler Count

- **Command Handlers**: 3
- **Query Handlers**: 1
- **Total Handlers**: 4

### Exception Types: 3

- ValidationException
- NotFoundException
- StorageException

### CQRS Compliance: ✅ Full

- Clear command/query separation
- Handlers are single-purpose
- Contracts are immutable
- Testable via dependency injection

**Architecture Quality**: Minimal yet complete. Every contract serves the requirements, enabling TDD while maintaining clean architecture.
