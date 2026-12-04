---
name: Release check
description: Prepare a safe release: review the diff, build, run tests, smoke the touched flow and one untouched flow, check docs/secrets, then stop for explicit approval before commit, push or CD.
---

# Release check

Use this before committing, pushing, opening a PR or dispatching CD.

1. From the repository root, read `docs/agents/release.md`.
2. Run and review:
   - `git status --short`
   - `git diff --stat`
   - `git diff --check`
3. Confirm only intended files changed. Flag generated files, tenant data, secrets or unrelated
   edits; do not clean user data to make the check pass.
4. Run:
   - `dotnet build PropertyManagerFL.sln`
   - `dotnet test PropertyManagerFL.Tests/PropertyManagerFL.Tests.csproj`
5. Smoke the touched flow and one untouched related flow (login, contract/PDF, payment, upload).
6. Confirm docs are updated: four `Help*.md`, `GuiaOperacoes.md`, `README*`, `AGENTS.md`/playbooks.
7. Confirm the app is stopped and ports 5000/5001/5152/7181 are free.
8. Show a concise summary and the proposed commit message. **Stop.** Do not commit, push,
   force-push, open a PR or dispatch CD without explicit user authorization.

