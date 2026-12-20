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

## Resources and code conventions

- `PropertyManagerFL.UI/Resources/App.resx` (PT) and `App.en/es/fr.resx` are the single store for
  every UI string. Never edit the generated `Resources/*Designer.cs`. Every key must exist in all
  four files, with a non-empty value (only the pre-existing empty `Color1` token is allowed) and the
  same `{0}`/`{1}` format placeholders in each culture.
- Razor/Blazor/C# UI code must not hardcode user-facing text. Inject
  `IStringLocalizer<PropertyManagerFL.UI.App>` (usually named `L`, `Loc` or `localizerApp`) and
  index it with a literal key. The product/brand name **Property Manager FL** is not translated.
  Grid/table headers, empty states, placeholders, dialogs, toasts, PDF titles/footers, generated
  HTML (e.g. `PropertySummaryPdfBuilder`, `TipoDespesasManager`) and upload controller messages all
  follow the same rule.
- FluentValidation validators in `PropertyManagerFL.Application/Validator` do not contain prose: each
  `.WithMessage(...)`/`AddFailure(...)` returns a resource key. The UI translates the key centrally
  through `PropertyManagerFL.UI/Services/MessageLocalizer.Localize(...)` (also used for API errors
  that return keys). Do not add PT/EN fallback messages at call sites.
- API/Infrastructure errors that are shown in the UI (Disputas, Arrendamentos coefficients/end
  lease, Contabilidade export, Relatórios/Avaliações/MapaAnual/RentRoll, archive/upload endpoints,
  MailMerge/AppSettings) return resource keys; the UI side localizes them with `MessageLocalizer`.
  Prefer reusing existing keys when the text is identical.
- Identity account Razor Pages (`Areas/Identity/Pages/Account`, including `Manage/*`) get an injected
  `IStringLocalizer<PropertyManagerFL.UI.App> Loc` from their `_ViewImports.cshtml` (or inline in
  shared partials/pages outside Account such as `Error.cshtml`/`_LoginPartial.cshtml`). DataAnnotations
  cannot use `IStringLocalizer`, so `PropertyManagerFL.UI/Services/IdentityValidationResources.cs`
  reads the same keys (`Identity*`) and is passed via `ErrorMessageResourceType`/`ErrorMessageResourceName`.
- `EmailService/Email_Template.html` uses `###EMAILTITLE###`, `###EMAILRECIPIENTNAME###`,
  `###GREETING###`, `###SUBJECT###`, `###SUBJECTLABEL###`, `###CONTENT###`, `###CONTENTLABEL###` and
  `###CURRENTYEAR###`. The greeting/subject/description labels come from
  `EmailService/EmailTemplateLabels.cs` for PT/EN/ES/FR, chosen from the message/UI culture.
- Intentional canonical PT output (do not localize): issued contracts and letters (always
  `pt-PT`), accounting export XLSX/CSV business headers/sheet names, and the canonical PT matcher
  strings used by notifications.
- Demo/legacy pages that were only sample code were removed rather than translated; keep the
  active routes and `Maps.razor`/`ViewAppLog.razor` localized.

## Acronyms

- The app is Portugal-specific. In EN/ES/FR keep **IRS, IMI, VPT** with a translated description.
  Do not substitute PIT/IRPF/IBI/IR/taxe foncière/valor catastral.
- New user-facing strings/keys must exist in all four `App*.resx`. The tests enforce the acronym
  policy; keep them passing.

## Guard tests

- `PropertyManagerFL.Tests/LocalizationConventionTests.cs` enforces: all four resource files have the
  same keys/values rules (no duplicates/empty), identical format placeholders per key, validator
  `.WithMessage`/`AddFailure` literals are existing keys, UI literal `L["..."]`/`Loc["..."]`/
  `localizer["..."]` keys exist, and `IdentityValidationResources` keys exist.
- `PropertyManagerFL.Tests/AcronymLocalizationTests.cs` enforces the acronym policy and key presence
  for the Owner/letters flow.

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
- `PropertyManagerFL.UI/Services/MessageLocalizer.cs`
- `PropertyManagerFL.UI/Services/IdentityValidationResources.cs`
- `PropertyManagerFL.UI/Areas/Identity/Pages/Account/**/*.cshtml` (and `Manage/*`)
- `PropertyManagerFL.Application/Validator/*.cs`
- `PropertyManagerFL.UI/Pages/ComponentsBase/*.razor.cs`
- `EmailService/Email_Template.html`, `EmailService/EmailTemplateLabels.cs`,
  `EmailService/EmailSender.cs`
- `PropertyManagerFL.UI/docs/Help*.md`, `GuiaOperacoes.md`
- `PropertyManagerFL.Tests/LocalizationConventionTests.cs`,
  `PropertyManagerFL.Tests/AcronymLocalizationTests.cs`,
  `PropertyManagerFL.Tests/OperationalGuideDocumentTests.cs`

## Verify

Build + tests (`dotnet build PropertyManagerFL.sln`, `dotnet test
PropertyManagerFL.Tests/PropertyManagerFL.Tests.csproj`); open the app in two cultures (e.g. PT and
EN by saving `ApplicationSettings.DefaultLanguage` in Admin → Definições) and confirm the login
page/first render, a main screen, a validation message and a PDF/export label use the saved
language, then open both help dialogs. Restore `DefaultLanguage` afterwards and free dev ports
5000/5001/5152/7181.
