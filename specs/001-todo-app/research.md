# Research & Technical Decisions: Todo Application

**Feature**: Basic Todo Application  
**Date**: 2026-01-06  
**Branch**: `001-todo-app`

## Overview

This document captures all technical research findings and decisions made during Phase 0 planning. Each decision includes rationale, alternatives considered, and references to best practices.

## Architecture Decisions

### Decision 1: Blazor WebAssembly (Client-Side Only)

**Decision**: Use Blazor WebAssembly standalone without a backend server

**Rationale**:
- All requirements (add, complete, delete, persist) can be satisfied with browser LocalStorage
- No multi-user collaboration or authentication required per spec assumptions
- Simpler deployment (static file hosting)
- Lower operational costs (no server infrastructure)
- Faster development (no client-server synchronization logic)
- Better offline experience (app runs entirely in browser)

**Alternatives Considered**:
- **Blazor Server**: Rejected because it requires server infrastructure for a single-user app with no server-side logic needs
- **Blazor WebAssembly + Backend API**: Rejected because no server-side persistence, validation, or business logic is required
- **React/Vue SPA**: Rejected to maintain consistency with project constitution (.NET/C# stack requirement)

**References**:
- [Microsoft: When to use Blazor WebAssembly](https://learn.microsoft.com/en-us/aspnet/core/blazor/hosting-models)
- Blazor WebAssembly is ideal for apps with minimal backend requirements and single-user scenarios

---

### Decision 2: MediatR for CQRS Pattern

**Decision**: Use MediatR library to enforce CQRS pattern in client-side application

**Rationale**:
- Constitution mandates CQRS pattern for all API implementations
- MediatR provides clean Command/Query separation even without HTTP APIs
- Prepares architecture for future backend extraction if requirements change
- Enables easy unit testing of handlers in isolation
- Promotes single responsibility principle (handlers have one job)
- Reduces coupling between UI components and business logic

**Alternatives Considered**:
- **Direct service calls**: Rejected because it violates CQRS constitutional requirement
- **Custom CQRS implementation**: Rejected because MediatR is battle-tested and reduces development time
- **State management patterns (Fluxor)**: Considered complementary, but MediatR better matches CQRS terminology and patterns

**Implementation Pattern**:
```csharp
// Commands (modify state)
public record AddTodoCommand(string Description) : IRequest<Guid>;
public record CompleteTodoCommand(Guid Id, bool IsComplete) : IRequest;
public record DeleteTodoCommand(Guid Id) : IRequest;

// Queries (read state)
public record GetAllTodosQuery : IRequest<IReadOnlyList<TodoItem>>;

// Handlers inject ILocalStorageService for persistence
```

**References**:
- [MediatR GitHub](https://github.com/jbogard/MediatR)
- [CQRS Pattern - Martin Fowler](https://martinfowler.com/bliki/CQRS.html)

---

### Decision 3: Blazored.LocalStorage for Persistence

**Decision**: Use Blazored.LocalStorage library for browser storage access

**Rationale**:
- Most popular and well-maintained LocalStorage library for Blazor (2.5k+ stars)
- Provides async API that works with Blazor's async patterns
- Handles JSON serialization/deserialization automatically
- Supports storage event notifications for cross-tab synchronization (requirement FR-013)
- Wraps JSInterop cleanly with strongly-typed API
- Production-ready with extensive community usage

**Alternatives Considered**:
- **Direct JSInterop**: Rejected because it requires manual JSON serialization, error handling, and storage event management
- **Custom service wrapping JSInterop**: Rejected because Blazored.LocalStorage is battle-tested and reduces development time
- **ProtectedLocalStorage**: Rejected because encryption adds complexity without security benefit for client-side todo app

**Implementation Pattern**:
```csharp
// Save todos
await _localStorage.SetItemAsync("todos", todoList);

// Load todos
var todos = await _localStorage.GetItemAsync<List<TodoItem>>("todos");

// Listen for changes from other tabs
await _localStorage.Changed.SubscribeAsync(OnStorageChanged);
```

**References**:
- [Blazored.LocalStorage GitHub](https://github.com/Blazored/LocalStorage)
- [Browser LocalStorage API](https://developer.mozilla.org/en-US/docs/Web/API/Window/localStorage)

---

### Decision 4: bUnit for Component Testing

**Decision**: Use bUnit framework for Blazor component unit testing

**Rationale**:
- Official Blazor community testing library
- Enables TDD for Blazor components (constitutional requirement)
- Provides component rendering in memory without browser
- Supports interaction testing (button clicks, input changes)
- Integrates with xUnit/NUnit/MSTest
- Allows assertions on component markup and state

**Alternatives Considered**:
- **Playwright only**: Rejected because E2E tests are slower and don't enable fast TDD cycles for components
- **Manual testing**: Rejected because it violates TDD constitutional requirement
- **Selenium**: Rejected because it requires full browser and is slower than bUnit for unit tests

**Test Structure**:
```csharp
[Fact]
public void TodoItem_DisplaysDescription()
{
    // Arrange
    var ctx = new TestContext();
    var todo = new TodoItem { Id = Guid.NewGuid(), Description = "Test", IsComplete = false };
    
    // Act
    var cut = ctx.RenderComponent<TodoItem>(parameters => parameters.Add(p => p.Item, todo));
    
    // Assert
    cut.Find("span.description").TextContent.Should().Be("Test");
}
```

**References**:
- [bUnit Documentation](https://bunit.dev/)
- [Testing Blazor Components](https://learn.microsoft.com/en-us/aspnet/core/blazor/test)

---

### Decision 5: Playwright for E2E Testing

**Decision**: Use Playwright for end-to-end browser testing

**Rationale**:
- Industry-leading E2E testing framework (successor to Puppeteer)
- Cross-browser testing (Chromium, Firefox, WebKit)
- Fast and reliable with auto-waiting mechanisms
- Better debugging tools than Selenium
- First-class .NET support with official Microsoft.Playwright package
- Covers multi-tab synchronization requirements testing (FR-013)

**Alternatives Considered**:
- **Selenium**: Rejected because Playwright is faster, more reliable, and has better developer experience
- **Cypress**: Rejected because it has better JavaScript support than .NET
- **Manual E2E testing**: Rejected because automated tests are required for CI/CD and regression prevention

**Test Scenarios**:
- User can add todo and see it in list
- User can complete/uncomplete todo with visual feedback
- User can delete todo
- Todos persist after browser refresh
- Changes sync between multiple tabs

**References**:
- [Playwright for .NET](https://playwright.dev/dotnet/)
- [Microsoft.Playwright NuGet Package](https://www.nuget.org/packages/Microsoft.Playwright)

---

## Data Model Decisions

### Decision 6: TodoItem Entity Structure

**Decision**: Use simple immutable record type for TodoItem with required fields only

**Model**:
```csharp
public record TodoItem
{
    public required Guid Id { get; init; }
    public required string Description { get; init; }
    public required bool IsComplete { get; init; }
    public required DateTime CreatedAt { get; init; }
}
```

**Rationale**:
- Record type provides immutability (aligns with functional programming best practices)
- `required` keyword enforces all fields set at construction (.NET 10 feature)
- `init` accessors prevent mutation after creation
- Guid ID ensures uniqueness across browser tabs
- CreatedAt enables chronological sorting (newest first per spec)
- No relationships needed (single entity app)

**Alternatives Considered**:
- **Class with mutable properties**: Rejected because immutability prevents bugs and aligns with clean code principles
- **Additional fields (priority, tags, due date)**: Rejected per spec assumptions (basic version only)
- **Integer ID**: Rejected because Guid is better for client-side generation without coordination

**Validation Rules**:
- Description: 1-500 characters (FR-002, FR-010)
- Description: No HTML/script tags (XSS prevention per FR-009)
- All fields required at construction

---

## Component Architecture Decisions

### Decision 7: Three-Component Structure

**Decision**: Split UI into TodoInput, TodoList, and TodoItem components

**Component Responsibilities**:

**TodoInput.razor**:
- Single text input and Add button
- Validates description (not empty, ≤500 chars)
- Dispatches AddTodoCommand via MediatR
- Clears input after successful add

**TodoList.razor**:
- Parent component that loads todos via GetAllTodosQuery
- Renders list of TodoItem components
- Manages storage event subscription for cross-tab sync
- Handles empty state display

**TodoItem.razor**:
- Displays single todo (checkbox, description, delete button)
- Dispatches CompleteTodoCommand on checkbox change
- Dispatches DeleteTodoCommand on delete click
- Applies strikethrough style for completed todos

**Rationale**:
- Each component has single responsibility (constitutional requirement)
- Clear separation makes components independently testable
- Reusable TodoItem component scales to 100 todos efficiently
- Parent-child pattern follows Blazor best practices

**Alternatives Considered**:
- **Single page component**: Rejected because it violates single responsibility principle
- **More granular components**: Rejected because it adds complexity without benefit for this scope

---

## Performance & Optimization Decisions

### Decision 8: In-Memory State + LocalStorage Persistence

**Decision**: Maintain todos list in component state, persist to LocalStorage on changes

**Pattern**:
```csharp
private List<TodoItem> _todos = new();

protected override async Task OnInitializedAsync()
{
    // Load from storage once at startup
    _todos = await Mediator.Send(new GetAllTodosQuery());
}

private async Task AddTodo(string description)
{
    await Mediator.Send(new AddTodoCommand(description));
    _todos = await Mediator.Send(new GetAllTodosQuery()); // Reload
    StateHasChanged(); // Trigger re-render
}
```

**Rationale**:
- Meets <200ms performance requirement by avoiding storage read on every render
- Reduces LocalStorage API calls (only on mutations)
- Simplifies state management (single source of truth in memory)
- Storage events trigger reload only when other tabs make changes

**Alternatives Considered**:
- **Read from storage every render**: Rejected because it causes performance issues and unnecessary API calls
- **Complex state synchronization**: Rejected because reload-on-change is simpler and sufficient for this scope

---

### Decision 9: Storage Event Subscription for Tab Sync

**Decision**: Subscribe to Blazored.LocalStorage.Changed event in TodoList component

**Implementation**:
```csharp
protected override async Task OnInitializedAsync()
{
    await LocalStorage.Changed.SubscribeAsync(OnStorageChanged);
}

private async Task OnStorageChanged(ChangedEventArgs args)
{
    if (args.Key == "todos")
    {
        _todos = await Mediator.Send(new GetAllTodosQuery());
        await InvokeAsync(StateHasChanged);
    }
}

public void Dispose()
{
    LocalStorage.Changed.Unsubscribe(OnStorageChanged);
}
```

**Rationale**:
- Meets FR-013 requirement for real-time cross-tab synchronization
- Browser storage events are native mechanism for this scenario
- Blazored.LocalStorage wraps events cleanly for Blazor async patterns
- Proper disposal prevents memory leaks

**References**:
- [Browser Storage Event API](https://developer.mozilla.org/en-US/docs/Web/API/Window/storage_event)

---

## Error Handling Decisions

### Decision 10: Graceful Degradation with Error Boundaries

**Decision**: Display error messages for storage failures, block app if storage unavailable

**Strategy**:
- Check storage availability at app startup (FR-012)
- Show blocking error if storage disabled/unavailable
- Show non-blocking toast notifications for operation failures (FR-015)
- Revert/maintain previous state on failures

**Implementation**:
```csharp
protected override async Task OnInitializedAsync()
{
    try
    {
        // Test storage availability
        await LocalStorage.SetItemAsync("test", "test");
        await LocalStorage.RemoveItemAsync("test");
    }
    catch
    {
        ShowBlockingError("Local storage is required but unavailable. Please enable local storage and refresh.");
        return;
    }
    
    // Continue with normal initialization
}
```

**Rationale**:
- Meets FR-012 requirement for storage unavailability handling
- Prevents data loss by detecting issues early
- Clear error messaging helps users resolve issues

---

## Security Decisions

### Decision 11: Input Sanitization

**Decision**: Validate and sanitize all user input before storing

**Validation Rules**:
- Trim whitespace
- Reject empty/whitespace-only descriptions
- Limit length to 500 characters
- HTML-encode output in Blazor components (automatic)
- No additional sanitization needed (Blazor auto-escapes)

**Rationale**:
- Meets FR-009 XSS prevention requirement
- Blazor's automatic HTML encoding prevents XSS via text interpolation
- Client-side validation provides immediate feedback
- No server means reduced attack surface

**References**:
- [Blazor Security Best Practices](https://learn.microsoft.com/en-us/aspnet/core/blazor/security/)

---

## Testing Strategy

### Test Pyramid

**Unit Tests (70%)**:
- All command handlers
- All query handlers
- TodoService business logic
- Validation logic

**Component Tests (20%)**:
- TodoInput component interactions
- TodoList component rendering
- TodoItem component behaviors
- Storage event handling

**E2E Tests (10%)**:
- Full user workflows (add, complete, delete)
- Cross-tab synchronization
- Persistence across sessions

**Rationale**:
- TDD constitutional requirement met
- Fast feedback loop with unit tests
- Component tests verify UI behavior
- E2E tests catch integration issues

---

## Deployment Considerations

**Hosting Options**:
- Azure Static Web Apps (recommended for .NET ecosystem)
- GitHub Pages
- Netlify
- AWS S3 + CloudFront

**Build Output**: Static files (HTML, CSS, JS, Blazor WebAssembly binaries)

**Rationale**: Static hosting is cheapest, simplest, and sufficient for client-side app

---

## Summary of Key Decisions

| Decision | Technology/Pattern | Primary Rationale |
|----------|-------------------|-------------------|
| App Architecture | Blazor WebAssembly | Client-side only meets all requirements |
| CQRS Implementation | MediatR | Constitutional mandate, clean separation |
| Storage | Blazored.LocalStorage | Industry standard, storage events support |
| Component Testing | bUnit | Enables TDD for Blazor components |
| E2E Testing | Playwright | Modern, reliable, cross-browser |
| Data Model | Immutable records | Type safety, clean code principles |
| State Management | In-memory + persistence | Performance, simplicity |
| Cross-Tab Sync | Storage events | Native browser mechanism |
| Error Handling | Graceful degradation | User experience, data protection |
| Security | Input validation + Blazor encoding | XSS prevention |

---

## Open Questions / Future Considerations

**None** - All technical unknowns resolved. Ready to proceed to Phase 1 (Design & Contracts).
