---
name: Localization audit
description: Audit UI culture, resource files and in-app manuals. Use when adding/changing translated strings, acronyms, language startup behavior, Help*.md or GuiaOperacoes.md.
---

# Localization audit

1. From the repository root, read `docs/agents/localization.md`.
2. Check the four `PropertyManagerFL.UI/Resources/App*.resx` files have the same keys and no empty
   values.
3. In EN/ES/FR keep the Portuguese tax acronyms **IRS/IMI/VPT**; reject
   PIT/IRPF/IBI/IR/taxe fonciÃ¨re/valor catastral (except an explicit clarification such as
   "not the Spanish valor catastral").
4. Check the four `Help*.md` mirrors and `GuiaOperacoes.md` for the changed behavior; do not document
   flows the app does not support.
5. Run:
   - `dotnet build PropertyManagerFL.sln`
   - `dotnet test PropertyManagerFL.Tests/PropertyManagerFL.Tests.csproj`
6. If the change affects startup/first render, smoke the login page in at least two cultures and
   confirm `ApplicationSettings.DefaultLanguage` is applied before the Blazor circuit starts.
7. Stop the app and free the ports.

