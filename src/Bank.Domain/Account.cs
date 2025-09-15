namespace Bank.Domain;

public sealed class Account
{
    public long Id { get; init; }
    public decimal Balance { get; private set; }
    public string Currency { get; init; } = "ZAR";
    public int Version { get; private set; } // optimistic concurrency

    public Account(long id, decimal balance, string currency = "ZAR", int version = 0)
    {
        Id = id;
        Balance = balance;
        Currency = currency;
        Version = version;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");
        if (Balance < amount) throw new InvalidOperationException("Insufficient funds.");
        Balance -= amount;
        Version++;
    }
}