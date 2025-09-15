using Bank.Application;
using Bank.Domain;
using Bank.Infrastructure;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Observability
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// DI
builder.Services.AddSingleton<IAccountRepository>(sp => new InMemoryAccountRepository(new[]
{
    new Account(1, balance: 1000m),
    new Account(2, balance: 50m)
}));
builder.Services.AddSingleton<ITransactionRepository, InMemoryTransactionRepository>();
builder.Services.AddSingleton<IEventPublisher, NoOpEventPublisher>();
//builder.Services.AddSingleton<IEventPublisher, SNSEventPublisher>();
builder.Services.AddScoped<WithdrawalService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapPost("/bank/withdraw", async (
    [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
    [FromBody] WithdrawDto dto,
    WithdrawalService service,
    CancellationToken ct) =>
{
    var res = await service.WithdrawAsync(new WithdrawalRequest(dto.AccountId, dto.Amount, dto.Currency ?? "ZAR", idempotencyKey), ct);
    return res.Success ? Results.Ok(res) : Results.BadRequest(res);
})
.WithName("Withdraw")
.Produces<WithdrawalResponse>(200)
.Produces<WithdrawalResponse>(400);

app.Run();

public sealed class WithdrawDto
{
    public long AccountId { get; init; }
    public decimal Amount { get; init; }
    public string? Currency { get; init; }
}