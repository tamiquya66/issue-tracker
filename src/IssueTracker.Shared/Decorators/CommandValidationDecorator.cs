using CSharpFunctionalExtensions;
using IssueTracker.Shared.Abstractions;
using IssueTracker.Shared.Validation;

namespace IssueTracker.Shared.Decorators;

public sealed class CommandValidationDecorator<TResponse, TCommand>(
    ICommandHandler<TResponse, TCommand> inner,
    ValidationExecutor<TCommand> validator)
    : ICommandHandler<TResponse, TCommand>
    where TCommand : ICommand
{
    public Task<Result<TResponse, Error>> Handle(
        TCommand command,
        CancellationToken cancellationToken)
    {
        return validator.ExecuteAsync(
            command,
            token => inner.Handle(command, token),
            cancellationToken);
    }
}