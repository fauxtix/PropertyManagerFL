# Release, commit, push and CD — agent playbook

Read this before preparing a commit, pushing, or triggering the IIS deployment. These steps require
**explicit user authorization**.

## Definition of done

- `git status --short` reviewed and only intended files changed. Flag generated files (`*.Designer.cs`, `UI/Data/Scheduler/ScheduleData.cs`), compile-excluded files (see `AGENTS.md` Code traps), tenant data, secrets or unrelated edits.
- If `Api/Configuration/*` changed (AutoMapper/DI/FluentValidation), confirm the matching `UI/Configuration/*` is in sync (UI registers only a subset).
- New/changed API endpoints do not rely on `[Authorize]` alone; `ApiKeyMiddleware` is the real gate (JWT is mostly unused/misconfigured).
- `dotnet build PropertyManagerFL.sln` — 0 errors / 0 warnings.
- `dotnet test PropertyManagerFL.Tests/PropertyManagerFL.Tests.csproj` — all passing.
- Manual smoke of the touched flow **and one untouched related flow** (login, contract/PDF,
  payment, upload, etc.).
- Docs updated where required: four `Help*.md`, `GuiaOperacoes.md`, `README*`, `AGENTS.md`/playbooks.
- No secrets, credentials, tenant PII or generated tenant documents added to git.
- App instances stopped; ports 5000/5001/5152/7181 free.
- `backup.md` updated with the final state and remaining uncommitted work.

## Commit / push / deploy gate

- Do **not** commit, push, force-push, open a PR or dispatch CD without explicit authorization.
- Do not delete or clean user data, DB rows, generated documents or notes to make a check pass.
- Prepare the commit message and show the diff summary first; wait for the user's "go".
- Pushing to `master` triggers CI only. CD is manual (`workflow_dispatch`) and needs the
  `iis-propertymanager` self-hosted runner; see `docs/PRODUCTION.md`.
- After a deploy, verify the Production endpoints and the deployed `docs/Help*.md`/templates; never
  copy files into IIS by hand.
- Never run repository SQL scripts against the Production database.

## Useful commands

```powershell
git status --short
git diff --stat
dotnet build PropertyManagerFL.sln
dotnet test PropertyManagerFL.Tests/PropertyManagerFL.Tests.csproj
```

CD is `.github/workflows/cd.yml`; it publishes API to `C:\inetpub\wwwroot\PropertyManagerFL\Api`
(HTTP 4300) and UI to `...\UI` (HTTPS 4310). The runner must be registered in this repository with
the `iis-propertymanager` label.
