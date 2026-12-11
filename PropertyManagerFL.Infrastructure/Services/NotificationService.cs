using Microsoft.Extensions.Logging;
using PropertyManagerFL.Application.Interfaces.Repositories;
using PropertyManagerFL.Application.ViewModels.Arrendamentos;
using PropertyManagerFL.Application.Interfaces.Services.AppManager;
using PropertyManagerFL.Application.ViewModels.Inquilinos;
using PropertyManagerFL.Application.ViewModels.Notifications;
using PropertyManagerFL.Application.ViewModels.Recebimentos;
using PropertyManagerFL.Core.Entities;

namespace PropertyManagerFL.Infrastructure.Services;

/// <summary>
/// Server-side notification operations and the single rules engine for operational alerts.
/// Alerts are materialised into the user's inbox; the bell/inbox is the only surface that
/// renders them, so completion state is respected everywhere.
/// </summary>
public class NotificationService : INotificationService
{
    private readonly INotificationRepository _notifications;
    private readonly IAppointmentRepository _appointments;
    private readonly IAppSettingsRepository _appSettings;
    private readonly IArrendamentoRepository _leases;
    private readonly IInquilinoRepository _tenants;
    private readonly IRecebimentoRepository _payments;
    private readonly ILogger<NotificationService> _logger;

    // Serialises the agenda sync: the API startup seeding and the bell/inbox refresh can overlap.
    private static readonly SemaphoreSlim CalendarSyncGate = new(1, 1);

    public NotificationService(
        INotificationRepository notifications,
        IAppointmentRepository appointments,
        IAppSettingsRepository appSettings,
        IArrendamentoRepository leases,
        IInquilinoRepository tenants,
        IRecebimentoRepository payments,
        ILogger<NotificationService> logger)
    {
        _notifications = notifications;
        _appointments = appointments;
        _appSettings = appSettings;
        _leases = leases;
        _tenants = tenants;
        _payments = payments;
        _logger = logger;
    }

    public async Task<int> NotifyAsync(CreateNotificationVM notification)
    {
        if (string.IsNullOrWhiteSpace(notification.RecipientUserId) ||
            string.IsNullOrWhiteSpace(notification.Kind) ||
            string.IsNullOrWhiteSpace(notification.Title))
            return -1;

        return await _notifications.InsertAsync(new Notification
        {
            RecipientUserId = notification.RecipientUserId,
            TenantId = notification.TenantId,
            ActorUserId = notification.ActorUserId,
            Kind = notification.Kind,
            Title = notification.Title,
            Body = notification.Body ?? string.Empty,
            Link = notification.Link,
            Severity = string.IsNullOrWhiteSpace(notification.Severity) ? "Info" : notification.Severity,
            SuggestedAction = notification.SuggestedAction,
            ResourceType = notification.ResourceType,
            ResourceId = notification.ResourceId,
            CreatedAt = DateTime.UtcNow
        });
    }

    public async Task<IEnumerable<NotificationVM>> GetForUserAsync(string recipientUserId, int take = 100)
    {
        var items = await _notifications.GetForUserAsync(recipientUserId, take);
        return items.Select(n => new NotificationVM
        {
            Id = n.Id,
            Kind = n.Kind,
            Title = n.Title,
            Body = n.Body,
            Link = n.Link,
            Severity = n.Severity,
            SuggestedAction = n.SuggestedAction,
            ResourceType = n.ResourceType,
            ResourceId = n.ResourceId,
            CreatedAt = n.CreatedAt,
            IsCompleted = n.ReadAt.HasValue
        }).ToList();
    }

    public async Task<NotificationCountVM> GetCountAsync(string recipientUserId)
        => await _notifications.GetCountAsync(recipientUserId);

    public async Task<bool> MarkReadAsync(int id, string recipientUserId)
        => await _notifications.MarkReadAsync(id, recipientUserId);

    public async Task<bool> SetCompletedAsync(int id, string recipientUserId, bool completed)
        => await _notifications.SetCompletedAsync(id, recipientUserId, completed);

    public async Task<int> MarkAllCompleteAsync(string recipientUserId)
        => await _notifications.MarkAllReadAsync(recipientUserId);

    public async Task<int> MarkAllReadAsync(string recipientUserId)
        => await _notifications.MarkAllReadAsync(recipientUserId);

