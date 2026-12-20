# Installing on another PC to test (single guide)

> **Language:** this guide is in English. Portuguese original: [INSTALL-NEW-PC.md](INSTALL-NEW-PC.md). The remaining detailed guides ([DATABASE.md](DATABASE.md), [LOCAL-SETUP.md](LOCAL-SETUP.md), [SYNCFUSION-LICENSES.md](SYNCFUSION-LICENSES.md), [PRODUCTION.md](PRODUCTION.md)) are written in Portuguese and start with a short English `TL;DR`.

This is the entry guide to **install the application on a clean PC (Windows 10 or 11) and test it**, step by step.

> **Before you start (important):** there is **no one-click installer** (no MSI/EXE) and no ready-to-download release package. The app **can be published/installed**, but it requires some technical setup: installing IIS/SQL Server/.NET 10, creating the database, and providing your own keys/licences. You do not need Visual Studio or programming knowledge, but you do need to follow the steps carefully. If you are looking for "download and click to install", this project does not offer that yet.

The recommended way to test is **Development/Kestrel** (§1-§6). To host it on IIS on your own PC (no GitHub Actions) follow §7.

## 0. What `git clone` does not bring

| Item | Who creates it |
|---|---|
| GitHub Secrets (`PM_API_KEY`, Syncfusion, JWT, e-mail, …) | Each person, in the *Settings* of their own repo/fork |
| API and UI user-secrets | Each person, with `dotnet user-secrets set --project ...` |
| Database and its data | Each person, manually (there are no active EF migrations) |
| Development HTTPS certificate | Each PC, with `dotnet dev-certs https --trust` |
| Syncfusion licences | Each person, with their own Syncfusion account (Community or commercial licence) |
| IIS, app pools, SQL logins and deploy secrets | Each server; CD publishes files, it does not install or configure IIS |

> The `ApiKey` in the `ApplicationSettings` row of the database is a **generic** sanitised value. The `ApiKey` header required by `ApiKeyMiddleware` comes from **user-secrets/Secrets** and must be the same in the API and the UI — see §4 and §3.

## 1. Prerequisites

