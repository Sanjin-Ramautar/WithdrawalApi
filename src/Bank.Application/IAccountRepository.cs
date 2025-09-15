using Bank.Domain;

namespace Bank.Application;

public interface IAccountRepository
{
    Task<Account?> GetByIdAsync(long accountId, CancellationToken ct);
    Task SaveAsync(Account account, CancellationToken ct);
}