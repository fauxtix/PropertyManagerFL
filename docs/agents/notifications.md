# Notifications and alerts — agent playbook

Read this before changing alert rules, notification actions, or the inbox/bell.

## Behaviour

- Alerts are **per user** and materialised into `dbo.Notifications` at API startup and when the
  bell/inbox loads. Dedupe key is `kind|resource`.
- **Concluir** only marks the alert as read/completed for that user. It does not fix the underlying
  problem, and a completed alert is **not recreated automatically** while the condition persists.
  Fixing the cause does not close it either; the user must complete it. Reopen brings it back.
- The suggested action is a hint, not a full instruction; keep the user guide/table in sync.
- The unanswered-revocation-letter alert is closed by registering the tenant's reply from the lease
  edit form (`GET api/Arrendamentos/RegistaRespostaCartaRevogacao/{id}?answerDate=...`, sets
  `RespostaCartaRevogacao=1` + `DataRespostaCartaRevogacao`).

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

Build + tests; then check one alert is not duplicated on restart, completes per user, and does not
reappear after a refresh.
