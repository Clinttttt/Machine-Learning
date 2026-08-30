using FluentValidation;
using MachineLearning.Api.Shared.Behaviors;
using MediatR;
using Xunit;

namespace MachineLearning.Api.Tests.Shared;

public sealed class ValidationBehaviorTests
{
    public sealed record Request(string Value) : IRequest<string>;

    private const string HandlerResult = "handled";

    [Fact]
    public async Task Handle_WithoutValidators_InvokesNextOnce()
    {
        var invocations = 0;
        var behavior = new ValidationBehavior<Request, string>([]);

        var result = await behavior.Handle(new Request("value"), Next, CancellationToken.None);

        Assert.Equal(HandlerResult, result);
        Assert.Equal(1, invocations);

        Task<string> Next(CancellationToken cancellationToken)
        {
            invocations++;
            return Task.FromResult(HandlerResult);
        }
    }

    [Fact]
    public async Task Handle_WithValidRequest_InvokesNextOnce()
    {
        var invocations = 0;
        var behavior = new ValidationBehavior<Request, string>([new RequestValidator()]);

        var result = await behavior.Handle(new Request("value"), Next, CancellationToken.None);

        Assert.Equal(HandlerResult, result);
        Assert.Equal(1, invocations);

        Task<string> Next(CancellationToken cancellationToken)
        {
            invocations++;
            return Task.FromResult(HandlerResult);
        }
    }

    [Fact]
    public async Task Handle_WithInvalidRequest_DoesNotInvokeNext()
    {
        var invocations = 0;
        var behavior = new ValidationBehavior<Request, string>([new RequestValidator()]);

        await Assert.ThrowsAsync<ValidationException>(
            () => behavior.Handle(new Request(string.Empty), Next, CancellationToken.None));

        Assert.Equal(0, invocations);

        Task<string> Next(CancellationToken cancellationToken)
        {
            invocations++;
            return Task.FromResult(HandlerResult);
        }
    }

    private sealed class RequestValidator : AbstractValidator<Request>
    {
        public RequestValidator() => RuleFor(request => request.Value).NotEmpty();
    }
}
