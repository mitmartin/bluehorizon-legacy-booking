# Blue Horizon Legacy Booking

Blue Horizon Cruise Line is a fictional cruise line used for GitHub Copilot enablement demos. This repository is the **legacy estate** story: a small but credible ASP.NET **.NET Framework 4.8** booking service that can be modernized by running Copilot headlessly from a GitHub Actions pipeline.

Related fictional demo repos: `bluehorizon-platform`, `bluehorizon-excursions-api`, and `bluehorizon-concierge-agent`.

## What is intentionally legacy?

The current app under `src/BlueHorizon.LegacyBooking` uses classic ASP.NET Web API patterns:

- .NET Framework 4.8 and old non-SDK-style `.csproj`
- `packages.config` and NuGet package restore
- `System.Web`, `Global.asax`, and `Web.config`
- Web API 2 controllers returning `IHttpActionResult`
- synchronous repository methods
- `ConfigurationManager`, `appSettings`, and `connectionStrings`
- Newtonsoft.Json configuration in `WebApiConfig`
- no built-in dependency injection
- ADO.NET-style SQL connectivity hook plus in-memory demo data

The domain is cruise reservations: `/api/sailings` exposes available cruises and `/api/bookings` creates reservations.

## Modernization target

The demo modernization issue tracks the target state:

- ASP.NET Core on .NET 9 (`net9.0`)
- SDK-style project
- dependency injection and async repository methods
- `System.Text.Json`
- `appsettings.json` and Azure-ready configuration
- container-ready assets such as `Dockerfile` and `.dockerignore`
- build validation for the modernized project
- no Azure deployment from this repo

## Workflows

### `build.yml` — prove the legacy before state compiles

`build.yml` runs on `windows-latest`, installs NuGet and MSBuild, restores `packages.config`, and builds the .NET Framework solution. The repo is designed this way because .NET Framework targeting packs are available on the hosted Windows runner, not necessarily on every developer machine.

### `modernize.yml` — run Copilot headlessly and open a PR

`modernize.yml` is manually triggered with `workflow_dispatch`. It demonstrates the current best-feasible app modernization pipeline:

1. Create a modernization branch.
2. Try the public-preview **Modernize CLI** (`modernize assess`, `modernize plan create`, `modernize plan execute`) in headless mode.
3. If the preview CLI is unavailable or cannot authenticate unattended, install and run the **GitHub Copilot CLI fallback** non-interactively with `copilot -p "..." --allow-all --no-ask-user`.
4. If both agent paths fail, create a deterministic modernization scaffold/report so a live demo still produces a visible PR.
5. Validate any generated modern project with `dotnet restore` and `dotnet build`.
6. Commit generated changes and open or update a pull request.

The fallback is intentional: the Modernize CLI is public preview, and headless authentication can vary by tenant/runner. The pipeline is therefore reliable for demos while still showing the real Modernize CLI path first.

## Required repository settings and secrets

Minimum settings:

- Actions enabled.
- Workflow permissions set to **Read and write permissions** or this workflow's `contents: write` and `pull-requests: write` permissions honored for `GITHUB_TOKEN`.
- Allow GitHub Actions to create and approve pull requests if your organization requires it.

Optional secrets:

- `COPILOT_TOKEN`: only if your organization supports a Copilot-capable token for headless GitHub Copilot CLI authentication in Actions. Do not hardcode this value.
- Any Modernize CLI/GitHub authentication your tenant requires for public-preview agent execution. The workflow uses `GITHUB_TOKEN` for GitHub operations, but Copilot/Modernize entitlements may require additional configuration.

## Presenter demo script

1. Open the repository on GitHub.
2. Show the legacy code:
   - `src/BlueHorizon.LegacyBooking/BlueHorizon.LegacyBooking.csproj`
   - `src/BlueHorizon.LegacyBooking/Web.config`
   - `src/BlueHorizon.LegacyBooking/Global.asax.cs`
   - `src/BlueHorizon.LegacyBooking/Controllers/BookingsController.cs`
3. Show `.github/workflows/build.yml` and explain that the Windows runner proves the .NET Framework before-state builds.
4. Open **Actions → Modernize with GitHub Copilot → Run workflow**.
5. Keep `use_modernize_cli` checked for the real preview path, target `net9.0`, and branch `copilot/modernize-dotnet9-azure`.
6. Click **Run workflow**.
7. Watch the workflow attempt Modernize CLI assess/plan/execute, then the Copilot CLI fallback if needed.
8. Open the generated PR and review the modernized project, build summary, and any `.github/modernize` artifacts.

## Local development note

This repository intentionally targets .NET Framework 4.8. If your machine lacks the .NET Framework targeting pack, local builds may fail. Use the GitHub Actions `build.yml` workflow as the authoritative build validation for the legacy app.

## Research references

- GitHub Copilot modernization overview: <https://learn.microsoft.com/en-us/azure/developer/github-copilot-app-modernization/overview>
- Modernization agent overview: <https://learn.microsoft.com/en-us/azure/developer/github-copilot-app-modernization/modernization-agent/overview>
- Modernize CLI quickstart: <https://learn.microsoft.com/en-us/azure/developer/github-copilot-app-modernization/modernization-agent/quickstart>
- Modernize CLI commands: <https://learn.microsoft.com/en-us/azure/developer/github-copilot-app-modernization/modernization-agent/cli-commands>
