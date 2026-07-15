# Migration Notes: BlueHorizon.LegacyBooking

This document summarizes the modernization of `src/BlueHorizon.LegacyBooking` from an
ASP.NET .NET Framework 4.8 Web API project to an SDK-style ASP.NET Core project
targeting **.NET 9.0**.

## Summary

The project was migrated **in place** (same folder, same public endpoints) from a legacy
`System.Web.Http`-based Web API application to a modern minimal-hosting ASP.NET Core
application. All existing `sailings` and `bookings` endpoints and their behavior were
preserved.

## Key Changes

### Project file
- Converted `BlueHorizon.LegacyBooking.csproj` from the old non-SDK MSBuild format to
  `Microsoft.NET.Sdk.Web`, targeting `net9.0`.
- Removed all `<Reference>` items with `HintPath`s pointing at `packages\...` (NuGet
  packages are now restored via `PackageReference`).
- Removed the `Microsoft.WebApplication.targets` import and IIS Express project GUIDs —
  no longer needed under the SDK-style project system.
- Added a `PackageReference` for `Microsoft.Data.SqlClient` (replacing the legacy
  `System.Data.SqlClient` usage).

### Removed framework-only files
The following files are specific to `System.Web` hosting and have no equivalent in
ASP.NET Core; they were deleted:
- `packages.config` (replaced by `PackageReference` in the `.csproj`)
- `Global.asax` / `Global.asax.cs` (replaced by `Program.cs` minimal hosting)
- `Web.config`, `Web.Debug.config`, `Web.Release.config` (replaced by
  `appsettings.json` / `appsettings.Development.json` and environment variables)
- `App_Start/WebApiConfig.cs` (route registration and JSON formatter configuration are
  now done in `Program.cs` via `AddControllers()`/`AddJsonOptions()`)
- `Properties/AssemblyInfo.cs` (assembly metadata is now generated automatically by the
  SDK; no longer required)

### Hosting model
- Added `Program.cs` using the ASP.NET Core minimal hosting model
  (`WebApplication.CreateBuilder` / `builder.Build()` / `app.Run()`).
- Registers MVC controllers, configures `System.Text.Json` with camelCase property
  naming (replacing `Newtonsoft.Json` + `CamelCasePropertyNamesContractResolver`), and
  registers `IBookingRepository` in the DI container as a singleton (preserving the
  original in-memory, process-lifetime data store semantics).

### Controllers
- `SailingsController` and `BookingsController` were converted from
  `System.Web.Http.ApiController` to `Microsoft.AspNetCore.Mvc.ControllerBase`, decorated
  with `[ApiController]` and attribute routing (`[Route("api/sailings")]` /
  `[Route("api/bookings")]`).
- Actions are now `async Task<IActionResult>` and call into an injected
  `IBookingRepository` instead of a `new`'d-up concrete repository.
- Endpoint URLs, HTTP verbs, status codes, and payload shapes are unchanged from the
  legacy implementation.

### Repository
- Introduced `IBookingRepository` and made `LegacyBookingRepository` implement it, with
  all methods converted to `Task`-returning async equivalents
  (`GetSailingsAsync`, `GetSailingAsync`, `GetBookingsAsync`, `GetBookingAsync`,
  `CreateBookingAsync`).
- Replaced `System.Data.SqlClient` with `Microsoft.Data.SqlClient` for the
  `DataMode=SqlServer` connectivity check, using `OpenAsync`/`ExecuteScalarAsync`.
- Replaced `ConfigurationManager.AppSettings`/`ConnectionStrings` with constructor-injected
  `IConfiguration`, reading `DataMode` and the `BookingDatabase` connection string from
  `appsettings.json` (`ConnectionStrings:BookingDatabase`).
- In-memory sailings/bookings sample data and business rules (cabin availability checks,
  confirmation number generation, pricing) are unchanged.

### JSON serialization
- Replaced `Newtonsoft.Json` with the built-in `System.Text.Json`, configured for
  camelCase property names via `AddJsonOptions` in `Program.cs`.

### Configuration
- Added `appsettings.json` with `DataMode`, `BookingHoldMinutes`, `LoyaltyApiBaseUrl`, and
  a `ConnectionStrings:BookingDatabase` entry, mirroring the values previously found in
  `Web.config`.
- Added `appsettings.Development.json` for environment-specific logging overrides.

### Containerization
- Added a multi-stage `Dockerfile` in `src/BlueHorizon.LegacyBooking` that restores,
  builds, and publishes the project with the .NET 9 SDK image, then runs it on the
  lightweight ASP.NET runtime image, listening on port 8080.

## Out of Scope

- The solution file (`BlueHorizon.LegacyBooking.sln`), `README.md`, and `.github`
  workflows were intentionally left untouched.
- No deployment was performed as part of this migration; the Dockerfile is provided for
  future containerized deployment but has not been built/pushed to any registry.