    public async Task<int> MarkSeenAsync(string recipientUserId)
        => await _notifications.MarkSeenAsync(recipientUserId);

    /// <summary>
    /// Computes the operational alerts materialised into the bell/inbox.
    /// Best-effort: any data-source failure is logged and the remaining rules still run.
    /// </summary>
    public async Task<IEnumerable<NotificationAlertVM>> GetAlertsAsync()
    {
        var alerts = new List<NotificationAlertVM>();
        try
        {
            var settings = await _appSettings.GetSettingsAsync();
            // Terminated/archived leases stay in the database for history but must not keep producing
            // operational alerts (rent due, renewal, revocation letters, etc.). A lease is still
            // active for operational purposes until its contract end date (Data_Fim); Data_Saida is
            // only set on actual exit/revocation/archival and is handled separately.
            var leases = (await _leases.GetAll() ?? Enumerable.Empty<ArrendamentoVM>())
                .Where(l => l.Ativo && (l.Data_Fim == default || l.Data_Fim.Date >= DateTime.Today))
                .ToList();

            // Shared snapshots. Each source is optional: a failure must not suppress unrelated rules.
            var payments = new List<RecebimentoVM>();
            var tenantDocuments = new List<DocumentoInquilinoVM>();
            try { payments = (await _payments.GetAll() ?? Enumerable.Empty<RecebimentoVM>()).ToList(); }
            catch (Exception ex) { _logger.LogWarning(ex, "Alert rule 'payments snapshot' failed"); }
            try { tenantDocuments = (await _tenants.GetDocumentos() ?? Enumerable.Empty<DocumentoInquilinoVM>()).ToList(); }
            catch (Exception ex) { _logger.LogWarning(ex, "Alert rule 'tenant documents snapshot' failed"); }

            // Appointments today
            try
            {
                var appts = await _appointments.GetAllAsync();
                if (appts is not null)
                {
                    foreach (var appt in appts.Where(a => a.StartTime.Date == DateTime.Today))
                    {
                        var notes = string.IsNullOrWhiteSpace(appt.Description) ? "" : $" ({appt.Description})";
                        alerts.Add(new NotificationAlertVM
                        {
                            Kind = "Appointment",
                            Severity = "Info",
                            Title = appt.Subject,
                            Body = $"{appt.Location} ({appt.StartTime:HH:mm}){notes}".Trim(),
                            Link = "/calendar",
                            ResourceType = "Appointment",
                            ResourceId = appt.Id
                        });
                    }
                }
            }
            catch (Exception ex) { _logger.LogWarning(ex, "Alert rule 'appointments' failed"); }

            if (settings is not null && !settings.CartasAumentoAutomaticas)
            {
                // Rent update letters - manual mode
                try
                {
                    var docs = tenantDocuments;
                    if (docs is not null)
                    {
                        // BUG FIX: only documents of type 16 (rent-update letter) from previous years
                        // trigger the alert; previously every document was reported.
                        var pending = docs.Where(d => d.DocumentType == 16 && d.CreationDate.Year < DateTime.Today.Year).ToList();
                        foreach (var doc in pending)
                        {
                            alerts.Add(new NotificationAlertVM
                            {
                                Kind = "RentLetter",
                                Severity = "Success",
                                Title = "Necessário envio de carta de atualização",
                                Body = doc.NomeInquilino!,
                                Link = "/tenants",
                                ResourceType = "TenantDocument",
                                ResourceId = doc.Id,
                                PrimaryText = doc.NomeInquilino
                            });
                        }
                    }
                }
                catch (Exception ex) { _logger.LogWarning(ex, "Alert rule 'rent letters' failed"); }

                // Rent updates are due on the lease anniversary (1 year after start / last update).
                // Alert within 60 days before the anniversary so the 30-day legal notice can be sent.
                // Uses month/day anniversary (any year) to avoid the old bug that only matched leases
                // started in the next month of the same year.
                var today = DateTime.Today;
                var leasesToUpdate = leases
                    .Where(l => l.Ativo)
                    .Select(l => new { Lease = l, Anniversary = NextAnniversary(l.Data_Inicio, today), Days = DaysUntilNextAnniversary(l.Data_Inicio, today) })
                    .Where(x => x.Days >= 0 && x.Days <= 60)
                    .ToList();
                foreach (var item in leasesToUpdate)
                {
                    var lease = item.Lease;
                    var suffix = lease.EnvioCartaAtualizacaoRenda ? "" : " - não foi enviada carta de atualização!";
                    alerts.Add(new NotificationAlertVM
                    {
                        Kind = "RentUpdate",
                        Severity = "Success",
                        Title = $"Necessário atualizar renda do inquilino {lease.NomeInquilino} ({lease.Fracao})",
                        Body = suffix.TrimStart(' ', '-'),
                        Link = "/arrendamentos",
                        ResourceType = "Lease",
                        ResourceId = lease.Id,
                        PrimaryText = lease.NomeInquilino,
                        SecondaryText = lease.Fracao,
                        NeedsAction = !lease.EnvioCartaAtualizacaoRenda
                    });
                }

                if (!leasesToUpdate.Any())
                {
                    try
                    {
                        if (leases.Any() && payments.Any() &&
                            !await _leases.CartaAtualizacaoRendasEmitida(DateTime.Today.Year))
                        {
                            alerts.Add(new NotificationAlertVM
                            {
                                Kind = "RentLetters",
                                Severity = "Error",
                                Title = "Cartas de atualização de rendas não foram emitidas para o ano corrente",
                                Body = "Diploma é publicado em Outubro; cartas deverão ser enviadas antes do fim do ano.",
                                Link = "/arrendamentos",
                                ResourceType = "RentUpdate"
                            });
                        }
                    }
                    catch (Exception ex) { _logger.LogWarning(ex, "Alert rule 'rent letters issued' failed"); }
                }
            }

            // Leases ending within 4 months. Automatic renewal must NOT silence the alert:
            // the term still has to be reviewed/updated (1, 3 or more years).
            // Uses the same month-difference calculation as the Arrendamentos page.
            try
            {
                foreach (var lease in leases.Where(l => MonthsUntil(l.Data_Fim) <= 4))
                {
                    var autoRenew = settings?.RenovacaoAutomatica == true && lease.RenovacaoAutomatica;
                    var subject = $"{lease.NomeInquilino} ({lease.Fracao})";
                    alerts.Add(new NotificationAlertVM
                    {
                        Kind = "LeaseEnding",
                        Severity = "Warning",
                        Title = autoRenew
                            ? $"Contrato do inquilino {subject} vai chegar ao fim - renovação prevista"
                            : $"Contrato do inquilino {subject} está prestes a terminar",
                        Body = autoRenew
                            ? "Renovação automática ativa; confirme o termo do contrato."
                            : "Renovar data-fim, ou enviar carta de revogação",
                        SuggestedAction = autoRenew
                            ? "Atualize a data-termo do contrato (1, 3 ou mais anos) ou confirme a renovação."
                            : "Renovar data-fim, ou enviar carta de revogação.",
                        Link = "/arrendamentos",
                        ResourceType = "Lease",
                        ResourceId = lease.Id,
                        PrimaryText = lease.NomeInquilino,
                        SecondaryText = lease.Fracao,
                        AutoRenewal = autoRenew
                    });
                }
            }
            catch (Exception ex) { _logger.LogWarning(ex, "Alert rule 'lease ending' failed"); }

            // Rents due in the next 10 days. Mirrors CheckNewRents but only looks forward,
            // otherwise every historical lease would produce a permanent alert.
            try
            {
                var dueUntil = DateTime.Today.AddDays(10);
                foreach (var lease in leases.Where(l => l.Data_Pagamento.Date >= DateTime.Today &&
                                                        l.Data_Pagamento.Date <= dueUntil))
                {
                    alerts.Add(new NotificationAlertVM
                    {
                        Kind = "RentDueSoon",
                        Severity = "Warning",
                        Title = $"Renda a vencer - {lease.NomeInquilino} ({lease.Fracao})",
                        Body = $"Data de pagamento: {lease.Data_Pagamento:dd/MM/yyyy}.",
                        SuggestedAction = "Confirmar a data de pagamento e preparar o movimento de renda.",
                        Link = "/recebimentos/manutencao",
                        ResourceType = "LeasePaymentDue",
                        ResourceId = lease.Id,
                        PrimaryText = lease.NomeInquilino,
                        SecondaryText = lease.Fracao
                    });
                }
            }
            catch (Exception ex) { _logger.LogWarning(ex, "Alert rule 'rent due soon' failed"); }

            // Overdue rents, grouped by tenant, matching the dashboard/tenant checks
            // (Estado == 3 or ValorEmFalta > 0).
            try
            {
                foreach (var group in payments.Where(p => p.Renda && (p.Estado == 3 || p.ValorEmFalta > 0))
                                              .GroupBy(p => p.ID_Inquilino))
                {
                    var name = group.Select(p => p.Inquilino)
                                    .FirstOrDefault(n => !string.IsNullOrWhiteSpace(n)) ?? $"#{group.Key}";
                    var total = group.Sum(p => p.ValorEmFalta);
                    alerts.Add(new NotificationAlertVM
                    {
                        Kind = "PaymentOverdue",
                        Severity = "Error",
                        Title = $"Rendas em atraso — {name}",
                        Body = $"{group.Count()} pagamento(s) em falta, num total de {total:C}.",
                        SuggestedAction = "Verificar os movimentos em atraso e enviar carta de aviso ao inquilino.",
                        Link = "/recebimentos/manutencao",
                        ResourceType = "TenantArrears",
                        ResourceId = group.Key,
                        PrimaryText = name
                    });
                }
            }
            catch (Exception ex) { _logger.LogWarning(ex, "Alert rule 'payment overdue' failed"); }

            // Missing late-rent warning letters: same rule used by IssueLateRentLetter
            // (more than 2 due months and fewer than dueMonths - 1 letters of type 18).
            try
            {
                foreach (var group in payments.Where(p => p.Renda && p.ValorEmFalta > 0)
                                              .GroupBy(p => p.ID_Inquilino))
                {
                    var dueMonths = group.Count();
                    if (dueMonths <= 2) continue;

                    var letters = tenantDocuments.Count(d => d.TenantId == group.Key && d.DocumentType == 18);
                    if (letters >= dueMonths - 1) continue;

                    var name = group.Select(p => p.Inquilino)
                                    .FirstOrDefault(n => !string.IsNullOrWhiteSpace(n)) ?? $"#{group.Key}";
                    alerts.Add(new NotificationAlertVM
                    {
                        Kind = "LateLetterMissing",
                        Severity = "Error",
                        Title = $"Faltam cartas de aviso de rendas em atraso — {name}",
                        Body = $"{dueMonths} meses em dívida e apenas {letters} carta(s) registada(s).",
                        SuggestedAction = "Emitir as cartas de aviso em falta antes de avançar com a revogação do contrato.",
                        Link = "/tenants",
                        ResourceType = "TenantLateLetters",
                        ResourceId = group.Key,
                        PrimaryText = name
                    });
                }
            }
            catch (Exception ex) { _logger.LogWarning(ex, "Alert rule 'late letter missing' failed"); }

            // Revocation letters without an answer inside the configured deadline.
            // The deadline comes only from ApplicationSettings; 0 disables the alert.
            try
            {
                var responseDays = settings is null ? 0 : (int)settings.PrazoRespostaCartaRevogacao;
                if (responseDays > 0)
                {
                    foreach (var lease in leases.Where(l => l.EnvioCartaRevogacao &&
                                                            !l.RespostaCartaRevogacao &&
                                                            l.DataEnvioCartaRevogacao != default &&
                                                            l.DataEnvioCartaRevogacao.AddDays(responseDays).Date < DateTime.Today))
                    {
                        alerts.Add(new NotificationAlertVM
                        {
                            Kind = "LetterResponseOverdue",
                            Severity = "Error",
                            Title = $"Carta de revogação sem resposta - {lease.NomeInquilino} ({lease.Fracao})",
                            Body = $"Enviada em {lease.DataEnvioCartaRevogacao:dd/MM/yyyy}; prazo de {responseDays} dias ultrapassado.",
                            SuggestedAction = "Contactar o inquilino, registar a resposta ou avançar com a oposição à renovação.",
                            Link = "/arrendamentos",
                            ResourceType = "LeaseRevocationLetter",
                            ResourceId = lease.Id,
                            PrimaryText = lease.NomeInquilino,
                            SecondaryText = lease.Fracao
                        });
                    }
                }
            }
            catch (Exception ex) { _logger.LogWarning(ex, "Alert rule 'letter response overdue' failed"); }

            // Contract flagged as issued but without a generated document reference.
            try
            {
                foreach (var lease in leases.Where(l => l.ContratoEmitido && string.IsNullOrWhiteSpace(l.DocumentoGerado)))
                {
                    alerts.Add(new NotificationAlertVM
                    {
                        Kind = "ContractDocumentMissing",
                        Severity = "Warning",
                        Title = $"Contrato emitido sem documento — {lease.NomeInquilino} ({lease.Fracao})",
                        Body = "O contrato está assinalado como emitido mas não tem ficheiro gerado registado.",
                        SuggestedAction = "Gerar novamente o contrato.",
                        Link = "/arrendamentos",
                        ResourceType = "LeaseContract",
                        ResourceId = lease.Id,
                        PrimaryText = lease.NomeInquilino,
                        SecondaryText = lease.Fracao
                    });
                }
            }
            catch (Exception ex) { _logger.LogWarning(ex, "Alert rule 'contract document missing' failed"); }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Operational alert calculation failed");
        }

        return alerts;
    }

