using Bank.Application;
using Bank.Domain;
using Bank.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Bank.Tests;

public class WithdrawalServiceTests
{
    [Fact]
    public async Task Withdraw_Succeeds_When_Sufficient_Balance()
    {
        var accounts = new InMemoryAccountRepository(new [] { new Account(1, 500m) });
        var tx = new InMemoryTransactionRepository();
        var publisher = new NoOpEventPublisher(new NullLogger<NoOpEventPublisher>());
        var service = new WithdrawalService(accounts, tx, publisher);

        var res = await service.WithdrawAsync(new WithdrawalRequest(1, 100m));

        Assert.True(res.Success);
        Assert.Equal("Withdrawal successful.", res.Message);
    }

    [Fact]
    public async Task Withdraw_Fails_On_Insufficient_Funds()
    {
        var accounts = new InMemoryAccountRepository(new [] { new Account(1, 50m) });
        var tx = new InMemoryTransactionRepository();
        var publisher = new NoOpEventPublisher(new NullLogger<NoOpEventPublisher>());
        var service = new WithdrawalService(accounts, tx, publisher);

        var res = await service.WithdrawAsync(new WithdrawalRequest(1, 100m));

        Assert.False(res.Success);
        Assert.Equal("Insufficient funds.", res.Message);
    }

    [Fact]
    public async Task Withdraw_Is_Idempotent_With_Key()
    {
        var accounts = new InMemoryAccountRepository(new [] { new Account(1, 500m) });
        var tx = new InMemoryTransactionRepository();
        var publisher = new NoOpEventPublisher(new NullLogger<NoOpEventPublisher>());
        var service = new WithdrawalService(accounts, tx, publisher);

        var key = "abc-123";
        var first = await service.WithdrawAsync(new WithdrawalRequest(1, 100m, "ZAR", key));
        var second = await service.WithdrawAsync(new WithdrawalRequest(1, 100m, "ZAR", key));

        Assert.True(first.Success);
        Assert.True(second.Success);
        Assert.Equal("Already processed (idempotent).", second.Message);
    }

    [Fact]
    public async Task Withdraw_Validates_Positive_Amount()
    {
        var accounts = new InMemoryAccountRepository(new [] { new Account(1, 500m) });
        var tx = new InMemoryTransactionRepository();
        var publisher = new NoOpEventPublisher(new NullLogger<NoOpEventPublisher>());
        var service = new WithdrawalService(accounts, tx, publisher);

        var res = await service.WithdrawAsync(new WithdrawalRequest(1, 0m));

        Assert.False(res.Success);
        Assert.Equal("Amount must be positive.", res.Message);
    }

    [Fact]
    public async Task Withdraw_UsesPublisher_Interface()
    {
        var accounts = new InMemoryAccountRepository(new [] { new Account(1, 500m) });
        var tx = new InMemoryTransactionRepository();
        var publisherMock = new Mock<IEventPublisher>();
        var service = new WithdrawalService(accounts, tx, publisherMock.Object);

        var res = await service.WithdrawAsync(new WithdrawalRequest(1, 100m));

        Assert.True(res.Success);
        publisherMock.Verify(p => p.PublishAsync(It.IsAny<WithdrawalEvent>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}