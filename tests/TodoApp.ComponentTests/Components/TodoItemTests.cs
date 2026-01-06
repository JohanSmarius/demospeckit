using Bunit;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TodoApp.Commands;
using TodoApp.Components.Shared;
using TodoApp.Models;
using TodoModel = TodoApp.Models.TodoItem;

namespace TodoApp.ComponentTests.Components;

public class TodoItemTests : TestContext
{
    [Fact]
    public void TodoItem_DisplaysCheckboxUnchecked_WhenIncomplete()
    {
        // Arrange
        var todo = new TodoModel
        {
            Id = Guid.NewGuid(),
            Description = "Test todo",
            IsComplete = false,
            CreatedAt = DateTime.UtcNow
        };
        
        var mockMediator = new Mock<IMediator>();
        Services.AddSingleton(mockMediator.Object);
        
        // Act
        var cut = RenderComponent<TodoItemComponent>(parameters => parameters
            .Add(p => p.Todo, todo));
        
        // Assert
        var checkbox = cut.Find("input[type='checkbox']");
        checkbox.HasAttribute("checked").Should().BeFalse();
    }
    
    [Fact]
    public void TodoItem_DisplaysCheckboxChecked_WhenComplete()
    {
        // Arrange
        var todo = new TodoModel
        {
            Id = Guid.NewGuid(),
            Description = "Test todo",
            IsComplete = true,
            CreatedAt = DateTime.UtcNow
        };
        
        var mockMediator = new Mock<IMediator>();
        Services.AddSingleton(mockMediator.Object);
        
        // Act
        var cut = RenderComponent<TodoItemComponent>(parameters => parameters
            .Add(p => p.Todo, todo));
        
        // Assert
        var checkbox = cut.Find("input[type='checkbox']");
        checkbox.HasAttribute("checked").Should().BeTrue();
    }
    
    [Fact]
    public void TodoItem_AppliesStrikethrough_WhenComplete()
    {
        // Arrange
        var todo = new TodoModel
        {
            Id = Guid.NewGuid(),
            Description = "Test todo",
            IsComplete = true,
            CreatedAt = DateTime.UtcNow
        };
        
        var mockMediator = new Mock<IMediator>();
        Services.AddSingleton(mockMediator.Object);
        
        // Act
        var cut = RenderComponent<TodoItemComponent>(parameters => parameters
            .Add(p => p.Todo, todo));
        
        // Assert
        cut.Markup.Should().Contain("completed");
    }
    
    [Fact]
    public void TodoItem_CheckboxClick_CallsCompleteTodoCommand()
    {
        // Arrange
        var todoId = Guid.NewGuid();
        var todo = new TodoModel
        {
            Id = todoId,
            Description = "Test todo",
            IsComplete = false,
            CreatedAt = DateTime.UtcNow
        };
        
        var mockMediator = new Mock<IMediator>();
        Services.AddSingleton(mockMediator.Object);
        
        var cut = RenderComponent<TodoItemComponent>(parameters => parameters
            .Add(p => p.Todo, todo));
        
        var checkbox = cut.Find("input[type='checkbox']");
        
        // Act
        checkbox.Change(true);
        
        // Assert
        mockMediator.Verify(m => m.Send(It.Is<CompleteTodoCommand>(
            c => c.Id == todoId && c.IsComplete == true
        ), default), Times.Once);
    }
}
