using Bank.Domain;

namespace Bank.Application;

public interface ITransactionRepository
{
    Task AddAsync(Transaction transaction, CancellationToken ct);
    Task<bool> ExistsByIdempotencyKeyAsync(string idempotencyKey, CancellationToken ct);
}