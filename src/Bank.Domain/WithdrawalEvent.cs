using System.Text.Json;

namespace Bank.Domain;

public sealed record WithdrawalEvent(long AccountId, decimal Amount, string Currency, string Status, DateTimeOffset OccurredAt, string? IdempotencyKey = null)
{
    public string ToJson() => JsonSerializer.Serialize(this);
}