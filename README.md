# ETicketingSystem

E-Ticketing backend and frontend solution built with:

- ASP.NET Core 8 Web API
- EF Core + PostgreSQL
- React (Vite) frontend

## Projects

- `ETicketingSystem.API` - API entry point
- `ETicketingSystem.Services` - business logic/services
- `ETicketingSystem.Repository` - repositories + EF `DbContext`
- `ETicketingSystem.Domain` - domain entities
- `ETicketingSystem.Shared` - shared DTOs/enums/constants
- `ETicketingSystem.Frontend` - React frontend (JSX)

## Database ERD

```mermaid
flowchart LR
    Tickets --> Orders
    Orders --> Transactions
    Transactions --> LedgerEntries
```

Core entities:

- `Tickets(Id, Code, Name, Price, QuotaTotal, QuotaRemaining, Xmin, IsActive, CreatedAt, UpdatedAt)`
- `Orders(Id, OrderNumber, TicketId, Quantity, UnitPrice, TotalAmount, Status, CreatedAt, UpdatedAt)`
- `Transactions(Id, OrderId, PaymentMethod, Status, GatewayReference, RequestedAt, CompletedAt)`
- `LedgerEntries(Id, TransactionId, EntryType, AccountCode, Amount, EntryTimestamp)`

## Run Locally (Without Docker)

### Backend

1. Ensure PostgreSQL is running and matches connection string in `ETicketingSystem.API/appsettings.json`.
2. Run API:

```bash
cd ETicketingSystem.API
dotnet run
```

API default URLs include:
- `https://localhost:7018`
- `http://localhost:5066`

### Frontend

```bash
cd ETicketingSystem.Frontend
npm install
npm run dev
```

Frontend default URL:
- `http://localhost:5173`

## Run With Docker Compose

From repository root:

```bash
docker compose up --build
```

Services:
- API: `http://localhost:5066`
- PostgreSQL: `localhost:5432`

To stop:

```bash
docker compose down
```

To remove DB volume data too:

```bash
docker compose down -v
```

## Notes

- API uses environment variable override in Docker:
  - `ConnectionStrings__DefaultConnection=Host=postgres;Port=5432;Database=ETicketingDb;Username=postgres;Password=P@ssw0rd`
- CORS is configured for local frontend origin (`http://localhost:5173`).

## Transaction Safety and Crash Consistency

Checkout flow is protected by a database transaction (`BeginTransactionAsync`) in the service layer.

Inside a single transaction boundary, the system performs:

- Ticket quota decrement
- Order creation
- Payment transaction creation
- Double-entry ledger insert (debit + credit) on successful payment

If any step fails, transaction rollback is executed so partial updates are never committed.
This guarantees ledger consistency (no orphan debit/credit entry) and keeps quota/order/payment data synchronized.

For concurrent buyers, `DbUpdateConcurrencyException` is handled by clearing the EF Core change tracker and retrying checkout logic in a controlled loop. If retries still fail, API returns conflict (`409`) without persisting inconsistent state.
