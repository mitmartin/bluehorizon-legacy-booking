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

`modernize.yml` is manually triggered with `workflow_dispatch`. It modernizes the legacy project **in place** (retargets the `.csproj`, deletes framework-only files, refactors controllers/repository/models) so the PR is a real transformation diff. It runs in tiers, highest fidelity first:

1. Create a modernization branch.
2. (best effort) Try the public-preview **Modernize CLI** assessment.
3. **The real agent:** if the `COPILOT_GITHUB_TOKEN` secret is set, install and run the **GitHub Copilot CLI headlessly** (`copilot -p "<modernization prompt>" --allow-all --disable-builtin-mcps`). It edits the code in place.
4. **Gate:** the agent's result is used only if it produces a **buildable `net9.0` project** (`dotnet build` succeeds).
5. **Fallback:** if no token is set or the agent's output doesn't build, apply a curated, build-validated **reference modernization** in place.
6. Validate the final project with `dotnet build`, commit, and open/update the PR (the PR body states which path produced it).

This way, with a token the PR is genuinely produced by Copilot in CI; without one, the demo still yields a complete, compiling PR.

## Make the modernization *actually run* (real Copilot in CI)

By default the pipeline falls back to the curated reference. To have the **GitHub Copilot CLI do the modernization for real**, give the runner a Copilot-entitled token:

1. **Create a fine-grained PAT** on a Copilot-licensed account (e.g. `mitmartin`):
   GitHub → **Settings → Developer settings → Personal access tokens → Fine-grained tokens → Generate new token**.
   - **Resource owner:** your account. **Repository access:** this repo is enough (or "All repositories").
   - **Permissions → Account permissions → "Copilot Requests" → Access: Read-only.** *(This is the permission the Copilot CLI requires. Classic `ghp_` tokens are NOT supported — must be a fine-grained `github_pat_…` token.)*
   - *(Optional)* Repository permissions → **Contents: Read** and **Pull requests: Read**, if you want the agent's built-in GitHub tools to read the repo. Not required for the modernization itself (git push + PR use the Actions token).
2. **Add it as a repo secret** named exactly **`COPILOT_GITHUB_TOKEN`**:
   Repo → **Settings → Secrets and variables → Actions → New repository secret**. Never commit the token.
3. **Run the workflow.** Tier 3 (the agent) will run; if its output builds, that's what lands in the PR (the PR body confirms "produced by the GitHub Copilot CLI").

> The Copilot CLI checks `COPILOT_GITHUB_TOKEN` → `GH_TOKEN` → `GITHUB_TOKEN` in order. The Actions `GITHUB_TOKEN` has no Copilot seat, which is why a dedicated `COPILOT_GITHUB_TOKEN` (highest precedence) is required.

## Required repository settings and secrets

Minimum settings:

- Actions enabled.
- Workflow permissions set to **Read and write permissions** (or honor this workflow's `contents: write` / `pull-requests: write`).
- Allow GitHub Actions to create and approve pull requests if your organization requires it.

Secrets:

- **`COPILOT_GITHUB_TOKEN`** *(optional but recommended)*: a fine-grained PAT with the **Copilot Requests** permission. Present → the real Copilot agent runs; absent → the curated reference fallback is used. See "Make the modernization actually run" above.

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
