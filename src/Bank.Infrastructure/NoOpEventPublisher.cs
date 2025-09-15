using Bank.Application;
using Bank.Domain;
using Microsoft.Extensions.Logging;

namespace Bank.Infrastructure;

public sealed class NoOpEventPublisher : IEventPublisher
{
    private readonly ILogger<NoOpEventPublisher> _logger;
    public NoOpEventPublisher(ILogger<NoOpEventPublisher> logger) => _logger = logger;

    public Task PublishAsync(WithdrawalEvent evt, CancellationToken ct)
    {
        _logger.LogInformation("Event (no-op) published: {Json}", evt.ToJson());
        return Task.CompletedTask;
    }
}