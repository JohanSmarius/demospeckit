using Bunit;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TodoApp.Commands;
using TodoApp.Components.Shared;

namespace TodoApp.ComponentTests.Components;

public class TodoInputTests : TestContext
{
    [Fact]
    public void TodoInput_ValidDescription_CallsAddCommand()
    {
        // Arrange
        var mockMediator = new Mock<IMediator>();
        mockMediator.Setup(m => m.Send(It.IsAny<AddTodoCommand>(), default))
            .ReturnsAsync(Guid.NewGuid());
        
        Services.AddSingleton(mockMediator.Object);
        
        var cut = RenderComponent<TodoInput>();
        var input = cut.Find("input");
        var button = cut.Find("button");
        
        // Act
        input.Input("Buy groceries");
        button.Click();
        
        // Assert
        mockMediator.Verify(m => m.Send(It.Is<AddTodoCommand>(c => c.Description == "Buy groceries"), default), Times.Once);
    }
    
    [Fact]
    public void TodoInput_EmptyDescription_ShowsErrorMessage()
    {
        // Arrange
        var mockMediator = new Mock<IMediator>();
        mockMediator.Setup(m => m.Send(It.IsAny<AddTodoCommand>(), default))
            .ThrowsAsync(new TodoApp.Exceptions.ValidationException("Todo description cannot be empty"));
        
        Services.AddSingleton(mockMediator.Object);
        
        var cut = RenderComponent<TodoInput>();
        var button = cut.Find("button");
        
        // Act
        button.Click();
        
        // Assert
        cut.Markup.Should().Contain("cannot be empty");
    }
    
    [Fact]
    public void TodoInput_ClearsInputAfterAdd()
    {
        // Arrange
        var mockMediator = new Mock<IMediator>();
        mockMediator.Setup(m => m.Send(It.IsAny<AddTodoCommand>(), default))
            .ReturnsAsync(Guid.NewGuid());
        
        Services.AddSingleton(mockMediator.Object);
        
        var cut = RenderComponent<TodoInput>();
        var input = cut.Find("input");
        var button = cut.Find("button");
        
        // Act
        input.Input("Buy groceries");
        button.Click();
        
        // Assert
        input.GetAttribute("value").Should().BeNullOrEmpty();
    }
}