| Software | Development (recommended) | IIS/CD (optional) |
|---|---|---|
| **.NET 10 SDK** | Required — `global.json` pins `10.0.404` (`rollForward: latestPatch`). `dotnet --version` | The runner installs the SDK from `global.json` |
| **SQL Server Express or Developer** | Required; local instance, any name. The project was developed with `SQLEXPRESS` | Optional; the Production database may be on another machine |
| **SSMS** or `sqlcmd` | Required to create the database and run the scripts | `sqlcmd` on the server, if the migration is manual |
| **Dev HTTPS certificate** | `dotnet dev-certs https --trust` | Not applicable (CD uses a certificate in `LocalMachine\My`) |
| **Your own Syncfusion account** | **35.2.x key with all editions**, for the UI **and** the API — [SYNCFUSION-LICENSES.md](SYNCFUSION-LICENSES.md) (PT) | Two GitHub Secrets, ideally with the same value |
| **SMTP** | Not needed in Development — the e-mail is written to the log and confirmation uses the page link | `PM_EMAIL_*` in the Secrets (required for IIS/CD) |
| **Git** / **GitHub CLI (`gh`)** | Required / recommended | `gh` to trigger the CD |
| **IIS + .NET 10 Hosting Bundle (ANCM)** | Not needed | Only for IIS hosting (Production/local). Install the **.NET 10** Hosting Bundle (the app targets `net10.0`; the .NET 11 bundle does **not** replace 10, but they can coexist). [.NET 10.0 page](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) → Windows → **Hosting Bundle** ([direct download 10.0.16](https://dotnet.microsoft.com/en-us/download/dotnet/thank-you/runtime-aspnetcore-10.0.16-windows-hosting-bundle-installer)). Windows 10/11: run the `.exe` as admin, then `iisreset`. Enable IIS first via `optionalfeatures` (Internet Information Services). The script does not install IIS/Bundle. |
| **Self-hosted Windows runner** | Not needed | Registered **in this repo/fork** with the label `iis-propertymanager`; `shell: powershell` (not `pwsh`) |

Notes:

- In Development the UI does not contact any SMTP server: the Development `IEmailSender` writes the message to the log and the confirmation page shows the link. In Production the e-mail is actually sent.
- On SQL Server **Express**, `BACKUP DATABASE ... WITH COMPRESSION` fails with `Msg 1844` — use a backup without compression.
- The Development ports are `5001/5000` (API) and `7181/5152` (UI). Ports `4300` (API) and `4310` (UI) belong to IIS; do not use them in Development. This way both environments can coexist on the same PC.
- If the PC has Visual Studio holding the DLLs, `dotnet build` may fail with MSB3027; it is not a code problem — close VS or use another `OutputPath`.

## 2. Clone the repository

```powershell
git clone https://github.com/fauxtix/PropertyManagerFL.git
cd PropertyManagerFL
dotnet --version          # must be 10.0.x
dotnet restore PropertyManagerFL.sln
```

If you are working on a **fork**, adjust every `gh --repo fauxtix/PropertyManagerFL` command to `--repo <your-user>/PropertyManagerFL` and register the runner and the Secrets **in the fork**. The Development `BaseUrl` already points to `https://localhost:5001/api`; change it only if you change the ports.

## 3. Database

**Quick rule:** you just ran `git clone` (the `PropertyManagerDB` database does not exist yet)? → do **3.1 only**. You already had a `PropertyManagerDB` from an older app version? → do **3.2 only**. Never both.

When in doubt, run this diagnostic first:

```sql
-- 1) Does the database exist on this SQL Server?
SELECT name FROM sys.databases WHERE name = 'PropertyManagerDB';

-- 2) If it exists, does it already have the application tables/columns?
USE [PropertyManagerDB];
SELECT OBJECT_ID(N'dbo.Arrendamentos', N'U')                 AS HasApp,     -- NULL = empty DB
       COL_LENGTH('dbo.Proprietarios', 'IBAN')               AS HasIBAN,    -- NULL = MarketFields missing
       COL_LENGTH('dbo.ApplicationSettings', 'MarketProfile') AS HasMarket;  -- NULL = MarketFields missing
```

- No row in step 1, or `HasApp` = `NULL` → new/empty DB: run **3.1** (snapshot).
- `HasApp` not null → this is an older install: make a backup and run **3.2** (migrations). If it is a test DB with no data you care about, you may drop it and use **3.1**.

> "Database from an older version" simply means: a `PropertyManagerDB` already created by an older install of this app (schema without `HistoricoArrendamentos`, `TaxaIRS` or `MarketFields`, for example), possibly with your data. It does **not** mean any `.bak`, nor a 2024 database, nor a demo database - nothing needs to be restored.

> **Important (database name / SQL instance):** the script below creates a database named `PropertyManagerDB` on the instance you pass to `sqlcmd`. For **Development testing** (§4-§6) that is exactly right. For **hosting on IIS/Production on your PC** (§7), the apps read the connection from `PropertyManagerFL.Api/appsettings.Production.json` and `PropertyManagerFL.UI/appsettings.Production.json` (`ConnectionStrings:PMConnection`), which by default point to `DESKTOP-SLIMNUD\SQLEXPRESS` / `PropertyManagerDB_Production`. **Before publishing to IIS**, align in these two files the `Data Source` (the real SQL instance on that PC, e.g. `.\SQLEXPRESS`) and the `Initial Catalog` (the database name you created). Simple option: run the script as-is (creates `PropertyManagerDB`) and change both files to `Data Source=.\SQLEXPRESS;Initial Catalog=PropertyManagerDB;...`. Do not hand-edit the generated snapshot.

### 3.1 Fresh clone - run **only** this script (1 command)

The snapshot `SqlData_Script/PropertyManagerDB.sql` creates the `PropertyManagerDB` database if missing, creates the `[Identity]` schema and installs the full schema + reference data. **It must run against a new/empty database** (it fails fast with an explicit error if application tables already exist):

```powershell
sqlcmd -S .\SQLEXPRESS -E -i SqlData_Script\PropertyManagerDB.sql -b
```

> Nothing else is needed. The files in `PropertyManagerFL.Infrastructure/Database/` are **not** part of a clone install (their changes are already inside this snapshot). The 3 `maximum key length for a clustered index is 900 bytes` warnings (`PK_UserLogins/UserRoles/UserTokens`) are expected for the Identity schema — not errors. The file is **UTF-16 LE** (SMO native format): it preserves accents and does not trigger the line-1 `Msg 102`.

### 3.2 Only if you already had a database from an older version

If `PropertyManagerDB` already exists (old install, with data), do **not** run the snapshot. Make a backup and apply the idempotent migrations in `PropertyManagerFL.Infrastructure/Database/` (`EndLeaseAndArchiving.sql`, `TaxaIRSAndNetValues.sql`, `MarketFields.sql`, `RentUpdateReferenceYear.sql`, `FractionAlienation.sql`, `LitigationModule.sql`, `LitigationDossierFixes.sql`, `FixOwnerUpdateProcedure.sql`, and optionally `DevelopmentInitializeLoggingFix.sql`) once - see [DATABASE.md](DATABASE.md), section 4.

### 3.3 Verify

```sql
SELECT (SELECT COUNT(*) FROM sys.tables  WHERE is_ms_shipped=0) AS Tabelas,      -- 85
       (SELECT COUNT(*) FROM sys.views   WHERE is_ms_shipped=0) AS Vistas,       -- 6
       (SELECT COUNT(*) FROM sys.objects WHERE type IN ('FN','IF','TF') AND is_ms_shipped=0) AS Funcoes, -- 2
       (SELECT COUNT(*) FROM sys.procedures WHERE is_ms_shipped=0) AS Procedures; -- 327
SELECT TaxaIRS FROM dbo.ApplicationSettings;  -- 25 (percentage)
```

> The counts are those of the verified snapshot; the header of `SqlData_Script/PropertyManagerDB.sql` itself lists the migrations included. If the number of procedures differs slightly, check the header instead of editing the generated script.

### 3.4 Sanitised values in the snapshot

The `dbo.ApplicationSettings` row contains *placeholders*. Adjust only what is needed for the local test (replace the paths with your own; do not use these values in Production):

```sql
UPDATE dbo.ApplicationSettings
SET ApiKey = N'<local-value-of-your-choice>',
    BackupBaseDados = N'C:\Backups\PropertyManagerFL\Backups\BaseDados',
    BackupOutrosFicheiros = N'C:\Backups\PropertyManagerFL\Backups\Ficheiros'
WHERE Id = 1;
```

- The `TaxaIRS` field comes as `25` (25%); adjust it in **Admin → Settings** if the rate is different. Old values in fraction form (`0.25`) are converted to `25` by the idempotent migration `TaxaIRSAndNetValues.sql`.
- The `ApiKey` above is an application configuration field; it is **not** the middleware key. The `ApiKey` header key is the one from user-secrets (§4) and must be the same in the API and the UI.
- The SMTP fields in the database stay `NULL`; the UI reads `EmailConfiguration` from configuration (Production: `PM_EMAIL_*` Secrets), not from that row.
- The snapshot includes the `admin@propertymanager.pt` account, but the password is not documented and must not be reused. Create your own user through the UI (§5).
- The snapshot **does not** contain properties, tenants, leases or notifications. Create test data with fictional names.
- If the database already exists from a previous version, do **not** run the snapshot: make a backup and apply the idempotent migration `EndLeaseAndArchiving.sql` (see [DATABASE.md](DATABASE.md) (PT), §4).

## 4. Development secrets

The values in `appsettings*.json` are placeholders. Each project has a different `UserSecretsId`, so **set them per project**:

### API

```powershell
dotnet user-secrets set --project PropertyManagerFL.Api "ConnectionStrings:PMConnection" "Data Source=.\SQLEXPRESS;Initial Catalog=PropertyManagerDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False"
dotnet user-secrets set --project PropertyManagerFL.Api "ApiKey" "<local-api-key>"
dotnet user-secrets set --project PropertyManagerFL.Api "SyncfusionLicenseKey" "<syncfusion-key>"
dotnet user-secrets set --project PropertyManagerFL.Api "JWT:Secret" "<secret-with-32-characters-or-more>"
dotnet user-secrets set --project PropertyManagerFL.Api "JWT:Issuer" "https://localhost:5001/"
dotnet user-secrets set --project PropertyManagerFL.Api "JWT:Audience" "https://localhost:5001/"
dotnet user-secrets set --project PropertyManagerFL.Api "JWT:ExpiraEmMinutos" "120"
```

`JWT:Secret` is validated at startup (32+ characters, cannot start with `<`). The connection string is only needed if your instance differs from `appsettings.Development.json`.

### UI

```powershell
dotnet user-secrets set --project PropertyManagerFL.UI "ApiKey" "<same-local-api-key>"
dotnet user-secrets set --project PropertyManagerFL.UI "SyncfusionLicenseKey" "<syncfusion-key>"
dotnet user-secrets set --project PropertyManagerFL.UI "GoogleMaps:ApiKey" "<google-maps-key>"
dotnet user-secrets set --project PropertyManagerFL.UI "ConnectionStrings:PMConnection" "Data Source=.\SQLEXPRESS;Initial Catalog=PropertyManagerDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False"
```

The UI `ApiKey` must be **exactly the same** as the API one. Syncfusion must be the **same valid 35.2.x key** in both projects, with all editions. `GoogleMaps:ApiKey` is only needed for the maps (`/maps`, `/gmap`); without it the Google Maps script is not loaded. Development does **not** need `EmailConfiguration` values: the base section already exists in `appsettings.json` and the Development sender does not open SMTP. In Production, real delivery uses the `PM_EMAIL_*` Secrets (§7).

> In `Production` user-secrets are **not** loaded — see §7 and [PRODUCTION.md](PRODUCTION.md) (PT).

## 5. First user and first login

There is no ready-to-use login account: the SQL scripts create the Identity tables (`dbo.AspNetUsers`, etc.), but the snapshot's `admin@propertymanager.pt` account has no known password. The “first user” is the account **you** create at `/Identity/Account/Register`; the application writes it to those tables, not the database scripts.

Development needs **no SMTP**: registration uses the Development sender, which writes the message (including the link) to the log (`dbo.PMLogs`) instead of sending it, and the **Register confirmation** page shows the **Click here to confirm your account** link. In Production delivery is real and uses the `PM_EMAIL_*` Secrets (§7).

### 5.1 Register and confirm (Development)

1. Open `https://localhost:7181/` → **Register** (or `https://localhost:7181/Identity/Account/Register?returnUrl=%2F`).
2. Enter a test e-mail and password (minimum 6 characters) and submit.
3. The **Register confirmation** page shows the **Click here to confirm your account** link. Click that link.
4. Log in with the e-mail and password from step 2.

If the link expires, reload the confirmation page: a new link is generated. Do **not** edit the database to set `EmailConfirmed=1`: that leaves the user without a coherent confirmation. The snapshot's `admin@propertymanager.pt` account is only a reference; its password is unknown — create your own.

To send messages/letters through the UI after logging in, Development also writes them to the log. For real delivery, use Production with SMTP configured in the `PM_EMAIL_*` Secrets.

## 6. Development startup and smoke test

In **two terminals**, from the repository root:

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run --project PropertyManagerFL.Api
```

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run --project PropertyManagerFL.UI
```

The API and the UI **must be running at the same time**. Quick check:

```powershell
curl.exe -k -s -o NUL -w '%{http_code}' -H "ApiKey: <local-api-key>" https://localhost:5001/api/Imoveis/TableHasData
curl.exe -k -s -o NUL -w '%{http_code}' -H "ApiKey: <local-api-key>" https://localhost:5001/api/Notifications/alerts
curl.exe -k -s -H "ApiKey: <local-api-key>" https://localhost:5001/api/Templates/GetTemplatesFilenamesFromServer/pt-PT
curl.exe -k -s -o NUL -w '%{http_code}' -I https://localhost:7181/
```

Expected: `200`, `200`, a list of `.dotx` files and `302` to `Identity/Account/Login`.

This is a **single-user** app (one landlord). For manual `curl` calls, the inbox and the notification counter also require the `X-User-Id` header with that account's `Id` (the UI sends it automatically). To get it:

```sql
SELECT Id, Email FROM dbo.AspNetUsers;  -- returns 1 row (your account)
```

```powershell
curl.exe -k -s -o NUL -w '%{http_code}' -H "ApiKey: <local-api-key>" -H "X-User-Id: <id>" https://localhost:5001/api/Notifications/unread-count
curl.exe -k -s -H "ApiKey: <local-api-key>" -H "X-User-Id: <id>" "https://localhost:5001/api/Notifications?take=1"
```

Expected: `200` on both endpoints; without `X-User-Id` they return `400` (a technical requirement of that endpoint, not multi-user support).

After logging in, do a non-destructive smoke test: bell and inbox, create a fictional property/unit/tenant, record a rent payment, generate a letter/PDF and upload a file. To test **End lease** and **Archive**, create disposable records: an active lease blocks archiving and debt does not block lease termination (it only raises an alert). On startup the API creates the pending alerts for the single user — there is no need to populate notifications by hand. On an issued revocation letter, use **Register tenant's reply** in the lease edit form and confirm that the "revocation letter with no reply" alert disappears.

Also include in the smoke test: generate a letter/contract and confirm that the text and values (currency, decimals, month/date) come out in the language set in **Admin → Settings**; create an update coefficient and check that, on error, the toast shows the reason and a correlation ID that also appears in `dbo.PMLogs`.

More details: [LOCAL-SETUP.md](LOCAL-SETUP.md) (PT) and [DATABASE.md](DATABASE.md) (PT).

## 7. Optional: host on IIS on the PC (Windows 10 or 11) — no runner

> **No runner / don't want GitHub Actions?** You don't need them. You can run the app on your own PC manually with the `./.github/scripts/deploy-iis.ps1` script (recommended). No programming knowledge required, but follow the steps carefully. A runner/`gh workflow run` is only needed for automatic CD (advanced).

### 7.1 Install IIS + .NET 10 Hosting Bundle (Windows 10 or 11)
1. **Enable IIS:** `Win+R` → type `optionalfeatures` → Enter → check **Internet Information Services (IIS)** (defaults are fine; *Web Management Tools* and *World Wide Web Services*) → OK.
2. **Install the .NET 10 Hosting Bundle** (the app targets `net10.0` — the **.NET 11 bundle does not replace** 10; they can be installed side by side): open https://dotnet.microsoft.com/en-us/download/dotnet/10.0 → Windows → **Hosting Bundle** (recommended 10.0.16: https://dotnet.microsoft.com/en-us/download/dotnet/thank-you/runtime-aspnetcore-10.0.16-windows-hosting-bundle-installer). Run the `.exe` as **Administrator**.
3. Open PowerShell as **Administrator** and run `iisreset`. (The Hosting Bundle includes the ASP.NET Core Module/ANCM; URL Rewrite is not required.)

### 7.2 Run the app (no runner) — recommended
Before you start:
- The database must exist (§3). The deploy **does not** create or migrate the DB.
- You need your own keys/values (Syncfusion, Google Maps, SMTP, etc.). They are set **in this PowerShell session** — you do **not** need to create GitHub Secrets (Secrets are only for automatic CD).
- .NET 10 and .NET 11 SDKs/Hosting Bundles can coexist on the same machine; this app uses .NET 10 (`global.json`).

**Where and how:** in the project folder (the one you downloaded/cloned — the folder that contains `PropertyManagerFL.sln`), open **PowerShell as Administrator**. Run **all steps in the same window** (do not close it: the values exist only in that session).

**Step 1 — Align the database connection (before publishing)**
Edit these two files and confirm `ConnectionStrings:PMConnection` matches the real **SQL instance** and **database name** on that PC:
- `PropertyManagerFL.Api/appsettings.Production.json`
- `PropertyManagerFL.UI/appsettings.Production.json`

Example (if you ran the §3 script as-is, the DB is named `PropertyManagerDB`): `Data Source=.\SQLEXPRESS;Initial Catalog=PropertyManagerDB;Integrated Security=True;...` (adjust the instance if yours is not `.\SQLEXPRESS`).

**Step 2 — Publish the API and UI** (builds and produces the files for IIS in temporary folders). The first time may take a few minutes:
```powershell
cd C:\path\to\PropertyManagerFL   # <- change to your project folder

$apiOut = Join-Path $env:TEMP 'PM-Api'
$uiOut  = Join-Path $env:TEMP 'PM-UI'
dotnet publish PropertyManagerFL.Api/PropertyManagerFL.Api.csproj -c Release -o $apiOut
dotnet publish PropertyManagerFL.UI/PropertyManagerFL.UI.csproj -c Release -o $uiOut
```

**Step 3 — Set the values (replace `<...>` with your real values; do not commit):**
```powershell
$env:PM_API_KEY               = '<value-you-choose>'               # must be the same for API and UI
$env:PM_SYNCFUSION_LICENSE     = '<your-syncfusion-35.2.x-key>'
$env:PM_SYNCFUSION_LICENSE_API = '<your-syncfusion-35.2.x-key>'    # can be the same
$env:PM_JWT_SECRET            = '<secret-with-32-characters-or-more>'
$env:PM_JWT_ISSUER            = 'https://localhost:5001/'
$env:PM_JWT_AUDIENCE          = 'https://localhost:5001/'
$env:PM_JWT_EXPIRA_EM_MINUTOS = '120'
$env:PM_EMAIL_USERNAME = '<email>'; $env:PM_EMAIL_SMTPSERVER = '<smtp>'; $env:PM_EMAIL_PORT = '<port>'; $env:PM_EMAIL_PASSWORD = '<password>'; $env:PM_EMAIL_FROM = '<email>'
$env:PM_GOOGLE_MAPS_KEY = '<your-google-maps-key>'
# Only so the script can locate backup folders and set permissions (NOT the connection the app uses).
# Use the SAME instance/DB you configured in Step 1:
$env:PM_PMCONNECTION = 'Server=.\SQLEXPRESS;Database=PropertyManagerDB;Trusted_Connection=True;TrustServerCertificate=True;'
```

**Step 4 — Create and configure the IIS sites** (uses the folders from step 2):
```powershell
powershell -ExecutionPolicy Bypass -File .\.github\scripts\deploy-iis.ps1 -ApiPublishDir $apiOut -UiPublishDir $uiOut
```
The script creates sites/pools/bindings, copies files, applies permissions on runtime folders, and writes configuration into `web.config`. If something is missing, it prints a message telling you what.

**Result:** API at `http://localhost:4300` and UI at `https://localhost:4310`. If the pools are new, grant a SQL login + `db_owner` to `IIS APPPOOL\PropertyManagerApi` and `IIS APPPOOL\PropertyManagerFL` on the DB (otherwise the app returns 500) — see [DATABASE.md](DATABASE.md).

> **Alternative (more technical):** create the sites manually in IIS and copy the published folders; in that case you must set the same values in `web.config` and grant write permissions on the folders — see [PRODUCTION.md](PRODUCTION.md). The step-3 script does all of this for you.

### 7.3 Alternative: automatic CD (only if you want it)
Requires a self-hosted runner registered **in this repo/fork** with the `iis-propertymanager` label and the GitHub Secrets listed in [PRODUCTION.md](PRODUCTION.md). Order: **DB → deploy → verification**. Trigger with `gh workflow run cd.yml --repo fauxtix/PropertyManagerFL --ref master`.

### 7.4 Verify
Use the commands in section 4 of [PRODUCTION.md](PRODUCTION.md): API `401` without a key and `200` with a key, `unread-count`/inbox `200` with `X-User-Id`, `302` on the UI, 5 `.dotx` templates, bindings `HTTP://*:4300/` and `HTTPS://*:4310/`. Do not run end-lease/archiving on real data without authorisation and a backup.

> First login on IIS/Production: same as §5, but e-mail delivery is real — configure `PM_EMAIL_*` for a valid SMTP. The Production UI requires a confirmed e-mail.

## 8. Checklist / common problems

- [ ] `dotnet --version` → 10.0.x; `dotnet dev-certs https --trust`
- [ ] `PropertyManagerDB` created **before** the scripts; counts 79 / 6 / 2 / 297 and `TaxaIRS = 25`
- [ ] `ApiKey` identical in the API and the UI; `JWT:Secret` with 32+ characters
- [ ] Valid 35.2.x Syncfusion key in both projects
- [ ] Google Maps key configured (`GoogleMaps:ApiKey` in Development; `PM_GOOGLE_MAPS_KEY` in Production)
- [ ] In Production, `PM_EMAIL_*` configured with a real SMTP (Development does not need it)
- [ ] User registered **and** confirmed; login successful
- [ ] API + UI running simultaneously on ports 5001 / 7181
- [ ] Smoke test with `ApiKey` and `X-User-Id` completed

| Symptom | Probable cause | Fix |
|---|---|---|
| `401` from the API | Missing `ApiKey` header or different values | Confirm both user-secrets; the header is `ApiKey`, not `X-ApiKey` |
| API does not start: `JWT secret must be set...` | `JWT:Secret` missing/short/starts with `<` | Set 32+ characters |
| UI does not start: `Email configuration is missing or invalid` | `EmailConfiguration` section missing | Restore the base `appsettings.json` section (Development does not use the values) |
| Registration returns `500` in Production | Real SMTP unreachable or without AUTH | Confirm the `PM_EMAIL_*` Secrets and access to the SMTP server |
| Confirmation page without a link | Wrong page or expired link | Go back to `/Identity/Account/Register` or reload the confirmation |
| `/Notifications/unread-count` → `400` | Missing `X-User-Id` | Use the `Id` from `dbo.AspNetUsers` (§6) |
| Syncfusion warning/watermark | Invalid key, wrong version or only in one project | [SYNCFUSION-LICENSES.md](SYNCFUSION-LICENSES.md) (PT) |
| `Failed to bind ... 4300` in Dev | Kestrel profile/BaseUrl with the IIS port | Check 5001/5000 and 7181/5152 and the Development `BaseUrl` |
| IIS site won't start / 500.31 “framework not found” | **.NET 10** Hosting Bundle missing (11 does not replace 10) | Install the .NET 10 Hosting Bundle ([link](https://dotnet.microsoft.com/en-us/download/dotnet/thank-you/runtime-aspnetcore-10.0.16-windows-hosting-bundle-installer)) as admin and run `iisreset` (§7.1) |
| `Login failed for user 'IIS APPPOOL\...'` | New pool without a SQL login | Run `Login_*.sql` + `UsersAndSchemas.sql` and grant `db_owner` (§7.2 / [DATABASE.md](DATABASE.md)) |
| Deploy does not start / no runner | Runner not registered in this repo or wrong label | Register with `iis-propertymanager` in the correct repo/fork, or use the manual deploy §7.2 (no runner) |

## References

- [DATABASE.md](DATABASE.md) (PT) — schema, script order, migration of existing databases
- [LOCAL-SETUP.md](LOCAL-SETUP.md) (PT) — ports, secrets, themes/languages, troubleshooting
- [SYNCFUSION-LICENSES.md](SYNCFUSION-LICENSES.md) (PT) — key version/edition
- [PRODUCTION.md](PRODUCTION.md) (PT) — IIS, GitHub Secrets, post-deploy verification
- [User manual (EN)](../PropertyManagerFL.UI/docs/Help.en.md) — also PT/ES/FR, readable on GitHub without installing the app
- [Operations guide (PT)](../PropertyManagerFL.UI/docs/GuiaOperacoes.md) — non-obvious day-to-day steps
