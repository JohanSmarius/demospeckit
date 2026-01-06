using Blazored.LocalStorage;
using Bunit;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TodoApp.Components.Shared;
using TodoApp.Models;
using TodoApp.Queries;

namespace TodoApp.ComponentTests.Components;

public class TodoListTests : TestContext
{
    [Fact]
    public void TodoList_DisplaysAllTodos()
    {
        // Arrange
        var todos = new List<TodoItem>
        {
            new() { Id = Guid.NewGuid(), Description = "Buy groceries", IsComplete = false, CreatedAt = DateTime.UtcNow },
            new() { Id = Guid.NewGuid(), Description = "Call dentist", IsComplete = false, CreatedAt = DateTime.UtcNow }
        };
        
        var mockMediator = new Mock<IMediator>();
        mockMediator.Setup(m => m.Send(It.IsAny<GetAllTodosQuery>(), default))
            .ReturnsAsync(todos);
        
        var mockLocalStorage = new Mock<ILocalStorageService>();
        
        Services.AddSingleton(mockMediator.Object);
        Services.AddSingleton(mockLocalStorage.Object);
        
        // Act
        var cut = RenderComponent<TodoList>();
        
        // Assert
        cut.Markup.Should().Contain("Buy groceries");
        cut.Markup.Should().Contain("Call dentist");
    }
    
    [Fact]
    public void TodoList_DisplaysEmptyStateWhenNoTodos()
    {
        // Arrange
        var mockMediator = new Mock<IMediator>();
        mockMediator.Setup(m => m.Send(It.IsAny<GetAllTodosQuery>(), default))
            .ReturnsAsync(new List<TodoItem>());
        
        var mockLocalStorage = new Mock<ILocalStorageService>();
        
        Services.AddSingleton(mockMediator.Object);
        Services.AddSingleton(mockLocalStorage.Object);
        
        // Act
        var cut = RenderComponent<TodoList>();
        
        // Assert
        cut.Markup.Should().Contain("No todos");
    }
}
