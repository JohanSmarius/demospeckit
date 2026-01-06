# Quick Start Guide: Todo Application

**Feature**: Basic Todo Application  
**Date**: 2026-01-06  
**Branch**: `001-todo-app`

## Purpose

This guide provides developers with everything needed to understand, build, test, and deploy the Todo Application. Use this as your primary reference for implementation.

---

## Table of Contents

1. [Overview](#overview)
2. [Prerequisites](#prerequisites)
3. [Project Setup](#project-setup)
4. [Architecture](#architecture)
5. [Development Workflow](#development-workflow)
6. [Testing Strategy](#testing-strategy)
7. [Key Implementation Details](#key-implementation-details)
8. [Common Tasks](#common-tasks)
9. [Troubleshooting](#troubleshooting)
10. [Deployment](#deployment)

---

## Overview

### What This App Does

- **Add todos**: Users enter task descriptions to create new todo items
- **Complete/uncomplete**: Users check/uncheck boxes to mark tasks done
- **Delete todos**: Users remove tasks permanently
- **Persist data**: Todos survive browser restarts via LocalStorage
- **Sync tabs**: Changes in one browser tab instantly appear in all tabs

### Technology Stack

- **.NET 10** with **C# 10+**
- **Blazor WebAssembly** (client-side only, no server)
- **MediatR** (CQRS command/query pattern)
- **Blazored.LocalStorage** (browser storage)
- **bUnit** (component testing)
- **Playwright** (end-to-end testing)
- **xUnit** + **FluentAssertions** (test framework)

### Key Characteristics

- **Architecture**: CQRS pattern with MediatR
- **Data Storage**: Browser LocalStorage (max 100 todos)
- **Performance**: <200ms response for all actions
- **Browser Support**: Modern browsers with LocalStorage enabled
- **Hosting**: Static file hosting (no server required)

---

## Prerequisites

### Required Software

1. **.NET 10 SDK** or higher
   ```powershell
   dotnet --version  # Should output 10.x.x
   ```

2. **Visual Studio 2024** or **VS Code** with C# Dev Kit

3. **Node.js** (for Playwright)
   ```powershell
   node --version  # v18+ recommended
   ```

4. **Git** for version control

### Verify Installation

```powershell
# Check .NET SDK
dotnet --list-sdks

# Verify C# compiler supports 10+
dotnet --info
```

---

## Project Setup

### 1. Clone Repository

```powershell
git clone <repository-url>
cd TodoApp
git checkout 001-todo-app
```

### 2. Create Solution Structure

```powershell
# Create solution
dotnet new sln -n TodoApp

# Create Blazor WebAssembly project
dotnet new blazorwasm -n TodoApp -o TodoApp --framework net10.0

# Create test projects
dotnet new xunit -n TodoApp.UnitTests -o tests/TodoApp.UnitTests --framework net10.0
dotnet new xunit -n TodoApp.ComponentTests -o tests/TodoApp.ComponentTests --framework net10.0
dotnet new xunit -n TodoApp.E2ETests -o tests/TodoApp.E2ETests --framework net10.0

# Add projects to solution
dotnet sln add TodoApp/TodoApp.csproj
dotnet sln add tests/TodoApp.UnitTests/TodoApp.UnitTests.csproj
dotnet sln add tests/TodoApp.ComponentTests/TodoApp.ComponentTests.csproj
dotnet sln add tests/TodoApp.E2ETests/TodoApp.E2ETests.csproj

# Add test project references
dotnet add tests/TodoApp.UnitTests reference TodoApp/TodoApp.csproj
dotnet add tests/TodoApp.ComponentTests reference TodoApp/TodoApp.csproj
dotnet add tests/TodoApp.E2ETests reference TodoApp/TodoApp.csproj
```

### 3. Install NuGet Packages

```powershell
# Main project dependencies
cd TodoApp
dotnet add package MediatR --version 12.4.0
dotnet add package Blazored.LocalStorage --version 4.5.0

# Unit test dependencies
cd ../tests/TodoApp.UnitTests
dotnet add package FluentAssertions --version 6.12.0
dotnet add package Moq --version 4.20.70

# Component test dependencies
cd ../TodoApp.ComponentTests
dotnet add package bUnit --version 1.28.9
dotnet add package FluentAssertions --version 6.12.0

# E2E test dependencies
cd ../TodoApp.E2ETests
dotnet add package Microsoft.Playwright --version 1.45.0
dotnet add package FluentAssertions --version 6.12.0
```

### 4. Configure Project Settings

**Enable Nullable Reference Types and Modern C# Features**

Edit `TodoApp/TodoApp.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk.BlazorWebAssembly">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <LangVersion>latest</LangVersion>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="MediatR" Version="12.4.0" />
    <PackageReference Include="Blazored.LocalStorage" Version="4.5.0" />
  </ItemGroup>
</Project>
```

### 5. Install Playwright Browsers

```powershell
cd tests/TodoApp.E2ETests
pwsh bin/Debug/net10.0/playwright.ps1 install
```

---

## Architecture

### Project Structure

```
TodoApp/
├── Components/
│   ├── Pages/
│   │   └── Index.razor              # Main todo list page
│   ├── Shared/
│   │   ├── TodoItem.razor           # Individual todo component
│   │   └── TodoInput.razor          # Add todo input
│   └── Layout/
│       └── MainLayout.razor         # App layout
├── Commands/
│   ├── AddTodoCommand.cs
│   ├── CompleteTodoCommand.cs
│   └── DeleteTodoCommand.cs
├── Queries/
│   └── GetAllTodosQuery.cs
├── Handlers/
│   ├── AddTodoCommandHandler.cs
│   ├── CompleteTodoCommandHandler.cs
│   ├── DeleteTodoCommandHandler.cs
│   └── GetAllTodosQueryHandler.cs
├── Models/
│   └── TodoItem.cs
├── Services/
│   └── StorageSyncService.cs        # Cross-tab sync
├── Exceptions/
│   ├── ValidationException.cs
│   ├── NotFoundException.cs
│   └── StorageException.cs
├── Program.cs                        # DI configuration
└── wwwroot/
    └── index.html
```

### CQRS Flow Diagram

```
User Action (UI)
      │
      ▼
Component (TodoList.razor)
      │
      ▼
MediatR.Send(Command/Query)
      │
      ▼
Handler (AddTodoCommandHandler)
      │
      ▼
LocalStorage (Blazored.LocalStorage)
      │
      ▼
Storage Event → Other Browser Tabs
      │
      ▼
Component Reload (StorageSyncService)
```

### Key Design Patterns

1. **CQRS**: Commands modify state, Queries read state
2. **Mediator**: MediatR decouples components from handlers
3. **Repository**: LocalStorage abstracted via ILocalStorageService
4. **Observer**: Storage events notify tabs of changes
5. **Immutability**: Record types prevent accidental mutations

---

## Development Workflow

### Test-Driven Development (TDD)

**CRITICAL**: All code must be developed using TDD per constitution.

#### TDD Cycle for Each Feature

1. **Red**: Write failing test
2. **Green**: Write minimal code to pass test
3. **Refactor**: Improve code while keeping tests passing

#### Example: Adding a New Command

```powershell
# 1. Write test first
cd tests/TodoApp.UnitTests
# Create Tests/Commands/CompleteTodoCommandHandlerTests.cs
# Write failing test

# 2. Run test (should fail)
dotnet test --filter CompleteTodoCommandHandler

# 3. Implement command and handler
cd ../../TodoApp
# Create Commands/CompleteTodoCommand.cs
# Create Handlers/CompleteTodoCommandHandler.cs

# 4. Run test (should pass)
cd ../tests/TodoApp.UnitTests
dotnet test --filter CompleteTodoCommandHandler

# 5. Refactor if needed
```

### Running the Application

```powershell
# Development mode (hot reload)
cd TodoApp
dotnet watch run

# Navigate to: http://localhost:5000
```

### Building for Production

```powershell
dotnet publish -c Release -o publish
```

---

## Testing Strategy

### Test Pyramid

- **70% Unit Tests**: Handlers, validation, services
- **20% Component Tests**: Blazor components (bUnit)
- **10% E2E Tests**: Full user workflows (Playwright)

### Running Tests

```powershell
# Run all tests
dotnet test

# Run specific test project
dotnet test tests/TodoApp.UnitTests

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific test
dotnet test --filter "FullyQualifiedName~AddTodoCommandHandler"
```

### Unit Test Example

```csharp
namespace TodoApp.UnitTests.Handlers;

public class AddTodoCommandHandlerTests
{
    [Fact]
    public async Task Handle_ValidDescription_CreatesAndReturnsTodoId()
    {
        // Arrange
        var mockStorage = new Mock<ILocalStorageService>();
        mockStorage.Setup(s => s.GetItemAsync<List<TodoItem>>("todos", default))
            .ReturnsAsync(new List<TodoItem>());
        
        var handler = new AddTodoCommandHandler(mockStorage.Object);
        var command = new AddTodoCommand("Buy groceries");
        
        // Act
        var todoId = await handler.Handle(command, CancellationToken.None);
        
        // Assert
        todoId.Should().NotBeEmpty();
        mockStorage.Verify(s => s.SetItemAsync("todos", It.IsAny<List<TodoItem>>(), default), Times.Once);
    }
    
    [Fact]
    public async Task Handle_EmptyDescription_ThrowsValidationException()
    {
        // Arrange
        var mockStorage = new Mock<ILocalStorageService>();
        var handler = new AddTodoCommandHandler(mockStorage.Object);
        var command = new AddTodoCommand("   ");
        
        // Act & Assert
        await handler.Invoking(h => h.Handle(command, CancellationToken.None))
            .Should().ThrowAsync<ValidationException>()
            .WithMessage("*cannot be empty*");
    }
}
```

### Component Test Example (bUnit)

```csharp
namespace TodoApp.ComponentTests;

public class TodoItemTests : TestContext
{
    [Fact]
    public void TodoItem_WhenComplete_DisplaysStrikethrough()
    {
        // Arrange
        var todo = new TodoItem 
        { 
            Id = Guid.NewGuid(), 
            Description = "Test", 
            IsComplete = true,
            CreatedAt = DateTime.UtcNow
        };
        
        // Act
        var cut = RenderComponent<TodoItem>(parameters => parameters
            .Add(p => p.Item, todo));
        
        // Assert
        var description = cut.Find(".todo-description");
        description.ClassList.Should().Contain("strikethrough");
    }
}
```

### E2E Test Example (Playwright)

```csharp
namespace TodoApp.E2ETests;

[Parallelizable(ParallelScope.Self)]
public class TodoAppTests
{
    [Test]
    public async Task User_CanAddAndCompleteTodo()
    {
        // Arrange
        var playwright = await Playwright.CreateAsync();
        var browser = await playwright.Chromium.LaunchAsync();
        var page = await browser.NewPageAsync();
        await page.GotoAsync("http://localhost:5000");
        
        // Act - Add todo
        await page.FillAsync("input[placeholder='What needs to be done?']", "Buy groceries");
        await page.ClickAsync("button:text('Add')");
        
        // Assert - Todo appears
        await Expect(page.Locator(".todo-item:has-text('Buy groceries')")).ToBeVisibleAsync();
        
        // Act - Complete todo
        await page.ClickAsync(".todo-item:has-text('Buy groceries') input[type='checkbox']");
        
        // Assert - Strikethrough applied
        var todoText = page.Locator(".todo-item:has-text('Buy groceries') .todo-description");
        await Expect(todoText).ToHaveClassAsync(new Regex("strikethrough"));
        
        // Cleanup
        await browser.CloseAsync();
    }
}
```

---

## Key Implementation Details

### 1. MediatR Configuration (Program.cs)

```csharp
using Blazored.LocalStorage;
using MediatR;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");

// Register MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

// Register Blazored.LocalStorage
builder.Services.AddBlazoredLocalStorage();

// Register custom services
builder.Services.AddScoped<StorageSyncService>();

await builder.Build().RunAsync();
```

### 2. TodoItem Model

```csharp
namespace TodoApp.Models;

public record TodoItem
{
    public required Guid Id { get; init; }
    public required string Description { get; init; }
    public required bool IsComplete { get; init; }
    public required DateTime CreatedAt { get; init; }
}
```

### 3. Command Handler Example

```csharp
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
        var description = request.Description?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(description))
            throw new ValidationException("Todo description cannot be empty");
        if (description.Length > 500)
            throw new ValidationException("Todo description cannot exceed 500 characters");
        
        // Create todo
        var todo = new TodoItem
        {
            Id = Guid.NewGuid(),
            Description = description,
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
```

### 4. Component with MediatR

```razor
@page "/"
@inject IMediator Mediator
@inject ILocalStorageService LocalStorage
@implements IDisposable

<h3>My Todo List</h3>

<TodoInput OnTodoAdded="LoadTodos" />

@foreach (var todo in _todos)
{
    <TodoItem Item="@todo" OnChanged="LoadTodos" />
}

@code {
    private List<TodoItem> _todos = new();
    
    protected override async Task OnInitializedAsync()
    {
        await LoadTodos();
        await LocalStorage.Changed.SubscribeAsync(OnStorageChanged);
    }
    
    private async Task LoadTodos()
    {
        _todos = (await Mediator.Send(new GetAllTodosQuery())).ToList();
        StateHasChanged();
    }
    
    private async Task OnStorageChanged(ChangedEventArgs args)
    {
        if (args.Key == "todos")
        {
            await InvokeAsync(LoadTodos);
        }
    }
    
    public void Dispose()
    {
        LocalStorage.Changed.Unsubscribe(OnStorageChanged);
    }
}
```

---

## Common Tasks

### Adding a New Command

1. Create command record in `Commands/`
2. Write handler tests in `tests/TodoApp.UnitTests/Handlers/`
3. Run tests (should fail)
4. Create handler in `Handlers/`
5. Run tests (should pass)
6. Integrate in component

### Adding a New Component

1. Write bUnit tests in `tests/TodoApp.ComponentTests/`
2. Create component in `Components/`
3. Add to parent component
4. Test in browser

### Debugging LocalStorage

```javascript
// In browser console
localStorage.getItem('todos') // View stored todos
localStorage.clear() // Clear all todos
```

### Checking Cross-Tab Sync

1. Open app in two browser tabs
2. Add todo in tab 1
3. Verify it appears in tab 2 automatically

---

## Troubleshooting

### "LocalStorage is not available"

**Cause**: Browser has LocalStorage disabled or in private mode  
**Solution**: Enable LocalStorage in browser settings or use normal mode

### Tests Failing with "Timeout"

**Cause**: Async operation not awaited properly  
**Solution**: Ensure all async calls use `await` and tests are marked `async`

### Component Not Re-rendering

**Cause**: Forgot to call `StateHasChanged()`  
**Solution**: Call `StateHasChanged()` after state updates

### MediatR Not Finding Handlers

**Cause**: Handlers not registered with DI  
**Solution**: Verify `AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly))` in Program.cs

### Playwright Tests Fail Locally

**Cause**: App not running on expected port  
**Solution**: Start app with `dotnet run` before running E2E tests

---

## Deployment

### Static Hosting (Recommended)

```powershell
# Build for production
dotnet publish -c Release -o publish

# Deploy to Azure Static Web Apps
az staticwebapp deploy --name MyTodoApp --source-directory publish/wwwroot

# Or deploy to GitHub Pages, Netlify, etc.
# Simply upload contents of publish/wwwroot to hosting provider
```

### Deployment Checklist

- [ ] All tests passing (`dotnet test`)
- [ ] No warnings in build (`dotnet build -c Release`)
- [ ] LocalStorage warning shown if disabled (test in private mode)
- [ ] Cross-tab sync tested
- [ ] Published with Release configuration
- [ ] Verified app works on target hosting environment

---

## Next Steps

1. **Read Full Spec**: Review [spec.md](spec.md) for complete requirements
2. **Review Architecture**: Study [data-model.md](data-model.md) and [contracts/](contracts/)
3. **Write Tests First**: Follow TDD workflow strictly
4. **Implement Core Features**: Start with AddTodoCommand (highest priority)
5. **Test Thoroughly**: Unit → Component → E2E
6. **Deploy**: Publish to static hosting

---

## Support & Resources

**Documentation**:
- [Blazor Documentation](https://learn.microsoft.com/en-us/aspnet/core/blazor/)
- [MediatR GitHub](https://github.com/jbogard/MediatR)
- [Blazored.LocalStorage](https://github.com/Blazored/LocalStorage)
- [bUnit Documentation](https://bunit.dev/)
- [Playwright for .NET](https://playwright.dev/dotnet/)

**Project Specific**:
- Feature Spec: [spec.md](spec.md)
- Data Model: [data-model.md](data-model.md)
- API Contracts: [contracts/cqrs-contracts.md](contracts/cqrs-contracts.md)
- Research Decisions: [research.md](research.md)
- Implementation Plan: [plan.md](plan.md)

---

**Happy Coding! Remember: Test First, Code Second.**
