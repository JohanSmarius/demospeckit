# Data Model: Todo Application

**Feature**: Basic Todo Application  
**Date**: 2026-01-06  
**Branch**: `001-todo-app`

## Overview

This document defines all entities, their properties, relationships, validation rules, and state transitions for the Todo Application. The data model is intentionally minimal to align with the "basic todo app" scope.

---

## Entity: TodoItem

### Purpose
Represents a single task in the user's todo list. This is the only entity in the application.

### Properties

| Property | Type | Required | Description | Validation Rules |
|----------|------|----------|-------------|------------------|
| `Id` | `Guid` | Yes | Unique identifier for the todo item | Generated on client-side using `Guid.NewGuid()` |
| `Description` | `string` | Yes | The text describing the task to complete | 1-500 characters, not empty or whitespace-only, no leading/trailing whitespace |
| `IsComplete` | `bool` | Yes | Whether the task has been completed | Boolean value (`true` = complete, `false` = incomplete) |
| `CreatedAt` | `DateTime` | Yes | Timestamp when the todo was created | UTC timestamp, set once at creation, immutable |

### C# Implementation

```csharp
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
```

### Design Decisions

**Why `record` type?**
- Immutability prevents accidental mutations
- Value-based equality simplifies comparisons
- Concise syntax reduces boilerplate
- Aligns with functional programming principles

**Why `Guid` instead of `int` for Id?**
- Client-side generation without coordination
- No risk of ID conflicts across browser tabs
- Future-proof if backend is added later

**Why UTC for CreatedAt?**
- Consistent timezone handling
- Simplifies sorting and comparison
- Future-proof for multi-timezone scenarios

**Why no UpdatedAt or LastModifiedAt?**
- Requirements don't specify edit functionality
- Todos can only be completed or deleted (not edited)
- Keeps model minimal (YAGNI principle)

---

## Validation Rules

### Description Validation

**Rules**:
1. **Not Empty**: Description cannot be null, empty, or whitespace-only
2. **Length**: Minimum 1 character, maximum 500 characters
3. **Trimming**: Leading and trailing whitespace automatically removed
4. **XSS Prevention**: Blazor auto-escapes HTML (no manual sanitization needed)

**Validation Implementation**:
```csharp
public static class TodoItemValidator
{
    public static ValidationResult Validate(string description)
    {
        description = description?.Trim() ?? string.Empty;
        
        if (string.IsNullOrWhiteSpace(description))
        {
            return ValidationResult.Failure("Todo description cannot be empty");
        }
        
        if (description.Length > 500)
        {
            return ValidationResult.Failure("Todo description cannot exceed 500 characters");
        }
        
        return ValidationResult.Success(description);
    }
}

public record ValidationResult(bool IsSuccess, string? Message, string? SanitizedValue)
{
    public static ValidationResult Success(string value) => new(true, null, value);
    public static ValidationResult Failure(string message) => new(false, message, null);
}
```

**Why these rules?**
- Empty check: Prevents meaningless todos (FR-002)
- Length limit: Prevents storage overflow and UI issues (FR-010)
- Trimming: Improves data quality and user experience
- Auto-escaping: Prevents XSS attacks (FR-009)

---

## State Transitions

TodoItem has a simple state machine with two states:

### States

1. **Incomplete** (`IsComplete = false`)
   - Initial state when todo is created
   - User has not finished the task

2. **Complete** (`IsComplete = true`)
   - User has finished the task
   - Visual distinction (strikethrough) applied in UI

### Allowed Transitions

```
┌──────────────┐                           ┌──────────────┐
│              │   User clicks checkbox    │              │
│  Incomplete  │ ─────────────────────────>│   Complete   │
│              │                           │              │
└──────────────┘                           └──────────────┘
       ^                                            │
       │         User unchecks checkbox             │
       └────────────────────────────────────────────┘
```

**Terminal State**: Deleted (todo removed from list permanently, no undo)

### State Transition Commands

| Current State | User Action | Command | New State |
|---------------|-------------|---------|-----------|
| Incomplete | Click checkbox | `CompleteTodoCommand(Id, IsComplete: true)` | Complete |
| Complete | Uncheck checkbox | `CompleteTodoCommand(Id, IsComplete: false)` | Incomplete |
| Any | Click delete button | `DeleteTodoCommand(Id)` | [Deleted] |

