# PropertyManagerFL

<img width="800" alt="Application module map — PropertyManagerFL" src="PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_1.png" />

---

[Português](https://github.com/fauxtix/PropertyManagerFL/blob/master/README.md)

Application designed to assist landlords in managing their properties and rentals. With a user-friendly interface and a range of helpful features, PropertyManagerFL (PMFL) serves as a centralized platform for landlords, to streamline their property management tasks.

## Summary (start here)

- **What it is:** a localhost, single-user application with an **ASP.NET Core API** and a **Blazor Server UI** that must run **at the same time**. It manages properties, tenants, leases, rents, expenses, letters, messages, a **notification centre** (bell + inbox, SignalR with a 60-second polling fallback), a **documentation library** (PDFs and reference links) and **reports/accounting export** (rent roll, annual map, valuations and portfolio overview). Each alert can include a **suggested action** (open the tenant record, record a payment, generate a letter, etc.).
- **Stack:** C#, .NET 10 LTS, Blazor, **Syncfusion 35.2.12**, Dapper, AutoMapper, FluentValidation, Serilog, SQL Server.
- **Prerequisites:** .NET 10 SDK (`global.json`), **SQL Server Express or Developer** (both free) with the database created, SSMS/`sqlcmd`, a development HTTPS certificate and **your own Syncfusion licences**. Express is allowed in production (10 GB per database, 1 GB RAM, 4 cores); Developer is development/test only. Development does not need SMTP; Production needs real SMTP credentials.
- **Database:** manual setup - EF migrations are disabled. Fresh install uses the snapshot `SqlData_Script/PropertyManagerDB.sql` (creates `PropertyManagerDB` if missing and fails fast if the DB is not empty). Existing Dev/test databases: apply only the idempotent migrations in `PropertyManagerFL.Infrastructure/Database/` (see [DATABASE.md](docs/DATABASE.md)). It contains only reference/configuration data; **test data is the responsibility of each user**.
- **Keys:** the UI and the API each register their own Syncfusion licence. In Development use `dotnet user-secrets set --project ...`; in Production use GitHub Secrets. **Choose a key for version 35.2.x with all editions** — see [SYNCFUSION-LICENSES.md](docs/SYNCFUSION-LICENSES.md).
- **Run locally (Development, Kestrel):** API at `https://localhost:5001`, UI at `https://localhost:7181` — the original project ports, different from IIS (Production: 4300/4310), so both can run at the same time. Full commands in [LOCAL-SETUP.md](docs/LOCAL-SETUP.md).
- **If you cloned this repo:** GitHub Secrets are **not copied by a clone**. Everyone creates their own database manually and needs their own credentials and licences. CD publishes the apps but **does not create or update databases**. Never reuse the maintainer's keys or commit any key.
- **Production:** manual GitHub Actions deploy to IIS with secrets injected into `web.config` — **except the connection string**, which comes from `appsettings.Production.json` and points to `PropertyManagerDB_Production` — see [PRODUCTION.md](docs/PRODUCTION.md).
- **Tests:** `dotnet test PropertyManagerFL.Tests/PropertyManagerFL.Tests.csproj`.
- **Installing on another PC to test:** follow the single checklist in [INSTALL-NEW-PC.en.md](docs/INSTALL-NEW-PC.en.md) (or [the Portuguese original](docs/INSTALL-NEW-PC.md)) — prerequisites, database, secrets, first user (registration and confirmation; no SMTP needed in Development), startup, smoke test and optional IIS/CD.
- **Latest version:** the remote repository [github.com/fauxtix/PropertyManagerFL](https://github.com/fauxtix/PropertyManagerFL) is the source of truth. Check its README and commit history before reporting a problem — the remote may already contain the fix that is missing from your local copy.

### Guides

> **Language:** the detailed guides below are written in **Portuguese**; each one starts with a short English `TL;DR (EN)`. The only fully English guide is [INSTALL-NEW-PC.en.md](docs/INSTALL-NEW-PC.en.md).

| Guide | What it covers |
|---|---|
| [INSTALL-NEW-PC.en.md](docs/INSTALL-NEW-PC.en.md) · [PT](docs/INSTALL-NEW-PC.md) | **Start here on a clean PC**: linear checklist for Development and, optionally, IIS/CD — **full English version** |
| [DATABASE.md](docs/DATABASE.md) | *PT · EN TL;DR* — Install SQL Server, create `PropertyManagerDB`, script order, verification |
| [LOCAL-SETUP.md](docs/LOCAL-SETUP.md) | *PT · EN TL;DR* — Ports, per-project user-secrets, running the apps, themes/languages, troubleshooting |
| [SYNCFUSION-LICENSES.md](docs/SYNCFUSION-LICENSES.md) | *PT · EN TL;DR* — **Which key to choose (version/edition)**, where to set it, how to fix licence warnings |
| [PRODUCTION.md](docs/PRODUCTION.md) | *PT · EN TL;DR* — GitHub Secrets, IIS runner, app pools, deploy, key rotation |
| [screenshots.en.md](docs/screenshots.en.md) · [PT](docs/screenshots.md) | Commented screenshot gallery of the application, grouped by functional area |
| [PropertyManagerFL.UI/docs/Help.en.md](PropertyManagerFL.UI/docs/Help.en.md) · [PT](PropertyManagerFL.UI/docs/Help.md) · [ES](PropertyManagerFL.UI/docs/Help.es.md) · [FR](PropertyManagerFL.UI/docs/Help.fr.md) | **Full manual**|
| [PropertyManagerFL.UI/docs/GuiaOperacoes.md](PropertyManagerFL.UI/docs/GuiaOperacoes.md) | **Operations guide (PT only)**: unpaid/partial rents, alerts and decision tables; also readable on GitHub |
| [RELATORIOS.md](docs/RELATORIOS.md) | *PT · EN TL;DR* — **Reports and accounting export**: purpose, how to use, validations, generated files and limits (rent roll, annual map, valuations, portfolio overview) |

## Screenshots

A commented tour of the interface, grouped by area: daily operation, rents and IRS, documents, settings, administration and the architecture diagrams.
The UI screens (3–29) are illustrative mockups (AI-generated base) with the updated menu and do not match the actual app screens; the new screens 36–41 and the module and architecture diagrams (1–2 and 30–35) are generated from HTML/SVG.

[**See all screenshots (EN)**](docs/screenshots.en.md) · [Português](docs/screenshots.md)

<a href="docs/screenshots.en.md"><img src="PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_3.png" width="260" alt="Home"></a>
<a href="docs/screenshots.en.md"><img src="PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_13.png" width="260" alt="Notifications"></a>
<a href="docs/screenshots.en.md"><img src="PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_35.png" width="260" alt="Executive dashboard"></a>

## Scope, official sources and limitations (Portugal)

- **Target market:** the application is designed for residential letting in Portugal. The UI and templates exist in four languages, but the tax, registry and coefficient rules are Portuguese; translating the UI or a template does not change the jurisdiction.
- **Not professional advice:** it is a management tool. Always confirm values, deadlines and obligations with an accountant, lawyer, the Portuguese Tax Authority, the municipality or the land registry.
- **Currency:** amounts are always in euros (`€`), regardless of the language; separators/order follow the active culture.
- **Document language:** issued contracts and letters are always in **Portuguese** — that is the version that prevails. The UI language only changes menus. In **Letter Templates** you can view the EN/ES/FR versions as **courtesy translations**, marked with a watermark and footer; they do not replace the Portuguese version.
- **IMI and VPT are estimates.** The official VPT is on the Caderneta Predial; IMI depends on the municipal coefficient and on rules the application does not apply automatically (exemptions, reductions or special regimes). The coefficient is maintained in **Admin → Settings → IMI coefficients** and must be reviewed when it changes.
- **IRS and income:** the application calculates withholding and net amount using the configured rate; it does not distinguish residents from non-residents and does not replace tax returns. The minimum annual and monthly income thresholds for IRS (Portuguese personal income tax) used in validation are configurable in `AppSettings:TenantValidation` (`MinAnnualIRS`/`MinMonthlyIncome`); they are internal rules subject to annual review, not permanent legal values.
- **Rents and coefficients:** the annual rent-update coefficient is entered manually; the application does not fetch it from the Diário da República. Letter deadlines and renewal/revocation rules are configurable and do not constitute legal validation.
- **Portuguese data:** Portuguese NIFs (9 digits) are validated; a foreign tax ID may be rejected. Caderneta Predial/Matriz, district/municipality/parish, energy certificate, gas inspection, licence and insurance are informational records: confirm the legal validity of the documents.
- **What the application does not do:** it does not issue certified invoices, electronic receipts, e-fatura or SAF-T; it does not report leases to the Tax Authority; it does not file IMI/IRS; it does not pursue debts or handle eviction proceedings; the **Disputes** module is only a management/record dossier for litigation (documents, events and actions) and does not perform judicial acts or replace legal advice. Receipts are internal records.
- **Deposit and insurance:** the deposit is mainly a requirement/checkbox, not a deposit ledger with refunds or deductions; insurance is an informational record.
- **Personal data:** the application stores NIFs, identification, income, annual IRS and documents. Backups contain personal data: restrict access and define a retention policy. Archiving does not delete records.

## Key Features

- **Centralized Property and Tenant Information**: PMFL allows landlords to store all property and tenant details in one convenient location. From property specifications to tenant records and contact information, everything is easily accessible whenever you need it.

- **Documentation library** (`/documentos`): the **Documentation** page registers general documents — upload a PDF or paste a URL — classified by category and type (Properties, Units, Tenants, Leases, Payments, Other; Rules and regulations, Property registers, templates, letters, etc.). The PDF icon opens external links in a new tab or shows local files in the PDF viewer; the grid supports filtering, grouping, sorting and PDF export of the list. It is the place to keep portarias, IRS/IMI changes, model letters and property registers at hand instead of hunting through each record. See [section 10.3 of the manual](PropertyManagerFL.UI/docs/Help.en.md).

- **Rent Lease Creation**: PMFL simplifies the process of creating rent leases; new and existing ones. The generated lease uses the landlord's **IBAN**, the **deposit** (rent × configured months) and the **energy certificate validity** (issue date + configured years). The guarantor is optional: without a guarantor, the generated document omits the third-party block; with a guarantor, the tax number is filled in.

- **Rent Payment Tracking**: PMFL provides a comprehensive system for tracking rent payments, helping landlords stay updated on transactions and promptly address any overdue payments.

- **Net amount and withheld IRS**: the IRS (Portuguese personal income tax) rate is configurable in **Settings** (percentage; 25% by default). Each monthly processing run records the rate in force and the net amount; the payment and expense dashboards show **Net amount** and **IRS withheld** per period.

- **Market profile** (PT/ES/FR/EN): outside Portugal, the **IMI/VPT** calculators — Portugal-specific — are hidden from the menu; configurable in **Settings**.

- **Notification centre**: a bell and an inbox with operational alerts and a **suggested action** on each alert. Each alert is a task that can be **marked done** or **reopened**; opening it only follows the suggested link. Alerts include overdue rent, a missing overdue-rent letter, rent due soon, a revocation letter with no reply, a lease marked as issued without a generated document, and a lease terminated with outstanding rent; alert messages are shown in the UI language. Updates arrive via SignalR, with a 60-second polling fallback. On startup the API seeds the pending alerts for every user, even on a brand-new database. The tenant's reply to the revocation letter can be registered from the lease edit form (button **Register tenant's reply**), which closes the matching alert.

- **Disputes (litigation dossier)**: **Disputes** page (`/litigios`) to manage a **dossier per unit + tenant** (not per lease), with an automatic `LIT-YYYY-NNN` reference, category, motive, notes and states (**Open**, **In negotiation**, **In progress**, **In court**, **Resolved** / **Unresolved**). It includes typed **events** (Note, Communication, Court, Payment, Other; never deleted — annulled with a reason), **actions** with an optional due date and an optional link to an event in the dossier, **attached documents** (up to 20 MB) and **export of the complete dossier to PDF** in the UI language. While the current tenant/lease has an open dossier the unit is **In dispute** (blocked for editing/deletion; rents, payments and receipts keep working). Closing is irreversible and, with the **Unit became available** outcome, ends the lease through the normal lease-termination flow. Details in the in-app manual (section **7.6 Litigation**) and the **Operations guide** (section 9).

- **Reports and accounting export** (**Reports** menu): **Accounting export** (`/relatorios/exportacao-contabilidade`) with CSV/XLSX profiles, mapping of rents/receipts/expenses to destination accounts, a preview that validates unmapped origins and reconciles file vs application totals, export and batch history; **Rent roll** (`/relatorios/rent-roll`), **Annual map** (`/relatorios/mapa-anual`) and **Valuations** (`/relatorios/avaliacoes`, per-unit history that updates the current value). On the **Home** page, the **Portfolio overview** block shows occupancy, debt aging, top debtors, upcoming due dates, leases ending in 90 days and monthly received-vs-expenses flow. See [RELATORIOS.md](docs/RELATORIOS.md) and section **10.4** of the manual.

- **Keeping track of rental property expenses**: as a landlord, you’ll be lost (even with an accountant) if you aren’t tracking your rental property expenses correctly.
  Keeping detailed expense records will not only help you feel more organized but it will also make filing your taxes easier, allow you to see more opportunities for deductions, and understand the return on each of your rental investments.

- **Tenant letters management**:

  >Invitation to Renew - This gives the tenant some time to decide whether to renew their lease or move out.

  >Termination Letter - This signals the end of the rental agreement. It might be due to the tenant’s plan to move out or the landlord's refusal to renew the lease

  >Increase in Rent - an invitation to renew so the tenant can decide whether to stay

  >Change in Payment Information - To avoid confusion and continue to receive rent payments on time, landlords should let tenants know of payment changes

  >Overdue Rent Notice - to put rent reminders in writing. A landlord might need proof that a tenant was chronically late in paying as a basis for terminating their lease

  >Pay or Quit Letter - warning about unpaid rent. It demands payment of current and back rent by a certain date or eviction proceedings will begin

  >Rent increases - the application prepares the update (annual coefficient and letter), but the increase is confirmed by the user; rents are not changed automatically.
    Each of these situations presupposes a letter alerting them to the change

- The rent increase letter uses the manual rent increase recorded for the tenant in the current year and the coefficient for that year. It should only be sent between `Data_Fim - PrazoEnvioCartaAumento` and `Data_Fim` itself (inclusive); outside that window the application shows a **non-blocking** warning. A deadline of `0` disables the check.

  >Communicating with tenants - messages sent or received to/from tenants, through the use of e-mail

### Ending a lease, history and archiving

- The **Leases** grid opens on **Active**; **History** and **All** are also available (in **All**, the *State* column identifies each contract). **End lease** is enabled only while an active lease is selected. In **History**, only **View contract** appears when the lease was issued; the other actions require an active lease.
- Ending a lease is **transactional**: it sets `Ativo=0` and `Data_Saida`, frees the unit, writes `HistoricoArrendamentos`, keeps every record queryable and appends `Contrato já não está ativo; decisão tomada em <date>` to the lease, tenant and eligible guarantor notes. Tenants, guarantors and leases are never hard-deleted in the normal flow.
- The tenant is archived (`Ativo=0`); the guarantor is archived only when it has no other active lease. Outstanding debt does not block termination: it raises a `LeaseEndedWithDebt` warning alert, with a suggested action to settle it.
- The end-lease dialog shows an informational warning about the revocation letter and the configured deadlines (`PrazoEnvioCartaRevogacao` / `PrazoRespostaCartaRevogacao`). It never blocks the operation or changes the lease date.
- The tenant/guarantor delete button is now **Archive**: it sets `Ativo=0`, appends a note and preserves leases, receipts, documents, history and notifications. Records with an active lease cannot be archived.
- Monthly rent processing creates records only for active leases within their term; ended leases stay in history and generate no new rents.
- `Data_Fim` is read-only in the lease form. Automatic renewal only raises a confirmation alert; it never changes the date silently. Use **Extend the contract term** to update it.
- On existing Dev/test databases, run the idempotent migration `PropertyManagerFL.Infrastructure/Database/EndLeaseAndArchiving.sql` before using this feature; fresh installs already include it in the snapshot (see [DATABASE.md](docs/DATABASE.md)). Never run it on Production without authorisation and a backup.

## Localization, themes and documents

The application supports Portuguese, English, French and Spanish (`en-US` is the UI's default culture; the effective language comes from `ApplicationSettings.DefaultLanguage`, saved under **Admin → Settings**). There is a light/dark theme toggle: **dark** is the default and the choice is persisted in the browser.

Letter/contract templates exist in all four languages, with the suffixes `_Portugues`, `_Ingles`, `_Frances` and `_Espanhol` (5 families × 4 languages = 20 `.dotx` files). Generation selects the template and formats the values (currency, decimal separator, month and date) using the **same** language from `DefaultLanguage`. To change the wording, edit the suffixed file for that language and preserve the variable-field placeholders.

Some of the tables used in the application (mainly **lookup** ones) will require user intervention, since Portuguese has been used as the native language for filling in/configuring them.

The same goes for the wording of the various letters sent to tenants, as each country may have different templates/rules to apply, which will have to be adapted accordingly.
It's a simple process to carry out:
1. Use Winword to open each template document used in the application (templates / dotx), stored in the [documents folder](https://github.com/fauxtix/PropertyManagerFL/tree/master/PropertyManagerFL.Api/Reports/Docs);
2. Copy its text, and use a translator (Google, DeepL, ...) to adapt it to your needs;
3. Copy the translated text and replace the text in the letter (safeguarding the placeholders of variable fields);
4. Finish the process by saving the updated documents (overwriting the existing ones).

More details in [LOCAL-SETUP.md](docs/LOCAL-SETUP.md).

## Database

Fresh install uses the single script `SqlData_Script/PropertyManagerDB.sql` (creates the DB if missing, installs the full schema + reference data; no properties/tenants/sample data). EF migrations are disabled. `PropertyManagerFL.Infrastructure/Database/` now contains only idempotent migrations for existing Dev/test databases (`EndLeaseAndArchiving.sql`, `TaxaIRSAndNetValues.sql`, `MarketFields.sql`, `RentUpdateReferenceYear.sql`, `FractionAlienation.sql`, `LitigationModule.sql`, `LitigationDossierFixes.sql`, `AccountingExportAndReports.sql`, `FixOwnerUpdateProcedure.sql`, `DevelopmentInitializeLoggingFix.sql`) plus optional IIS/login scripts. **Never use these scripts to create or update the Production database** - CD only publishes the application; the database is managed by whoever administers SQL Server. See [DATABASE.md](docs/DATABASE.md).

## Tests and deployment

- Tests: `dotnet test PropertyManagerFL.Tests/PropertyManagerFL.Tests.csproj`.
- CI: `.github/workflows/ci.yml` (restore/build/test on .NET 10, no database).
- CD: `.github/workflows/cd.yml`, manual (`workflow_dispatch`) from `master`, on a self-hosted runner with the `iis-propertymanager` label. See [PRODUCTION.md](docs/PRODUCTION.md).

## 🌟 Contributing

Contributions to this project are welcome! If you encounter any issues or have suggestions for improvement, please open an issue on the GitHub repository: https://github.com/fauxtix/PropertyManagerFL/Issues

Fork the project (https://github.com/fauxtix/PropertyManagerFL/fork)

Create a branch for your modification (git checkout -b fauxtix/PropertyManagerFL)

Commit (git commit -am 'added a new feature - some files changed')

Push_ (git push origin fauxtix/PropertyManagerFL)

Create a new Pull Request

More info: https://www.digitalocean.com/community/tutorials/how-to-create-a-pull-request-on-github

When contributing code, please follow the existing code style and submit a pull request with your changes. Before running the app, follow the [setup guides](#guides) and never commit keys, connection strings or tenant data.

### For developers (bonus)

Besides the user manual, the repository has technical documentation for anyone reading or changing the code:

- [CONTRIBUTING.md](CONTRIBUTING.md) — fork, branch, PR and local setup.
- [AGENTS.md](AGENTS.md) — global contract: build, ports, safety and critical config.
- [docs/agents/README.md](docs/agents/README.md) — index of playbooks by area; start with [project-map.md](docs/agents/project-map.md) for architecture, routes and the data model.

These playbooks and the checklists in `.opencode/skills/` support **AI-assisted development**. They do not describe app features: the application does not integrate an AI service at runtime.

## ⚖ License

The source code for the site is licensed under the MIT license, which you can find in the [[MIT-LICENSE.txt](https://github.com/fauxtix/PropertyManagerFL/blob/master/MIT-LICENSE.txt)] file.

## 📞 Contact

If you have any questions or need further assistance, you can reach out to the project maintainer:

- 👨‍💻 Maintainer: Fausto Luís
- ✉ Email: fauxtix.luix@hotmail.com

Feel free to contact me with any feedback or inquiries.

Thank you for using PropertyManagerFL!
