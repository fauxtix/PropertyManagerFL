# Localization, resources and manuals — agent playbook

Read this before changing UI culture, adding user-facing strings, or editing the in-app manuals.

## Culture

- `ApplicationSettings.DefaultLanguage` is the source of truth. It is persisted in a long-lived
  `.AspNetCore.Culture` cookie.
- `UI/Program.cs` middleware re-applies the DB language on document requests.
  `Pages/_Host.cshtml` must **not** rewrite the cookie from `CurrentCulture`.
  `CultureSwitcher` and Admin → Definições must save the DB value and reload.
- `DefaultLanguage` selects the **UI** language and the contract/letter templates shown in
  **Cartas Modelo**. Issued contracts and letters are always Portuguese (`pt-PT`) and always use the
  `_Portugues` template: the UI language must not change the legal document.
- `LetterTemplates` has its own **Idioma do documento** selector (default PT), independent of the UI
  culture. EN/ES/FR previews are courtesy translations: `CourtesyTranslation` adds a watermark and
  footer in `MailMergeController`, and the PT version is the only one without them.
- Amounts in letters/contracts are always EUR. Use `EuroAmount.Format`, not `ToString("C2")`, which
  renders `$` under `en-US`.

## Acronyms

- The app is Portugal-specific. In EN/ES/FR keep **IRS, IMI, VPT** with a translated description.
  Do not substitute PIT/IRPF/IBI/IR/taxe foncière/valor catastral.
- New user-facing strings/keys must exist in all four `App*.resx`. The tests enforce the acronym
  policy; keep them passing.

## User manuals

- `PropertyManagerFL.UI/docs/Help.md` is PT canonical; `Help.en.md`, `Help.es.md`, `Help.fr.md` are
  mirrors. `GuiaOperacoes.md` (PT) is the operations guide.
- `Components/Help/HelpDialog.razor` loads these at runtime by `FileName`; `MainLayout` opens the
  manual with `?` and the guide with the book icon.
- Update the four Help mirrors and the guide when a user-facing flow changes. Do not document flows
  the app does not support.
- `README.md`/`README-EN.md` and `AGENTS.md` are also part of the documentation contract.

## Key files

- `PropertyManagerFL.UI/Program.cs`
- `PropertyManagerFL.UI/Pages/_Host.cshtml`
- `PropertyManagerFL.UI/Shared/CultureSwitcher.razor`
- `PropertyManagerFL.UI/Pages/Admin/AppSettings.razor.cs`
- `PropertyManagerFL.UI/Resources/App*.resx`
- `PropertyManagerFL.UI/docs/Help*.md`, `GuiaOperacoes.md`
- `PropertyManagerFL.Tests/AcronymLocalizationTests.cs`,
  `PropertyManagerFL.Tests/OperationalGuideDocumentTests.cs`

## Verify

Build + tests; open the app in two cultures and confirm the login page/first render uses the saved
language, then open both help dialogs.
