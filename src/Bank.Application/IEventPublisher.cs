using Bank.Domain;

namespace Bank.Application;

public interface IEventPublisher
{
    Task PublishAsync(WithdrawalEvent evt, CancellationToken ct);

}