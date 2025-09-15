# Bank Withdrawal API 

## Projects
- `Bank.Domain` — Entities and records (pure domain).
- `Bank.Application` — Use cases, ports (interfaces) and core service logic.
- `Bank.Infrastructure` — Adapters (repositories, event publisher).
- `Bank.Api` — Minimal API w/ Swagger.
- `Bank.Tests` — xUnit tests with Moq.

## Run
```bash
dotnet build
dotnet run --project src/Bank.Api/Bank.Api.csproj
# Swagger at http://localhost:5183/swagger
```

## Endpoint
`POST /bank/withdraw`
```json
{
  "accountId": 1,
  "amount": 100.0,
  "currency": "ZAR"
}
```
Optional header: `Idempotency-Key: <uuid>`

