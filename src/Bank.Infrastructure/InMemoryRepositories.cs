using System.Collections.Concurrent;
using Bank.Application;
using Bank.Domain;

namespace Bank.Infrastructure;

// Simple in-memory stores for demo and unit testing
public sealed class InMemoryAccountRepository : IAccountRepository
{
    private readonly ConcurrentDictionary<long, Account> _accounts = new();

    public InMemoryAccountRepository(IEnumerable<Account>? seed = null)
    {
        if (seed != null)
        {
            foreach (var a in seed) _accounts[a.Id] = a;
        }
    }

    public Task<Account?> GetByIdAsync(long accountId, CancellationToken ct)
    {
        _accounts.TryGetValue(accountId, out var account);
        // Return a copy to simulate detached entity
        return Task.FromResult<Account?>(account is null ? null : new Account(account.Id, account.Balance, account.Currency, account.Version));
    }

    public Task SaveAsync(Account account, CancellationToken ct)
    {
        _accounts.AddOrUpdate(account.Id, account, (_, __) => account);
        return Task.CompletedTask;
    }
}

public sealed class InMemoryTransactionRepository : ITransactionRepository
{
    private readonly ConcurrentDictionary<string, bool> _idempotency = new(StringComparer.Ordinal);
    private readonly List<Transaction> _tx = new();

    public Task AddAsync(Transaction transaction, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(transaction.IdempotencyKey))
            _idempotency.TryAdd(transaction.IdempotencyKey!, true);

        lock (_tx) _tx.Add(transaction);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsByIdempotencyKeyAsync(string idempotencyKey, CancellationToken ct)
    {
        return Task.FromResult(_idempotency.ContainsKey(idempotencyKey));
    }
}