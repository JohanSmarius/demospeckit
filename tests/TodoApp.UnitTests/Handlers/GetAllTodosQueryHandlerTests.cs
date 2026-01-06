using Blazored.LocalStorage;
using FluentAssertions;
using Moq;
using TodoApp.Handlers;
using TodoApp.Models;
using TodoApp.Queries;

namespace TodoApp.UnitTests.Handlers;

public class GetAllTodosQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsEmptyList_WhenNoTodos()
    {
        // Arrange
        var mockStorage = new Mock<ILocalStorageService>();
        mockStorage.Setup(s => s.GetItemAsync<List<TodoItem>>("todos", default))
            .ReturnsAsync((List<TodoItem>?)null);
        
        var handler = new GetAllTodosQueryHandler(mockStorage.Object);
        var query = new GetAllTodosQuery();
        
        // Act
        var result = await handler.Handle(query, CancellationToken.None);
        
        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }
    
    [Fact]
    public async Task Handle_ReturnsTodosSortedByNewest()
    {
        // Arrange
        var mockStorage = new Mock<ILocalStorageService>();
        var todos = new List<TodoItem>
        {
            new() { Id = Guid.NewGuid(), Description = "Older", IsComplete = false, CreatedAt = DateTime.UtcNow.AddDays(-1) },
            new() { Id = Guid.NewGuid(), Description = "Newer", IsComplete = false, CreatedAt = DateTime.UtcNow }
        };
        mockStorage.Setup(s => s.GetItemAsync<List<TodoItem>>("todos", default))
            .ReturnsAsync(todos);
        
        var handler = new GetAllTodosQueryHandler(mockStorage.Object);
        var query = new GetAllTodosQuery();
        
        // Act
        var result = await handler.Handle(query, CancellationToken.None);
        
        // Assert
        result.Should().HaveCount(2);
        result[0].Description.Should().Be("Newer"); // Newest first
        result[1].Description.Should().Be("Older");
    }
}
