# Operations — agent playbook

Documents, letter/contract templates, mail merge, messages, calendar, maps, admin and login. This is
the cross-cutting area; read [project-map.md](project-map.md) first when the screen is unclear.

## Documents and templates

- Tenant/lease documents: `DocumentsController` CRUD, `InquilinoRepository` stores `DocumentPath`
  per tenant. Uploads go through `FileUploadComponent` → `ImagesController`, which uses `SafePath`.
- Runtime templates live in `PropertyManagerFL.Api/Reports/Docs` and are copied to publish. There are
  20 `.dotx` (5 families × 4 languages) plus a Portuguese `.docx` copy of the contract and a
  Portuguese-only denúncia document. Never fix a missing folder by hand on IIS; fix the publish rule.
- `TemplatesController.GetTemplatesFilenamesFromServer/{culture}` and `LetterTemplates.razor` list the
  files for the selected **document** culture (page-level selector, default PT), not the UI culture.
  `DocumentCulture.ResolveTemplateName` picks the language suffix; keep the fallback for installations
  that only have the base template.
- Issuance is always Portuguese. `MailMergeController` calls `CourtesyTranslation.Apply` when the
  requested culture is not PT, adding a watermark and footer; the PT document has neither.
- Active mail merge is `Api/Controllers/MailMergeController.cs` + `Api/Helpers/ContractDocumentProcessor.cs`.
  It resolves the template with `SafePath`, saves under `Reports/Docs/<Contratos|AtualizacaoRendas|
  OposicaoRenovacaoContrato|RendasAtraso>` with the `Ctr_`/`ActR_`/`OpoRC_`/`RenA_` prefix, and
  converts DOCX → PDF. Contract/guarantor rules are in [contracts.md](contracts.md).
- `Infrastructure/Services/CommonServices/MailMergeService.cs` was removed: it was unused and had a
  hardcoded old path. Do not reintroduce it; the active flow is
  `Api/Controllers/MailMergeController.cs` + `Api/Helpers/ContractDocumentProcessor.cs`.
- Letter state is tracked on the lease (`EnvioCarta*`, `DataEnvio*`, `Documento*Gerado`,
  `RespostaCarta*`); see [leases.md](leases.md). The annual update letter is registered so it is not
  reissued.
- **Remetente (dados do Proprietário nas cartas):** every letter starts with the sender block
  `NomeSenhorio`, `MoradaSenhorio` and `CodigoPostalSenhorio` (from the single `Proprietarios` row,
  see [core-data.md](core-data.md)). `WrapperArrendamentos` fills `CodigoPostal = DadosProprietario.CodPostal`
  in `GetDadosCartaAtualizacao`, `GetDadosCartaOposicaoRenovacaoContrato` and
  `GetDadosCartaRendasAtraso`, and passes `"CodigoPostalSenhorio"` to `MailMergeLetter`; the manual
  update letter (`WrapperInquilinos.EmiteCartaAtualizacaoInquilino`) already did. All four letter
  families keep the three sender fields in `MergeFieldCatalog` (`RentUpdateFields`,
  `ManualRentUpdateFields`, `TerminationFields`, `LateRentFields`); keep the field lists aligned
  with the `.dotx` templates (3 families × 4 languages + manual). The automatic update letter also
  sends `AnoPublicacao` (`DateTime.Now.Year`). The contract uses the owner as first outorgante
  (`NomeOutorgante_1`, `MoradaOutorgante_1`, `NIF_Outorgante_1`, etc.); see
  [contracts.md](contracts.md). Do not issue letters/contracts without a complete sender: creating a
  lease is blocked while the owner lacks Nome/Morada/CodPostal (`RequirementsMet`).

## Messages, calendar and maps

- Messages: `MessagesController` CRUD for the inbox; `EmailMessagesController` sends through
  `EmailService.IEmailSender`. The SMTP values actually used by `EmailSender` come from the API
  `appsettings` section `EmailConfiguration`; `ApplicationSettings` also stores SMTP fields, so check
  both before changing mail. Never log or commit those credentials.
- Calendar: `AppointmentsController` CRUD; `Appointment` supports all-day, recurrence and time zones.
  Keep the Syncfusion scheduler data shape (`UI/Data/Scheduler/ScheduleData.cs` is generated).
- Maps: `Pages/GoogleMaps/Maps.razor`/`GMap.razor` use GoogleMapsComponents. The key comes from
  `GoogleMaps:ApiKey` (user-secrets in Development, environment variable in Production);
  `_Layout.cshtml` only loads the script when it is set. Never commit a key.

## Admin and authentication

- Admin screens: `/admin/appsettings`, `/admin/adminpanel`, `/admin/configapptables`,
  `/admin/viewapplogs`, `/admin/logininfo`, `/BackupDatabase`, `/backupuploads/{option}`.
- `AppSettingsController` exposes `emailsettings`, `othersettings`, `updatelanguage`, `initialize`.
  `ApplicationSettings` is the single row with language, API key, deadlines, backup paths,
  `TaxaIRS`, `MesesCaucao`, certificate/gas validity, etc.
- Lookup tables: `LookupTablesController` passes raw table/column names to
  `LookupTableRepository`. Changing that shape affects every lookup screen and the UI wrappers.
- Backups: `BackupController` calls `IBackupDBRepository`; `BackupUploads` zips the upload folders
  (properties/tenants/units). Use the configured paths; do not back up into the repo.
- Login: UI uses ASP.NET Identity (`AddDefaultIdentity`, `RequireConfirmedAccount = true`,
  `RevalidatingIdentityAuthenticationStateProvider`). The API gate is `ApiKeyMiddleware`; JWT is
  mostly unused. Do not assume `[Authorize]` protects an API endpoint.
  `Api/Controllers/LoginAccessController.cs` and `Api/Filter/AuthorizationFilterAttribute.cs` are
  compile-excluded — edits have no effect.

## Key files

- `PropertyManagerFL.Api/Controllers/{Documents,Templates,MailMerge,Messages,MessagesEmail,Appointments,Backup,AppSettings,LookupTables,Users}Controller.cs`
- `PropertyManagerFL.Api/Helpers/{ContractDocumentProcessor,DocumentCulture}.cs`
- `PropertyManagerFL.UI/Pages/{Documentos,LetterTemplates,Mensagens,Scheduler,Admin,GoogleMaps}/*`
- `PropertyManagerFL.UI/Pages/_Layout.cshtml` (loads Google Maps from `GoogleMaps:ApiKey`),
  `wwwroot/uploads`
- `PropertyManagerFL.Infrastructure/Repositories/{Documents,LetterTemplates,Message,Appointment,AppSettings,LookupTable}Repository.cs`

## Verify

Build + tests, then generate one letter in two cultures, send one test email, create one calendar
appointment, and open the maps page. Check the published `Reports/Docs` folder contains the
templates and that no secret or tenant document was added to git.
