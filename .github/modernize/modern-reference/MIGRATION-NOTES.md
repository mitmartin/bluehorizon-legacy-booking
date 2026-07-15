# Modernization notes — Blue Horizon Booking Service

**From:** ASP.NET Web API on **.NET Framework 4.8** (`src/BlueHorizon.LegacyBooking`)
**To:** ASP.NET Core Web API on **.NET 9** (`src/BlueHorizon.BookingApi`)

This PR modernizes the booking service while preserving its public contract: the `GET /api/sailings`, `GET /api/sailings/{code}`, `GET /api/bookings`, `GET /api/bookings/{confirmationNumber}`, and `POST /api/bookings` endpoints behave the same, plus a new `GET /health`.

## What changed and why

| Area | Before (legacy) | After (modern) |
|---|---|---|
| Target framework | .NET Framework 4.8 | **.NET 9** (`net9.0`) |
| Project format | `packages.config` + full MSBuild `.csproj` | **SDK-style** `.csproj` with `PackageReference` |
| Hosting | `System.Web` / IIS, `Global.asax`, `WebApiConfig` | **Minimal hosting** (`WebApplication`) in `Program.cs` |
| Web framework | `System.Web.Http` (`ApiController`) | **ASP.NET Core** (`ControllerBase` + `[ApiController]`) |
| Dependency injection | Repository `new`-ed up inside each controller | **Built-in DI** — `IBookingRepository` registered as a singleton and constructor-injected |
| Async | Synchronous actions & data access | **`async`/`await`** end to end |
| JSON | `Newtonsoft.Json` + `CamelCasePropertyNamesContractResolver` | **`System.Text.Json`** with camelCase policy |
| Configuration | `Web.config` `appSettings` / `connectionStrings` via `ConfigurationManager` | **`appsettings.json`** + `IConfiguration` (env-var overridable) |
| Data access | `System.Data.SqlClient` (sync) | **`Microsoft.Data.SqlClient`** (async) |
| Concurrency | `lock (SyncRoot)` | **`SemaphoreSlim`** (async-friendly) |
| Validation | Manual `BadRequest("...")` strings | **`ValidationProblem`** (RFC 7807 ProblemDetails) |
| Models | Mutable classes | `Sailing`/`Booking` classes with `required` members; `BookingRequest` is a **record** |
| Dates | `DateTime` | `DateOnly` (departure) / `DateTimeOffset` (created) |
| Deployment | IIS | **Multi-stage Dockerfile** (Azure Container Apps–ready) |

## Preserved behavior
- Same routes and HTTP semantics (200 / 201 / 400 / 404).
- Same in-memory seed data (3 sailings, 2 bookings) and the same booking rules: sailing must exist, enough cabins must remain, cabin count is decremented, total = starting price × guests.
- The optional SQL connectivity probe (`DataMode = SqlServer` + `BookingDatabase` connection string) is preserved, now async and configuration-driven.

## Validation
- `dotnet build -c Release` — succeeds (0 warnings, 0 errors) on .NET 9.
- Smoke-tested: `GET /health`, `GET /api/sailings`, `POST /api/bookings` (valid → 201), and invalid `POST` → 400, all confirmed.

## Follow-ups (not in this PR)
- Replace the in-memory store with EF Core + Azure SQL (managed identity).
- Add OpenAPI/Swagger and integration tests.
- Wire CI to build/test the modern project and deploy to Azure Container Apps via `azd`.