**Why allow toggling?**
- User Story 2 explicitly requires unchecking completed items
- Supports mistake correction without deleting and re-adding

---

## Relationships

**None** - TodoItem is a standalone entity with no relationships.

**Rationale**:
- Single-user application
- No categories, tags, or projects in basic version
- No user entity (no authentication)
- Future enhancement: Could add `TodoList` parent entity for multiple lists

---

## Storage Schema

### LocalStorage Key-Value Structure

**Key**: `"todos"`  
**Value**: JSON-serialized array of TodoItem objects

**Example Storage Value**:
```json
[
  {
    "Id": "f47ac10b-58cc-4372-a567-0e02b2c3d479",
    "Description": "Buy groceries",
    "IsComplete": false,
    "CreatedAt": "2026-01-06T14:32:00.000Z"
  },
  {
    "Id": "a1b2c3d4-5678-90ab-cdef-1234567890ab",
    "Description": "Call dentist",
    "IsComplete": true,
    "CreatedAt": "2026-01-05T09:15:00.000Z"
  }
]
```

### Storage Operations

**Save (Create/Update/Delete)**:
```csharp
await _localStorage.SetItemAsync("todos", todoList);
```

**Load (Read)**:
```csharp
var todos = await _localStorage.GetItemAsync<List<TodoItem>>("todos") ?? new();
```

**Clear All**:
```csharp
await _localStorage.RemoveItemAsync("todos");
```

### Storage Constraints

- **Maximum Items**: 100 todos per FR-008
- **Maximum Storage**: ~5MB typical LocalStorage limit (sufficient for 100 todos)
- **Serialization**: System.Text.Json (Blazored.LocalStorage default)
- **Encoding**: UTF-8

**Storage Size Calculation**:
- Average todo: ~200 bytes (including JSON overhead)
- 100 todos: ~20KB (well under 5MB limit)

---

## Query Patterns

### Get All Todos (Sorted)

**Query**: `GetAllTodosQuery`  
**Returns**: `IReadOnlyList<TodoItem>`  
**Sort Order**: Newest first (CreatedAt descending)

```csharp
public class GetAllTodosQueryHandler : IRequestHandler<GetAllTodosQuery, IReadOnlyList<TodoItem>>
{
    public async Task<IReadOnlyList<TodoItem>> Handle(GetAllTodosQuery request, CancellationToken cancellationToken)
    {
        var todos = await _localStorage.GetItemAsync<List<TodoItem>>("todos", cancellationToken) ?? new();
        return todos.OrderByDescending(t => t.CreatedAt).ToList();
    }
}
```

**Why newest first?**
- User Story 1 specifies "appears at the top of the list as the most recent item"
- Most recent tasks typically more relevant
- Aligns with chronological task capture workflow

### Filtering (Future Enhancement)

Not implemented in basic version, but data model supports:
- Filter by completion status: `todos.Where(t => t.IsComplete)`
- Search by description: `todos.Where(t => t.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))`

---

## Command Patterns

### Add Todo Command

**Command**: `AddTodoCommand(string Description)`  
**Returns**: `Guid` (ID of created todo)  
**Side Effects**: Adds new todo to list, persists to storage

```csharp
public record AddTodoCommand(string Description) : IRequest<Guid>;

public class AddTodoCommandHandler : IRequestHandler<AddTodoCommand, Guid>
{
    public async Task<Guid> Handle(AddTodoCommand request, CancellationToken cancellationToken)
    {
        // Validate
        var validationResult = TodoItemValidator.Validate(request.Description);
        if (!validationResult.IsSuccess)
            throw new ValidationException(validationResult.Message!);
        
        // Create entity
        var todo = new TodoItem
        {
            Id = Guid.NewGuid(),
            Description = validationResult.SanitizedValue!,
            IsComplete = false,
            CreatedAt = DateTime.UtcNow
        };
        
        // Load existing, add new, save
        var todos = await _localStorage.GetItemAsync<List<TodoItem>>("todos", cancellationToken) ?? new();
        todos.Add(todo);
        await _localStorage.SetItemAsync("todos", todos, cancellationToken);
        
        return todo.Id;
    }
}
```

### Complete/Uncomplete Todo Command

**Command**: `CompleteTodoCommand(Guid Id, bool IsComplete)`  
**Returns**: `Unit` (void)  
**Side Effects**: Updates todo completion status, persists to storage

