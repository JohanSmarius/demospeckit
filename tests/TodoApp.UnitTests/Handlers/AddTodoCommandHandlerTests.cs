using Blazored.LocalStorage;
using FluentAssertions;
using Moq;
using TodoApp.Commands;
using TodoApp.Handlers;
using TodoApp.Models;

namespace TodoApp.UnitTests.Handlers;

public class AddTodoCommandHandlerTests
{
    [Fact]
    public async Task Handle_ValidDescription_ReturnsTodoId()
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
            .Should().ThrowAsync<TodoApp.Exceptions.ValidationException>()
            .WithMessage("*cannot be empty*");
    }
    
    [Fact]
    public async Task Handle_DescriptionTooLong_ThrowsValidationException()
    {
        // Arrange
        var mockStorage = new Mock<ILocalStorageService>();
        var handler = new AddTodoCommandHandler(mockStorage.Object);
        var longDescription = new string('a', 501);
        var command = new AddTodoCommand(longDescription);
        
        // Act & Assert
        await handler.Invoking(h => h.Handle(command, CancellationToken.None))
            .Should().ThrowAsync<TodoApp.Exceptions.ValidationException>()
            .WithMessage("*cannot exceed 500 characters*");
    }
    
    [Fact]
    public async Task Handle_TrimsWhitespace_CreatesValidTodo()
    {
        // Arrange
        var mockStorage = new Mock<ILocalStorageService>();
        var storedTodos = new List<TodoItem>();
        mockStorage.Setup(s => s.GetItemAsync<List<TodoItem>>("todos", default))
            .ReturnsAsync(new List<TodoItem>());
        mockStorage.Setup(s => s.SetItemAsync("todos", It.IsAny<List<TodoItem>>(), default))
            .Callback<string, List<TodoItem>, CancellationToken>((key, value, ct) => storedTodos = value);
        
        var handler = new AddTodoCommandHandler(mockStorage.Object);
        var command = new AddTodoCommand("  Test Todo  ");
        
        // Act
        await handler.Handle(command, CancellationToken.None);
        
        // Assert
        storedTodos.Should().HaveCount(1);
        storedTodos[0].Description.Should().Be("Test Todo");
    }
}
