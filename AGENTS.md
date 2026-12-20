# AGENTS.md

## How to use this file

This is the **global contract** for this repository: build/run, safety, critical config and routing.
Keep it short. Before editing an area, read its playbook and use the matching project skill:

| Area | Playbook | Skill |
|---|---|---|
| Orientation: architecture, routes, data model | `docs/agents/project-map.md` | — |
| Properties, units, tenants, guarantors | `docs/agents/core-data.md` | — |
| Lease lifecycle, rent updates, termination, litigation dossier | `docs/agents/leases.md` | — |
| Rents, payments, monthly processing | `docs/agents/rents.md` | — |
| Contracts, guarantor, contract documents | `docs/agents/contracts.md` | `contracts-smoke` |
| Expenses, IRS/IMI/VPT, dashboards | `docs/agents/finance.md` | — |
| Documents, templates, messages, calendar, maps, admin, auth | `docs/agents/operations.md` | — |
| Notifications and alerts | `docs/agents/notifications.md` | — |
| Localization, resources, user manuals | `docs/agents/localization.md` | `localization-audit` |
| Shared UI components and PDF viewer | `docs/agents/ui.md` | `ui-verify` |
| Release, commit, push, CD | `docs/agents/release.md` | `release-check` |

Playbooks are agent documentation, not end-user manuals. Do not put secrets, credentials or tenant
PII in them.

## Repo shape

- **Product is single-user (one landlord).** Do not design or describe flows as multi-user. ASP.NET Identity/`AspNetUsers` and the `X-User-Id` header exist only for technical reasons (the single login and manual API calls to the notifications endpoint) — they do not mean multi-user support.
- `PropertyManagerFL.sln` is the build boundary: Core, Application, Infrastructure, Api, UI,
  EmailService. Five other `.csproj` files sit outside it (`Client.Infrastrucure` [sic], `Shared`,
  `Sql`, `Logging`, `Application/Shared/CommonLayer`); `Logging` is empty but referenced by Api.
- User docs: `README.md` / `README-EN.md` plus `docs/*.md` (Portuguese canonical, short English
  TL;DR; `INSTALL-NEW-PC.en.md` and `screenshots.en.md` are full EN mirrors). Keep them in sync when
  ports, scripts, secrets or Syncfusion versions change.
- In-app docs: `PropertyManagerFL.UI/docs/Help.md` (PT canonical) + `Help.en/es/fr.md` and
  `GuiaOperacoes.md` (PT). `Components/Help/HelpDialog.razor` loads them by `FileName`; the top bar
  opens them with `?` and the book icon.
- Two web apps must run together: API and UI. UI is Blazor Server; it calls the API via
  `ApiWrappers/*` and also references Infrastructure directly (repositories registered in
  `UI/Configuration/DependencyInjectionConfig.cs`). Stop manual `dotnet run` instances after a smoke
  test and free ports 5000/5001/5152/7181.
- API/UI DI, AutoMapper and FluentValidation live in parallel `Configuration/*.cs` files; changes
  often need both. Entry points: `Api/Program.cs`, `UI/Program.cs`.

## Commands / verification

- Build: `dotnet build PropertyManagerFL.sln`.
- Tests: `dotnet test PropertyManagerFL.Tests/PropertyManagerFL.Tests.csproj`.
- Run: set `$env:ASPNETCORE_ENVIRONMENT = 'Development'`, then `dotnet run --project
  PropertyManagerFL.Api` and `dotnet run --project PropertyManagerFL.UI`. Production does not load
  user-secrets; supply env vars if the shell is Production.
- Development Kestrel: API `https://localhost:5001;http://localhost:5000`, UI
  `https://localhost:7181;http://localhost:5152`. IIS Production is API `http://localhost:4300`,
  UI `https://localhost:4310`; only in scope after an explicit deploy request.
- Verification = build + tests + smoke the touched flow and one untouched related flow. Use
  `release-check` before commit/push/CD.
- For shared UI components, reproduce and measure the real DOM first; change the host screen, not
  the shared default. One scoped change per iteration; do not loop speculatively (the user is
  cost-sensitive).
- If the build fails with MSB3027/MSB3021, stop `PropertyManagerFL.Api`/`UI` (VS debug can relaunch
  them); do not kill Visual Studio. `jQuery is not defined` in the browser console is pre-existing
  noise; ignore unless a flow fails.

## Safety and authorization

- Do not delete or "clean" user data (leases, tenants, contracts, documents, notifications, `Notas`,
  DB rows) without explicit authorization. Report unrelated anomalies and leave them untouched.
- Do not commit, push, force-push, open a PR or dispatch CD without explicit authorization.
- Never run repository SQL scripts against the Production database. Never copy files into IIS by
  hand to fix a publish; fix the publish rule and redeploy.
- Never commit secrets, credentials, tenant PII or generated tenant documents.

## Critical config

- Both web projects use `UserSecretsId`; checked-in `PMConnection` points at
  `DESKTOP-SLIMNUD\SQLEXPRESS` and must be overridden locally.
- `BaseUrl` exists only in UI `appsettings.Development/Production`. Development must be
  `https://localhost:5001/api`; Production uses `http://localhost:4300/api`. UI wrappers,
  `WrapperNotifications.HubUrl` and `FileUploadComponent` derive from it.
