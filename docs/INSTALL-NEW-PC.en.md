# Installing on another PC to test (single guide)

> **Language:** this guide is in English. Portuguese original: [INSTALL-NEW-PC.md](INSTALL-NEW-PC.md). The remaining detailed guides ([DATABASE.md](DATABASE.md), [LOCAL-SETUP.md](LOCAL-SETUP.md), [SYNCFUSION-LICENSES.md](SYNCFUSION-LICENSES.md), [PRODUCTION.md](PRODUCTION.md)) are written in Portuguese and start with a short English `TL;DR`.

This is the entry guide to **install the application on a clean PC and test it**. It is written in execution order; the more detailed guides are linked at the end of each section. The recommended path is **Development/Kestrel** (§1–§6). IIS/CD is optional (§7).

## 0. What `git clone` does not bring

| Item | Who creates it |
|---|---|
| GitHub Secrets (`PM_API_KEY`, Syncfusion, JWT, e-mail, …) | Each person, in the *Settings* of their own repo/fork |
| API and UI user-secrets | Each person, with `dotnet user-secrets set --project ...` |
| Database and its data | Each person, manually (there are no active EF migrations) |
| Development HTTPS certificate | Each PC, with `dotnet dev-certs https --trust` |
| Syncfusion licences | Each person, with their own account (Community/Enterprise) |
| IIS, app pools, SQL logins and deploy secrets | Each server; CD publishes files, it does not install or configure IIS |

> The `ApiKey` in the `ApplicationSettings` row of the database is a **generic** sanitised value. The `ApiKey` header required by `ApiKeyMiddleware` comes from **user-secrets/Secrets** and must be the same in the API and the UI — see §4 and §3.

## 1. Prerequisites

