namespace Bank.Domain;

public enum TransactionType { Withdrawal }

public sealed class Transaction
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public long AccountId { get; init; }
    public decimal Amount { get; init; }
    public string Currency { get; init; } = "ZAR";
    public TransactionType Type { get; init; } = TransactionType.Withdrawal;
    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
    public string? IdempotencyKey { get; init; }
}