using System.Diagnostics;
using Bank.Domain;
using Polly;
using Polly.Retry;

namespace Bank.Application;

public sealed class WithdrawalService
{
    private readonly IAccountRepository _accounts;
    private readonly ITransactionRepository _txRepo;
    private readonly IEventPublisher _publisher;
    private readonly AsyncRetryPolicy _retry;

    public WithdrawalService(IAccountRepository accounts, ITransactionRepository txRepo, IEventPublisher publisher)
    {
        _accounts = accounts;
        _txRepo = txRepo;
        _publisher = publisher;
        _retry = Policy
            .Handle<Exception>()
            .WaitAndRetryAsync(3, attempt => TimeSpan.FromMilliseconds(50 * attempt));
    }

    public async Task<WithdrawalResponse> WithdrawAsync(WithdrawalRequest req, CancellationToken ct = default)
    {
        using var activity = new Activity("WithdrawalService.Withdraw").Start();
        activity?.AddTag("bank.account_id", req.AccountId);
        activity?.AddTag("bank.amount", req.Amount);

        if (req.Amount <= 0) return new WithdrawalResponse(false, "Amount must be positive.");

        if (!string.IsNullOrWhiteSpace(req.IdempotencyKey))
        {
            if (await _txRepo.ExistsByIdempotencyKeyAsync(req.IdempotencyKey!, ct))
                return new WithdrawalResponse(true, "Already processed (idempotent).");
        }

        var account = await _accounts.GetByIdAsync(req.AccountId, ct);
        if (account is null) return new WithdrawalResponse(false, "Account not found.");

        try
        {
            account.Withdraw(req.Amount);
        }
        catch (InvalidOperationException ex)
        {
            return new WithdrawalResponse(false, ex.Message);
        }

        // Persist & audit with simple retry for transient faults
        await _retry.ExecuteAsync(async _ =>
        {
            await _accounts.SaveAsync(account, ct);
            await _txRepo.AddAsync(new Transaction
            {
                AccountId = req.AccountId,
                Amount = req.Amount,
                Currency = req.Currency,
                IdempotencyKey = req.IdempotencyKey
            }, ct);
        }, ct);

        var evt = new WithdrawalEvent(req.AccountId, req.Amount, req.Currency, "SUCCESSFUL", DateTimeOffset.UtcNow, req.IdempotencyKey);
        await _publisher.PublishAsync(evt, ct);

        return new WithdrawalResponse(true, "Withdrawal successful.");
    }
}