# TicketTracker (C# + ASP.NET Core Web API + Dapper + PostgreSQL) + Static HTML/DOM Frontend

This repo contains a Visual Studio-friendly starter skeleton for a full-stack app that demonstrates:
- OOP/SOLID layering (Domain -> Application -> Infrastructure -> Controllers)
- REST API in ASP.NET Core
- Dapper + PostgreSQL (via Npgsql) with real SQL (joins/indexes/paging)
- Plain HTML + JavaScript DOM + fetch frontend

## Prerequisites
- .NET 8 SDK (recommended)
- PostgreSQL running locally
- pgAdmin 4 (optional GUI for PostgreSQL)

## 1) Create the database
1. Create a database named `tickettracker` in PostgreSQL.
2. Run the schema script:
   - `db/postgres_schema.sql`

## 2) Configure API connection string
Edit `TicketTracker.Api/appsettings.json`:

```json
"ConnectionStrings": {
  "Default": "Host=localhost;Port=5432;Database=tickettracker;Username=postgres;Password=YOUR_PASSWORD"
}
```

## 3) Run the API
From the repo root:

```bash
cd TicketTracker.Api
dotnet restore
dotnet run
```

Swagger should be available at:
- https://localhost:5001/swagger (if using HTTPS)
- or the HTTP port printed in the console

## 4) Run the frontend
Option A (quick): open `TicketTracker.Web/index.html` in your browser.

Option B (recommended): serve it via a local static server so relative paths behave nicely, e.g.:

```bash
cd TicketTracker.Web
python -m http.server 8080
```

Then open:
- http://localhost:8080

## 5) Notes
- Authentication is stubbed with a fake user context in the controllers (see `CurrentUser`). Replace with JWT later.
- This skeleton is designed for learning + interview prep, not production hardening.

## Key endpoints
- GET    /api/tickets
- GET    /api/tickets/{id}
- POST   /api/tickets
- PUT    /api/tickets/{id}
- POST   /api/tickets/{id}/assign
- POST   /api/tickets/{id}/close
- GET    /api/tickets/{id}/comments
- POST   /api/tickets/{id}/comments