- `ApiKey` is the real API gate (`ApiKeyMiddleware`); JWT is mostly unused/misconfigured. Do not
  assume `[Authorize]` protects endpoints.
- `SyncfusionLicenseKey` is a placeholder but registered in both `Program.cs`; a valid key is needed.
- The Google Maps key is configured as `GoogleMaps:ApiKey` (user-secrets in Development, environment
  variable in Production). `UI/Pages/_Layout.cshtml` loads the Maps script only when it is set. Never
  commit a key.
- UI culture is DB-driven (`ApplicationSettings.DefaultLanguage`) and persisted in
  `.AspNetCore.Culture`; details in `docs/agents/localization.md`.
- **Proprietário (senhorio único)**: configure first at `/ProprietarioPage` — it is the real person
  behind the login, the sender of all letters (`NomeSenhorio`, `MoradaSenhorio`,
  `CodigoPostalSenhorio`) and the first outorgante of contracts. One row in `Proprietarios`; never
  create a second. Validation and document rules: `docs/agents/core-data.md` and
  `docs/agents/operations.md`.
- SDK is pinned by `global.json` to 10.0.404 (`rollForward: latestPatch`); solution projects target
  `net10.0`; the 5 orphan projects still target `net6.0`.

## Data and runtime assets

- DB setup: run `SqlData_Script/PropertyManagerDB.sql` (creates `PropertyManagerDB` if missing; it
  requires a new/empty DB and stops with an explicit error otherwise). Existing Dev/test DBs use the
  idempotent migrations in `Infrastructure/Database/` (never the snapshot). EF migrations are
  disabled. See `docs/DATABASE.md`.
- `Api/Reports/Docs` holds 22 runtime assets: 20 `.dotx` (5 families × 4 languages), a Portuguese
  `.docx` copy of the contract and a Portuguese-only denúncia document. They are copied to publish;
  never fix a missing IIS folder by hand. Contract/guarantor/NIF rules: `docs/agents/contracts.md`.
  Template/mail-merge details: `docs/agents/operations.md`.
- Notification rules, dedupe and completion semantics: `docs/agents/notifications.md`.

## Code traps

- Compile-time exclusions mean edits have no effect unless the csproj changes:
  `Api/Controllers/LoginAccessController.cs`, `Api/Filter/AuthorizationFilterAttribute.cs`,
  `Infrastructure/Services/AppManagerServices/**`, `UI/Pages/Admin/ViewLogins.razor`,
  `UI/wwwroot/EstateAgency/**`.
- Do not hand-edit generated files: `Core/Datasets/TableAdapters.Designer.cs`,
  `UI/Resources/*Designer.cs`, `UI/Data/Scheduler/ScheduleData.cs`.
- UI consistency (full rules in `docs/agents/ui.md`): reuse app components
  (`ConfirmDeleteComponent`/`ConfirmAppWarning`, `SfDialog`, `SfButton`, `SfGrid`, `SfToast`),
  never use native JS `confirm`/`alert`, use Font Awesome 6 icon names, and keep any simple HTML
  controls on `theme-tokens.css` tokens; verify light/dark themes in the browser.
- Add AutoMapper profiles to both `Api/Configuration/AutoMapperConfig.cs` and
  `UI/Configuration/AutoMapperConfig.cs`; the UI registers only a subset.
- `LookupTablesController` passes raw table/column names into `LookupTableRepository`; changing that
  shape affects UI wrappers too.
- The legacy `Infrastructure/Services/CommonServices/MailMergeService.cs` was removed (unused, with a
  hardcoded old path). Do not reintroduce it; the active flow is
  `Api/Controllers/MailMergeController.cs` + `Api/Helpers/ContractDocumentProcessor.cs`.
- ~188 `NotImplementedException` throws exist across wrappers/repositories; check for stubs before
  debugging callers.

## Deployment

- CI (`.github/workflows/ci.yml`) builds/tests only. CD (`.github/workflows/cd.yml`) is manual
  (`workflow_dispatch`) and publishes API to `C:\inetpub\wwwroot\PropertyManagerFL\Api` (HTTP 4300)
  and UI to `...\UI` (HTTPS 4310). The runner must be registered in this repository with the
  `iis-propertymanager` label. CD injects `PM_GOOGLE_MAPS_KEY` as `GoogleMaps:ApiKey` in the UI
  `web.config`. Secrets, IIS setup and ACLs: `docs/PRODUCTION.md`.
- `dotnet publish --no-build` fails with MSB3030 (empty `Logging` DLL); publish with a build.
  `Properties/PublishProfiles/FolderProfile.pubxml` are stale and unused.

## Implementation handoff (`backup.md`)

- Create `backup.md` before a multi-step task; update it after each meaningful step and at the end.
  It is transient/gitignored, never secrets or tenant PII.
- Record goal, phase, next action, commands/results, files, verbatim errors, verification, blockers
  and "do not do X" warnings.
- On resume: read `backup.md`, then `git status --short`, and re-check the recorded last-good state.
- Delete it only after verification and user confirmation; start a fresh one next time.