```csharp
public record CompleteTodoCommand(Guid Id, bool IsComplete) : IRequest;

public class CompleteTodoCommandHandler : IRequestHandler<CompleteTodoCommand>
{
    public async Task Handle(CompleteTodoCommand request, CancellationToken cancellationToken)
    {
        var todos = await _localStorage.GetItemAsync<List<TodoItem>>("todos", cancellationToken) ?? new();
        var index = todos.FindIndex(t => t.Id == request.Id);
        
        if (index == -1)
            throw new NotFoundException($"Todo with ID {request.Id} not found");
        
        // Create new instance with updated completion status (immutability)
        todos[index] = todos[index] with { IsComplete = request.IsComplete };
        
        await _localStorage.SetItemAsync("todos", todos, cancellationToken);
    }
}
```

### Delete Todo Command

**Command**: `DeleteTodoCommand(Guid Id)`  
**Returns**: `Unit` (void)  
**Side Effects**: Removes todo from list, persists to storage

```csharp
public record DeleteTodoCommand(Guid Id) : IRequest;

public class DeleteTodoCommandHandler : IRequestHandler<DeleteTodoCommand>
{
    public async Task Handle(DeleteTodoCommand request, CancellationToken cancellationToken)
    {
        var todos = await _localStorage.GetItemAsync<List<TodoItem>>("todos", cancellationToken) ?? new();
        var removed = todos.RemoveAll(t => t.Id == request.Id);
        
        if (removed == 0)
            throw new NotFoundException($"Todo with ID {request.Id} not found");
        
        await _localStorage.SetItemAsync("todos", todos, cancellationToken);
    }
}
```

---

## Error Handling

### Validation Errors

**Thrown When**: User input violates validation rules  
**Exception Type**: `ValidationException`  
**UI Handling**: Display non-blocking error notification (toast)

**Examples**:
- Empty description → "Todo description cannot be empty"
- Description too long → "Todo description cannot exceed 500 characters"

### Not Found Errors

**Thrown When**: Command references non-existent todo ID  
**Exception Type**: `NotFoundException`  
**UI Handling**: Display error notification, reload todo list

**Scenarios**:
- Another tab deleted the todo before this tab's command executed
- Race condition in concurrent operations

### Storage Errors

**Thrown When**: LocalStorage API fails (disabled, quota exceeded, etc.)  
**Exception Type**: `StorageException`  
**UI Handling**: 
- On startup: Show blocking error preventing app use (FR-012)
- During operation: Show error notification, maintain previous state (FR-015)

**Examples**:
- LocalStorage disabled → "Local storage is required. Please enable and refresh."
- Quota exceeded → "Storage full. Please delete some todos or clear browser data."

---

## Performance Considerations

### In-Memory Caching

**Strategy**: Load todos once at component initialization, keep in memory  
**Invalidation**: Reload on storage events from other tabs  
**Rationale**: Meets <200ms performance goal (FR-011)

### Batch Operations

Not needed for basic version (single operations only), but future enhancement:
- Bulk complete/uncomplete
- Bulk delete

### Indexing

Not applicable (LocalStorage is key-value only, no query optimization)

---

## Migration Strategy

### Version 1.0 (Current)

No migrations needed (greenfield implementation)

### Future Versions

If data model changes, implement migration logic:

```csharp
public class TodoStorageMigrator
{
    public async Task MigrateIfNeeded()
    {
        var version = await _localStorage.GetItemAsync<int>("todos_version");
        
        if (version < 2)
        {
            // Migrate from v1 to v2
            // Example: Add new field, transform data
        }
        
        await _localStorage.SetItemAsync("todos_version", 2);
    }
}
```

**Migration Triggers**:
- Adding new required properties
- Changing property types
- Restructuring storage schema

---

## Summary

### Entity Count: 1
- TodoItem (the only entity)

### Properties per Entity: 4
- Id, Description, IsComplete, CreatedAt

### Relationships: None
- Standalone entity design

### Commands: 3
- AddTodoCommand
- CompleteTodoCommand
- DeleteTodoCommand

### Queries: 1
- GetAllTodosQuery

### State Transitions: 2
- Incomplete ↔ Complete
- Any → [Deleted]

### Validation Rules: 2
- Description not empty
- Description ≤ 500 characters

**Design Philosophy**: Minimal, immutable, validated. Every property serves the requirements, nothing more.