    /// <summary>
    /// Same month-difference calculation used by the Arrendamentos page, so the shared rules
    /// produce exactly the same set of lease-ending warnings on both surfaces.
    /// </summary>
    private static int MonthsUntil(DateTime endDate)
    {
        var today = DateTime.Today;
        // Expired terms still need action (renew the term or send a revocation letter).
        // They stay pending in the inbox until the user completes them; the inbox dedupe
        // prevents duplicate rows and a completed alert is not recreated on refresh.
        if (endDate.Date < today) return 0;
        return Math.Abs(12 * (today.Year - endDate.Year) + today.Month - endDate.Month);
    }

    /// <summary>
    /// Days until the next rent-update anniversary (month/day of lease start) on/after <paramref name="today"/>.
    /// The first eligible anniversary is at least 1 year after the lease start.
    /// </summary>
    internal static int DaysUntilNextAnniversary(DateTime startDate, DateTime today)
    {
        var next = NextAnniversary(startDate, today);
        if (next == DateTime.MaxValue.Date) return int.MaxValue;
        return (next.Date - today.Date).Days;
    }

    /// <summary>
    /// Next anniversary date (month/day of start) on/after <paramref name="today"/>, at least 1 year after start.
    /// </summary>
    internal static DateTime NextAnniversary(DateTime startDate, DateTime today)
    {
        if (startDate == default) return DateTime.MaxValue.Date;
        var firstAnniversaryYear = startDate.Year + 1;
        var year = Math.Max(firstAnniversaryYear, today.Year);
        var candidate = SafeAnniversary(startDate, year);
        if (candidate.Date < today.Date)
            candidate = SafeAnniversary(startDate, year + 1);
        if (candidate.Date < startDate.Date.AddYears(1))
            candidate = SafeAnniversary(startDate, startDate.Year + 1);
        return candidate.Date;
    }

