# Notifications and alerts — agent playbook

Read this before changing alert rules, notification actions, or the inbox/bell.

## Behaviour

- The product is **single-user**. Alerts are materialised into `dbo.Notifications` at API startup and when the
  bell/inbox loads. Dedupe key is `kind|resource` (the per-recipient storage is a technical detail, not multi-user support).
- **Concluir** only marks the alert as read/completed. It does not fix the underlying
  problem, and a completed alert is **not recreated automatically** while the condition persists.
  Fixing the cause does not close it either; the user must complete it. Reopen brings it back.
- The suggested action is a hint, not a full instruction; keep the user guide/table in sync.
- The unanswered-revocation-letter alert is closed by registering the tenant's reply from the lease
  edit form (`GET api/Arrendamentos/RegistaRespostaCartaRevogacao/{id}?answerDate=...`, sets
  `RespostaCartaRevogacao=1` + `DataRespostaCartaRevogacao`).

## Agenda markers (`Appointments`)

`RefreshAlertsAsync` also projects operational dates into the agenda (table `Appointments`,
surface `/calendar`). These are **action reminders**, not copies of the alerts:

- rent-update letter: anniversary of `Data_Inicio` minus `PrazoEnvioCartaAumento`;
- effective rent update: the anniversary date;
- lease term: `Data_Fim` minus `PrazoEnvioCartaRevogacao` (never the end date itself);
- tenant communications: only when the letter was actually sent — response deadline
  (`DataEnvioCarta*` + matching `PrazoRespostaCarta*`), a record on the reply date when
  `RespostaCarta*` is set, and a new overdue record when the deadline passes without a reply;
- rent-update letters already sent: tenant document `DocumentType=16` (its `ReferralDate`);
- rent due soon: `Data_Pagamento` within 10 days.

All prazos come from `ApplicationSettings` (edited in `/admin/appsettings`); there are **no
hardcoded defaults** — a prazo of `0` disables that alert/reminder (including the revocation
response alert). Rules: `IsAllDay=false`, times start
at 09:00 with one fixed slot per situation type
(09:00 overdue, 09:30 rent-update letter, 10:00 effective update, 10:30 letter sent, 11:00 lease
term, 11:30 response deadline, 12:00 reply received, 12:30 rent due; +30 min for a second event of
the same type on the same day). Dedupe by subject + day (an existing `[PMFL]` event is never
recreated); a static semaphore serialises the startup seeding and the bell/inbox refresh. Markers
are never deleted automatically (stale ones stay until the user removes them). The `Mensagens`
(email) module has no response prazo setting, so it does not generate agenda markers.

## Localization

- `UI/Services/NotificationTextFormatter.cs` maps the stored Portuguese API text to
  `Notification*` resource keys. A new alert kind needs a rule in `NotificationService` and keys in
  all four `App*.resx`.
- Keep old formatter mappings when changing a stored suggestion; notifications already in the DB
  still use the old text.
- See [localization.md](localization.md).

## Key files

- `PropertyManagerFL.Infrastructure/Services/NotificationService.cs`
- `PropertyManagerFL.Infrastructure/Repositories/NotificationRepository.cs`
- `PropertyManagerFL.UI/Services/NotificationTextFormatter.cs`
- `PropertyManagerFL.UI/Pages/Notifications/*`
- `PropertyManagerFL.Tests/NotificationTextFormatterTests.cs`

## Verify

Build + tests; then check one alert is not duplicated on restart, completes, and does not
reappear after a refresh.
