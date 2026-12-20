# Project map — agent playbook

Read this first when the area is not obvious. It maps the whole application and points to the
specialized playbooks. User-facing documentation remains `README*` and `PropertyManagerFL.UI/docs`.

## Architecture

- **UI**: Blazor Server (`PropertyManagerFL.UI`), Syncfusion components. It calls the API through
  `ApiWrappers/*` and also uses Infrastructure repositories directly.
- **API**: ASP.NET Core (`PropertyManagerFL.Api`), controllers in `Controllers/`, Dapper repositories
  in `Infrastructure/Repositories/`, services in `Infrastructure/Services/` and
  `Infrastructure/Services/AppManagerServices/`.
- **Domain**: `PropertyManagerFL.Core` entities; `PropertyManagerFL.Application` view models,
  interfaces, validators, AutoMapper profiles.
- **Data**: SQL Server, manual schema/scripts under `Infrastructure/Database/` and the generated
  `SqlData_Script/PropertyManagerDB.sql`. EF migrations are disabled.
- **Cross-cutting**: Serilog to `PMLogs`; API-key middleware; Identity for login; Syncfusion licence;
  localization from `ApplicationSettings.DefaultLanguage`.

## Modules and routes

| Domain | Main routes | Key UI / API |
|---|---|---|
| Home / stats | `/`, `/summarydashboard` | `Pages/Index.razor`, `StatsController` |
| Properties / units | `/imoveis`, `/properties`, `/fracoes/viewunits`, `/fracoes/imagesmanager` | `Imoveis*`, `Fracoes*`, `ImoveisController`, `FracoesController`, `ImagesController` |
| Owner | `/ProprietarioPage` (`/Proprietario` redirects) | `ProprietariosController` |
| Tenants / guarantors | `/inquilinos`, `/Inquilinos/Detalhe` | `Inquilinos*`, `Fiadores*`, corresponding controllers |
| Leases | `/arrendamentos`, `/updatecoefficients`, `/updaterentsletter`, `/updaterentvalue/{id}` | `Arrendamentos*`, `ArrendamentosController` |
| Rents / payments | `/monthlyrentprocessing`, `/recebimentos/manutencao`, `/payments/dashboard` | `Recebimentos*`, `PaymentsDashboardController`, `RecebimentosController` |
| Expenses | `/despesas/manutencao`, `/despesas/tipodespesas`, `/expenses/dashboard` | `Despesas*`, `DespesasController`, `ExpensesDashboardController` |
| Documents / letters | `/documentos`, `/LetterTemplates` | `Documentos*`, `LetterTemplates`, `DocumentsController`, `TemplatesController`, `MailMergeController` |
| Messages / calendar | `/messages-modern`, `/messages`, `/scheduler` | `Mensagens*`, `Scheduler`, `MessagesController`, `AppointmentsController` |
| Notifications | bell, `/notifications` | `Pages/Notifications/*`, `NotificationsController` |
| Reports / accounting export | `/relatorios/exportacao-contabilidade`, `/relatorios/rent-roll`, `/relatorios/mapa-anual`, `/relatorios/avaliacoes` | `Pages/Relatorios/*`, `ContabilidadeExportController`, `RelatoriosController`, `Infrastructure/Services/Reporting/*` |
| Maps / calculators | `/maps`, `/gmap`, `/CalculadoraIMI`, `/CalculadoraVPT`, `/ManutencaoCoeficientesIMI` | `GoogleMaps/*`, `Simuladores/*`, `GeoApiController`, `DistritosConcelhosController` |
| Admin | `/admin/appsettings`, `/admin/adminpanel`, `/admin/configapptables`, `/admin/viewapplogs`, `/admin/logininfo`, `/BackupDatabase`, `/backupuploads/{option}` | `Admin/*`, `AppSettingsController`, `BackupController`, `AppLogController`, `LookupTablesController` |

## Data model (high level)

```
Proprietario (1 row, single landlord / sender of letters, first outorgante of contracts)
Imovel 1─N Fracao 1─N Arrendamento N─1 Inquilino
                         └─N Recebimento
                         └─1 Fiador (optional)
Inquilino 1─N DocumentosInquilino
Despesa N─1 TipoDespesa
ApplicationSettings (1 row) ── language, IRS, deadlines, backup paths
CoeficienteAtualizacaoRendas ── annual rent-update coefficient
Notifications (per user, deduped by kind|resource)
ContabilidadeExportPerfis 1─N ContabilidadeExportMapeamentos + ContabilidadeExportLotes (audit log)
FracoesAvaliacoes N─1 Fracoes (latest valuation also updates Fracoes.ValorUltAvaliacao/AnoUltAvaliacao)
```

Expenses stay global to the portfolio (no per-unit cost centre); a fraction is the asset/lease unit and
the imóvel is only its location reference. The accounting export maps receipt/expense origins to
destination accounts and only exports movements with a non-zero amount.

## Where to start

| Task | Read |
|---|---|
| Properties, units, images, owner, tenants, guarantors, archiving | [core-data.md](core-data.md) |
| Lease lifecycle, rent updates, coefficients, termination | [leases.md](leases.md) |
| Monthly rents, partial/unpaid, settlement, alerts | [rents.md](rents.md) |
| Contract issuing, optional guarantor, NIF, PDF | [contracts.md](contracts.md) |
| Expenses, IRS/net, dashboards, receipts | [finance.md](finance.md) |
| Documents, templates, messages, calendar, maps, admin, auth | [operations.md](operations.md) |
| Alerts and inbox behavior | [notifications.md](notifications.md) |
| Culture, acronyms, resource files, manuals | [localization.md](localization.md) |
| Shared UI / PDF viewer | [ui.md](ui.md) |
| Commit / push / CD | [release.md](release.md) |
