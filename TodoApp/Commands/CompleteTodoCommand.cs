using MediatR;

namespace TodoApp.Commands;

public record CompleteTodoCommand(Guid Id, bool IsComplete) : IRequest<Unit>;