| Software | Development (recommended) | IIS/CD (optional) |
|---|---|---|
| **.NET 10 SDK** | Required — `global.json` pins `10.0.404` (`rollForward: latestPatch`). `dotnet --version` | The runner installs the SDK from `global.json` |
| **SQL Server Developer, Community or Express** | Required; local instance, any name. The project was developed with `SQLEXPRESS` | Optional; the Production database may be on another machine |
| **SSMS** or `sqlcmd` | Required to create the database and run the scripts | `sqlcmd` on the server, if the migration is manual |
| **Dev HTTPS certificate** | `dotnet dev-certs https --trust` | Not applicable (CD uses a certificate in `LocalMachine\My`) |
| **Your own Syncfusion account** | **35.2.x key with all editions**, for the UI **and** the API — [SYNCFUSION-LICENSES.md](SYNCFUSION-LICENSES.md) (PT) | Two GitHub Secrets, ideally with the same value |
| **Test SMTP** | [smtp4dev](https://github.com/rnwood/smtp4dev) (free) or real credentials — needed to register the first user (§5) | `PM_EMAIL_*` in the Secrets |
| **Git** / **GitHub CLI (`gh`)** | Required / recommended | `gh` to trigger the CD |
| **IIS + .NET Hosting Bundle (ANCM)** | Not needed | Required **before** the first deploy: `deploy-iis.ps1` creates sites/pools, but does **not install** IIS or the Hosting Bundle. The current script does not use URL Rewrite. |
| **Self-hosted Windows runner** | Not needed | Registered **in this repo/fork** with the label `iis-propertymanager`; `shell: powershell` (not `pwsh`) |

Notes:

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

### 3.1 Create the empty database

**No** script in the repository contains `CREATE DATABASE` or `DROP DATABASE` — create it first, in SSMS or with `sqlcmd`:

```sql
CREATE DATABASE [PropertyManagerDB];
GO
```

### 3.2 Install the schema — choose **one** path

**Recommended on a new PC: the generated snapshot.** It is the same schema as the modular scripts, already includes the end-lease/archiving migrations, `TaxaIRS`/net amount and the log-reset fix, plus notifications; it contains no operational data:

```powershell
sqlcmd -S .\SQLEXPRESS -E -i SqlData_Script\PropertyManagerDB.sql -b
```

Alternative: run the modular scripts in the order given in [DATABASE.md](DATABASE.md) (PT) (`WorkingTables.sql`, `LookupTablesWithData.sql`, `UserDefinedFunctions.sql`, `StoredProcedures.sql`, `Views.sql`). **Never run both paths on the same database.**

### 3.3 Verify

```sql
SELECT (SELECT COUNT(*) FROM sys.tables  WHERE is_ms_shipped=0) AS Tabelas,      -- 79
       (SELECT COUNT(*) FROM sys.views   WHERE is_ms_shipped=0) AS Vistas,       -- 6
       (SELECT COUNT(*) FROM sys.objects WHERE type IN ('FN','IF','TF') AND is_ms_shipped=0) AS Funcoes, -- 2
       (SELECT COUNT(*) FROM sys.procedures WHERE is_ms_shipped=0) AS Procedures; -- 297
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
- The SMTP fields in the database stay `NULL`; the UI reads `EmailConfiguration` from configuration/secrets (§4), not from that row.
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
dotnet user-secrets set --project PropertyManagerFL.UI "EmailConfiguration:SmtpServer" "localhost"
dotnet user-secrets set --project PropertyManagerFL.UI "EmailConfiguration:Port" "2525"
dotnet user-secrets set --project PropertyManagerFL.UI "EmailConfiguration:Username" "dev"
dotnet user-secrets set --project PropertyManagerFL.UI "EmailConfiguration:Password" "dev"
dotnet user-secrets set --project PropertyManagerFL.UI "EmailConfiguration:From" "dev@localhost"
dotnet user-secrets set --project PropertyManagerFL.UI "ConnectionStrings:PMConnection" "Data Source=.\SQLEXPRESS;Initial Catalog=PropertyManagerDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False"
```

The UI `ApiKey` must be **exactly the same** as the API one. The `EmailConfiguration` section is mandatory at startup; the values above point to smtp4dev (§5). Syncfusion must be the **same valid 35.2.x key** in both projects, with all editions.

> In `Production` user-secrets are **not** loaded — see §7 and [PRODUCTION.md](PRODUCTION.md) (PT).

## 5. First user and first login

The UI requires e-mail confirmation (`RequireConfirmedAccount = true`). Registration calls `EmailSender.SendEmailAsync` **before** showing the confirmation page, so a working SMTP is required — even though the page shows the confirmation link. To test without real credentials, use smtp4dev.

### 5.1 Local SMTP (recommended)

```powershell
winget install Rnwood.Smtp4dev        # or: dotnet tool install -g Rnwood.Smtp4dev
$env:ServerOptions__Urls = 'http://localhost:5002'   # 5000 is taken by the API
$env:ServerOptions__Port = '2525'
$env:ServerOptions__AuthenticationRequired = 'true'
$env:ServerOptions__SmtpAllowAnyCredentials = 'true'
smtp4dev
```

Leave this window open. The smtp4dev web interface is at `http://localhost:5002`. The `AuthenticationRequired`/`SmtpAllowAnyCredentials` variables make the server advertise AUTH and accept the fictitious credentials `dev`/`dev` used in §4 (the application's MailKit always authenticates).

### 5.2 Register and confirm

1. Open `https://localhost:7181/` → **Register** (or `https://localhost:7181/Identity/Account/Register?returnUrl=%2F`).
2. Enter a test e-mail and password (minimum 6 characters) and submit.
3. The **Register confirmation** page shows the **Click here to confirm your account** link (the same link also appears in the smtp4dev inbox). Click that link.
4. Log in with the e-mail and password from step 2.

If registration returns `500`, SMTP is unreachable or does not advertise AUTH — check smtp4dev and the five `EmailConfiguration:*` keys. If the link expires, reload the confirmation page: a new link is generated. Do **not** edit the database to set `EmailConfirmed=1`: that does not prevent the error in step 2 and leaves the user without a coherent confirmation e-mail. The snapshot's `admin@propertymanager.pt` account is only a reference; its password is unknown — create your own.

To send messages/letters through the UI after logging in, keep smtp4dev running or replace the secrets with a real SMTP server that accepts login.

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

The inbox and the notification counter require, besides the `ApiKey`, the `X-User-Id` header with the `Id` of a user in `dbo.AspNetUsers` (the UI sends it automatically; it is only needed in `curl` calls):

```powershell
curl.exe -k -s -o NUL -w '%{http_code}' -H "ApiKey: <local-api-key>" -H "X-User-Id: <user-id>" https://localhost:5001/api/Notifications/unread-count
curl.exe -k -s -H "ApiKey: <local-api-key>" -H "X-User-Id: <user-id>" "https://localhost:5001/api/Notifications?take=1"
```

To get the id from your test database: `SELECT Id, Email FROM dbo.AspNetUsers;`. Expected: `200` on both endpoints; without `X-User-Id` they return `400`.

After logging in, do a non-destructive smoke test: bell and inbox, create a fictional property/unit/tenant, record a rent payment, generate a letter/PDF and upload a file. To test **End lease** and **Archive**, create disposable records: an active lease blocks archiving and debt does not block lease termination (it only raises an alert). On startup the API creates the pending alerts for all users — there is no need to populate notifications by hand.

Also include in the smoke test: generate a letter/contract and confirm that the text and values (currency, decimals, month/date) come out in the language set in **Admin → Settings**; create an update coefficient and check that, on error, the toast shows the reason and a correlation ID that also appears in `dbo.PMLogs`.

More details: [LOCAL-SETUP.md](LOCAL-SETUP.md) (PT) and [DATABASE.md](DATABASE.md) (PT).

## 7. Optional: IIS/CD on the new PC

1. **Install before deploying:** IIS, the **.NET Hosting Bundle/ANCM** (the published `web.config` uses `system.webServer/aspNetCore`) and the .NET 10 SDK on the runner. `deploy-iis.ps1` creates sites/pools if missing, but does not install IIS or the hosting bundle and does not use URL Rewrite.
2. **Register the runner** in the same repo/fork with `[self-hosted, Windows, iis-propertymanager]`. The service runs as `SYSTEM` (or an equivalent account with permission for IIS and certificates in `LocalMachine\My`). It uses Windows PowerShell.
3. **Configure the GitHub Secrets** listed in [PRODUCTION.md](PRODUCTION.md) (PT): `PM_API_KEY`, `PM_SYNCFUSION_LICENSE`, `PM_SYNCFUSION_LICENSE_API`, `PM_PMCONNECTION`, `PM_JWT_*`, `PM_EMAIL_*` and, optionally, `PM_UI_CERT_THUMBPRINT`. `PM_PMCONNECTION` is only used by the deploy script for ACLs; the apps' connection string comes from `appsettings.Production.json` → `PropertyManagerDB_Production`.
4. **Prepare the database before the code:** create an empty `PropertyManagerDB_Production` and install the schema from §3, **or** make a backup and apply only the idempotent migrations needed (`EndLeaseAndArchiving.sql`, `TaxaIRSAndNetValues.sql`) if the database already exists — always with authorisation and a prior backup. New pools have no SQL login: run `Login_App.sql`, `Login_Api.sql` and `UsersAndSchemas.sql` and grant `db_owner`, or use the already configured names `PropertyManagerApi` / `PropertyManagerFL`.
5. **Trigger the CD** (on a fork, change `--repo`):

   ```powershell
   gh workflow run cd.yml --repo fauxtix/PropertyManagerFL --ref master
   ```

   The order is always **database → CD → verification**. The CD never creates, drops or migrates databases.
6. **Verify** with the commands in section 4 of [PRODUCTION.md](PRODUCTION.md) (PT): API `401` without a key and `200` with a key, `unread-count`/inbox `200` with `X-User-Id`, `302` on the UI, 5 `.dotx` templates, bindings `HTTP://*:4300/` and `HTTPS://*:4310/`. Do not run end-lease/archiving on real data without authorisation and a backup.

> First login in IIS/Production: the same flow as §5, but with the real SMTP configured in the `PM_EMAIL_*` Secrets (or an smtp4dev reachable by the server). The Production UI also requires a confirmed e-mail.

## 8. Checklist / common problems

- [ ] `dotnet --version` → 10.0.x; `dotnet dev-certs https --trust`
- [ ] `PropertyManagerDB` created **before** the scripts; counts 79 / 6 / 2 / 297 and `TaxaIRS = 25`
- [ ] `ApiKey` identical in the API and the UI; `JWT:Secret` with 32+ characters
- [ ] Valid 35.2.x Syncfusion key in both projects
- [ ] smtp4dev running on port 2525 (web on 5002) during registration/message sending
- [ ] User registered **and** confirmed; login successful
- [ ] API + UI running simultaneously on ports 5001 / 7181
- [ ] Smoke test with `ApiKey` and `X-User-Id` completed

| Symptom | Probable cause | Fix |
|---|---|---|
| `401` from the API | Missing `ApiKey` header or different values | Confirm both user-secrets; the header is `ApiKey`, not `X-ApiKey` |
| API does not start: `JWT secret must be set...` | `JWT:Secret` missing/short/starts with `<` | Set 32+ characters |
| UI does not start: `Email configuration is missing or invalid` | Missing `EmailConfiguration:*` keys | Set the five keys (§4) |
| Registration returns `500` | SMTP unreachable or without AUTH | Start smtp4dev with the §5.1 variables; confirm `Port=2525` in the UI |
| Confirmation page without a link | Wrong page or expired link | Go back to `/Identity/Account/Register` or reload the confirmation |
| `/Notifications/unread-count` → `400` | Missing `X-User-Id` | Use the `Id` from `dbo.AspNetUsers` (§6) |
| Syncfusion warning/watermark | Invalid key, wrong version or only in one project | [SYNCFUSION-LICENSES.md](SYNCFUSION-LICENSES.md) (PT) |
| `Failed to bind ... 4300` in Dev | Kestrel profile/BaseUrl with the IIS port | Check 5001/5000 and 7181/5152 and the Development `BaseUrl` |
| `Login failed for user 'IIS APPPOOL\...'` | New pool without a SQL login | Run `Login_*.sql` + `UsersAndSchemas.sql` (§7) |
| Deploy does not start / no runner | Runner not registered in this repo or wrong label | Register with `iis-propertymanager` in the correct repo/fork |

## References

- [DATABASE.md](DATABASE.md) (PT) — schema, script order, migration of existing databases
- [LOCAL-SETUP.md](LOCAL-SETUP.md) (PT) — ports, secrets, themes/languages, troubleshooting
- [SYNCFUSION-LICENSES.md](SYNCFUSION-LICENSES.md) (PT) — key version/edition
- [PRODUCTION.md](PRODUCTION.md) (PT) — IIS, GitHub Secrets, post-deploy verification
- [smtp4dev](https://github.com/rnwood/smtp4dev) — test SMTP server