    private static DateTime SafeAnniversary(DateTime startDate, int year)
    {
        var day = Math.Min(startDate.Day, DateTime.DaysInMonth(year, startDate.Month));
        return new DateTime(year, startDate.Month, day);
    }

    private static string AlertKey(string kind, string? resourceType, int? resourceId)
        => $"{kind}|{resourceType ?? string.Empty}|{resourceId?.ToString() ?? string.Empty}";

    /// <summary>
    /// Projects the operational dates into the agenda as ACTION reminders (never alert copies):
    /// rent-update letter (anniversary minus the configured notice), effective rent update, lease
    /// term review (end minus the configured revocation notice), response deadlines for letters that
    /// were actually sent (plus an overdue record when the reply is late), sent rent-update letters
    /// and the upcoming rent payment. Idempotent: an existing [PMFL] event with the same subject on
    /// the same day is never recreated. Times start at 09:00 with 30-minute slots per day.
    /// </summary>
    private async Task SyncAlertsToCalendarAsync(IEnumerable<NotificationAlertVM> _)
    {
        // Startup seeding and bell/inbox refresh can overlap; only one sync at a time.
        if (!CalendarSyncGate.Wait(0)) return;
        try
        {
            var today = DateTime.Today;
            var settings = await _appSettings.GetSettingsAsync();
            var leases = (await _leases.GetAll() ?? Enumerable.Empty<ArrendamentoVM>())
                .Where(l => l.Ativo && (l.Data_Fim == default || l.Data_Fim.Date >= today))
                .ToList();
            var existing = (await _appointments.GetAllAsync())?.ToList() ?? new List<Appointment>();

            // Markers are agenda reminders (action dates), not alert copies.
            // Order is used to assign deterministic times (09:00, 09:30, ...) per day.
            var markers = new List<(DateTime Date, string Subject, string Description, string Severity, int Order)>();

            // Prazos vêm exclusivamente de ApplicationSettings (edição em /admin/appsettings).
            // 0 = prazo desativado, logo não se cria o marcador correspondente.
            var envioAumentoDays = settings is null ? 0 : (int)settings.PrazoEnvioCartaAumento;
            var envioRevogacaoDays = settings is null ? 0 : (int)settings.PrazoEnvioCartaRevogacao;
            var respostaRevogacaoDays = settings is null ? 0 : (int)settings.PrazoRespostaCartaRevogacao;
            var respostaAtrasoDays = settings is null ? 0 : (int)settings.PrazoRespostaCartaAtraso;

            // 1) Rent update: the letter is due [PrazoEnvioCartaAumento] days before the anniversary
            //    (Settings); the new rent is effective on the anniversary itself.
            foreach (var lease in leases.Where(l => l.Data_Inicio != default))
            {
                var anniversary = NextAnniversary(lease.Data_Inicio, today);
                if (anniversary == DateTime.MaxValue.Date) continue;
                var who = $"{lease.NomeInquilino} ({lease.Fracao})";

                if (envioAumentoDays > 0)
                {
                    markers.Add((anniversary.AddDays(-envioAumentoDays),
                        $"[PMFL] Enviar carta de atualização de renda - {who}",
                        $"Renda atualiza a {anniversary:dd/MM/yyyy} (anuidade do contrato). Enviar a carta {envioAumentoDays} dia(s) antes (prazo configurado).",
                        "Warning", 10));
                }

                markers.Add((anniversary,
                    $"[PMFL] Atualização de renda (nova renda em vigor) - {who}",
                    $"Novo valor em vigor a partir de {anniversary:dd/MM/yyyy}.",
                    "Info", 11));
            }

            // 2) Lease term: act [PrazoEnvioCartaRevogacao] days before the end date (Settings),
            //    not on the end date itself. 0 disables the reminder.
            if (envioRevogacaoDays > 0)
            {
                foreach (var lease in leases.Where(l => l.Data_Fim != default && l.Data_Fim.Date >= today))
                {
                    var who = $"{lease.NomeInquilino} ({lease.Fracao})";
                    markers.Add((lease.Data_Fim.Date.AddDays(-envioRevogacaoDays),
                        $"[PMFL] Rever termo do contrato - {who}",
                        $"Contrato termina a {lease.Data_Fim.Date:dd/MM/yyyy}. Se não renovar, enviar a comunicação {envioRevogacaoDays} dia(s) antes (prazo configurado).",
                        "Warning", 20));
                }
            }

            // 3) Tenant communications: only for letters that were actually SENT (never hypothetical).
            //    - response-deadline reminder (send date + the matching response prazo);
            //    - when the reply is registered, a record on the reply date;
            //    - when the deadline passed with no reply, a NEW overdue record.
            foreach (var lease in leases.Where(l => l.EnvioCartaRevogacao && l.DataEnvioCartaRevogacao != default))
            {
                var who = $"{lease.NomeInquilino} ({lease.Fracao})";
                if (lease.RespostaCartaRevogacao && lease.DataRespostaCartaRevogacao != default)
                {
                    markers.Add((lease.DataRespostaCartaRevogacao.Date,
                        $"[PMFL] Resposta do inquilino (carta revogação) - {who}",
                        $"Resposta registada a {lease.DataRespostaCartaRevogacao:dd/MM/yyyy} (carta enviada a {lease.DataEnvioCartaRevogacao:dd/MM/yyyy}).",
                        "Success", 31));
                }
                else if (respostaRevogacaoDays > 0)
                {
                    var deadline = lease.DataEnvioCartaRevogacao.Date.AddDays(respostaRevogacaoDays);
                    markers.Add((deadline,
                        $"[PMFL] Prazo de resposta (carta revogação) - {who}",
                        $"Carta enviada a {lease.DataEnvioCartaRevogacao:dd/MM/yyyy}; resposta esperada até {deadline:dd/MM/yyyy} ({respostaRevogacaoDays} dia(s), prazo configurado).",
                        "Info", 30));

                    if (today > deadline)
                    {
                        markers.Add((deadline,
                            $"[PMFL] Resposta em falta (carta revogação) - {who}",
                            $"O prazo terminou a {deadline:dd/MM/yyyy} sem resposta registada.",
                            "Error", 5));
                    }
                }
            }

            foreach (var lease in leases.Where(l => l.EnvioCartaAtrasoRenda && l.DataEnvioCartaAtraso != default))
            {
                var who = $"{lease.NomeInquilino} ({lease.Fracao})";
                if (lease.RespostaCartaAtrasoRenda && lease.DataRespostaCartaAtrasoRenda != default)
                {
                    markers.Add((lease.DataRespostaCartaAtrasoRenda.Date,
                        $"[PMFL] Resposta do inquilino (carta atraso renda) - {who}",
                        $"Resposta registada a {lease.DataRespostaCartaAtrasoRenda:dd/MM/yyyy} (carta enviada a {lease.DataEnvioCartaAtraso:dd/MM/yyyy}).",
                        "Success", 31));
                }
                else if (respostaAtrasoDays > 0)
                {
                    var deadline = lease.DataEnvioCartaAtraso.Date.AddDays(respostaAtrasoDays);
                    markers.Add((deadline,
                        $"[PMFL] Prazo de resposta (carta atraso renda) - {who}",
                        $"Carta enviada a {lease.DataEnvioCartaAtraso:dd/MM/yyyy}; resposta esperada até {deadline:dd/MM/yyyy} ({respostaAtrasoDays} dia(s), prazo configurado).",
                        "Info", 30));

                    if (today > deadline)
                    {
                        markers.Add((deadline,
                            $"[PMFL] Resposta em falta (carta atraso renda) - {who}",
                            $"O prazo terminou a {deadline:dd/MM/yyyy} sem resposta registada.",
                            "Error", 5));
                    }
                }
            }

            // 4) Rent-update letters already sent (tenant document type 16 - the actual send record).
            try
            {
                var documents = (await _tenants.GetDocumentos() ?? Enumerable.Empty<DocumentoInquilinoVM>())
                    .Where(d => d.DocumentType == 16 && d.ReferralDate != default)
                    .Where(d => (today - d.ReferralDate.Date).TotalDays <= 400)
                    .GroupBy(d => d.TenantId)
                    .Select(g => g.OrderByDescending(d => d.ReferralDate).First());

                foreach (var document in documents)
                {
                    foreach (var lease in leases.Where(l => l.ID_Inquilino == document.TenantId))
                    {
                        var who = $"{lease.NomeInquilino} ({lease.Fracao})";
                        markers.Add((document.ReferralDate.Date,
                            $"[PMFL] Carta de atualização de renda enviada - {who}",
                            $"Documento registado a {document.ReferralDate:dd/MM/yyyy}.",
                            "Success", 12));
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Alert calendar sync: tenant documents snapshot failed");
            }

            // 5) Rent due soon (informational, upcoming window) - kept as a short-horizon reminder.
            foreach (var lease in leases.Where(l => l.Data_Pagamento != default))
            {
                var due = lease.Data_Pagamento.Date;
                var days = (due - today).Days;
                if (days < 0 || days > 10) continue;
                markers.Add((due,
                    $"[PMFL] Renda a vencer - {lease.NomeInquilino} ({lease.Fracao})",
                    $"Data de pagamento: {due:dd/MM/yyyy}.",
                    "Info", 40));
            }

            // Deduplicate (same subject+date) and assign deterministic times.
            // Every situation type has its own 09:00-based slot; a second event of the same type on
            // the same day moves to the next 30-minute step.
            // Never create markers in the past (they would be invisible noise); skip only that date,
            // not the other future markers for the same lease/situation.
            var occurrences = new Dictionary<(DateTime Day, int Order), int>();
            foreach (var marker in markers
                         .GroupBy(m => $"{m.Date:yyyyMMdd}|{m.Subject}", StringComparer.OrdinalIgnoreCase)
                         .Select(g => g.First())
                         .OrderBy(m => m.Date.Date).ThenBy(m => m.Order).ThenBy(m => m.Subject, StringComparer.OrdinalIgnoreCase))
            {
                var day = marker.Date.Date;
                if (day < today) continue;

                var alreadyExists = existing.Any(a =>
                    a.StartTime.Date == day &&
                    string.Equals(a.Subject, marker.Subject, StringComparison.OrdinalIgnoreCase));
                if (alreadyExists) continue;

                // 09:00 overdue, 09:30 rent-update letter, 10:00 effective update, 10:30 letter sent,
                // 11:00 lease term, 11:30 response deadline, 12:00 reply received, 12:30 rent due.
                var baseMinute = marker.Order switch
                {
                    5 => 0,
                    10 => 30,
                    11 => 60,
                    12 => 90,
                    20 => 120,
                    30 => 150,
                    31 => 180,
                    _ => 210
                };

                var key = (day, marker.Order);
                occurrences.TryGetValue(key, out var occurrence);
                occurrences[key] = occurrence + 1;

                var start = day.AddHours(9).AddMinutes(baseMinute + 30 * occurrence);

                await _appointments.InsertAsync(new Appointment
                {
                    Subject = marker.Subject,
                    Location = "PMFL",
                    Description = marker.Description,
                    StartTime = start,
                    EndTime = start.AddMinutes(30),
                    IsAllDay = false,
                    CategoryColor = CategoryColorForSeverity(marker.Severity),
                    ApptType = 5
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Alert calendar sync failed");
        }
        finally
        {
            CalendarSyncGate.Release();
        }
    }

    private static string CategoryColorForSeverity(string severity) => (severity ?? string.Empty).ToLowerInvariant() switch
    {
        "error" or "danger" => "#dc3545",
        "warning" => "#f57c00",
        "success" => "#2e7d32",
        _ => "#1a73e8"
    };

    /// <summary>
    /// Computes current alerts and inserts only those not already in the user's inbox.
    /// Called when the bell/inbox loads so operational warnings appear in the personal inbox.
    /// </summary>
    public async Task<int> RefreshAlertsAsync(string recipientUserId)
    {
        if (string.IsNullOrWhiteSpace(recipientUserId)) return 0;

        var inserted = 0;
        try
        {
            // One row per (kind, resource) for this user, regardless of age or completion state.
            // A concluded alert stays quiet until the user reopens it; no 24h resurrection.
            var existing = await _notifications.GetForUserAsync(recipientUserId, 500);
            var knownKeys = new HashSet<string>(existing.Select(n =>
                AlertKey(n.Kind, n.ResourceType, n.ResourceId)), StringComparer.Ordinal);

            var alerts = await GetAlertsAsync();
            foreach (var alert in alerts)
            {
                try
                {
                    if (!knownKeys.Add(AlertKey(alert.Kind, alert.ResourceType, alert.ResourceId)))
                        continue;

                    var id = await NotifyAsync(new CreateNotificationVM
                    {
                        RecipientUserId = recipientUserId,
                        Kind = alert.Kind,
                        Title = alert.Title,
                        Body = alert.Body,
                        Link = alert.Link,
                        Severity = alert.Severity,
                        SuggestedAction = alert.SuggestedAction,
                        ResourceType = alert.ResourceType,
                        ResourceId = alert.ResourceId
                    });
                    if (id > 0) inserted++;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to persist alert '{Kind}'", alert.Kind);
                }
            }

            await SyncAlertsToCalendarAsync(alerts);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Alert refresh failed");
        }
        return inserted;
    }

    /// <summary>
    /// Called once when the API starts so a fresh Production/Dev database gets its alerts
    /// immediately, without waiting for somebody to open the bell. Idempotent: existing
    /// notifications (pending or concluded) are never duplicated.
    /// </summary>
    public async Task<int> SeedAlertsForAllUsersAsync()
    {
        var inserted = 0;
        try
        {
            foreach (var userId in await _notifications.GetRecipientUserIdsAsync())
            {
                try
                {
                    inserted += await RefreshAlertsAsync(userId);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Alert seeding failed for user {UserId}", userId);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Alert seeding failed");
        }
        return inserted;
    }
}
