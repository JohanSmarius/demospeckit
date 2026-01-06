using FluentAssertions;
using Blazored.LocalStorage;
using MediatR;
using Moq;
using TodoApp.Commands;
using TodoApp.Exceptions;
using TodoApp.Handlers;
using TodoApp.Models;

namespace TodoApp.UnitTests.Handlers;

public class CompleteTodoCommandHandlerTests
{
    [Fact]
    public async Task CompleteTodoCommandHandler_ExistingTodo_UpdatesCompletionStatus()
    {
        // Arrange
        var todoId = Guid.NewGuid();
        var existingTodos = new List<TodoItem>
        {
            new() { Id = todoId, Description = "Test todo", IsComplete = false, CreatedAt = DateTime.UtcNow }
        };
        
        var mockLocalStorage = new Mock<ILocalStorageService>();
        mockLocalStorage.Setup(x => x.GetItemAsync<List<TodoItem>>("todos", default))
            .ReturnsAsync(existingTodos);
        
        var handler = new CompleteTodoCommandHandler(mockLocalStorage.Object);
        var command = new CompleteTodoCommand(todoId, true);
        
        // Act
        await handler.Handle(command, default);
        
        // Assert
        mockLocalStorage.Verify(x => x.SetItemAsync("todos", It.Is<List<TodoItem>>(
            list => list.First(t => t.Id == todoId).IsComplete == true
        ), default), Times.Once);
    }
    
    [Fact]
    public async Task CompleteTodoCommandHandler_NonExistentTodo_ThrowsNotFoundException()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();
        var existingTodos = new List<TodoItem>
        {
            new() { Id = Guid.NewGuid(), Description = "Test todo", IsComplete = false, CreatedAt = DateTime.UtcNow }
        };
        
        var mockLocalStorage = new Mock<ILocalStorageService>();
        mockLocalStorage.Setup(x => x.GetItemAsync<List<TodoItem>>("todos", default))
            .ReturnsAsync(existingTodos);
        
        var handler = new CompleteTodoCommandHandler(mockLocalStorage.Object);
        var command = new CompleteTodoCommand(nonExistentId, true);
        
        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(command, default));
    }
    
    [Fact]
    public async Task CompleteTodoCommandHandler_ToggleComplete_UpdatesIsCompleteProperty()
    {
        // Arrange
        var todoId = Guid.NewGuid();
        var existingTodos = new List<TodoItem>
        {
            new() { Id = todoId, Description = "Test todo", IsComplete = true, CreatedAt = DateTime.UtcNow }
        };
        
        var mockLocalStorage = new Mock<ILocalStorageService>();
        mockLocalStorage.Setup(x => x.GetItemAsync<List<TodoItem>>("todos", default))
            .ReturnsAsync(existingTodos);
        
        var handler = new CompleteTodoCommandHandler(mockLocalStorage.Object);
        var command = new CompleteTodoCommand(todoId, false);
        
        // Act
        await handler.Handle(command, default);
        
        // Assert
        mockLocalStorage.Verify(x => x.SetItemAsync("todos", It.Is<List<TodoItem>>(
            list => list.First(t => t.Id == todoId).IsComplete == false
        ), default), Times.Once);
    }
}
