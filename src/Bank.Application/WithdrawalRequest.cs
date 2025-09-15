namespace Bank.Application;

public sealed record WithdrawalRequest(long AccountId, decimal Amount, string Currency = "ZAR", string? IdempotencyKey = null);