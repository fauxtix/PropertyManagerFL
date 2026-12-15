using System.Globalization;
using Syncfusion.Drawing;
using PropertyManagerFL.Application.Formatting;
using PropertyManagerFL.Application.ViewModels.Arrendamentos;
using PropertyManagerFL.Application.ViewModels.Disputas;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocIORenderer;
using Syncfusion.Pdf;

namespace PropertyManagerFL.Api.Helpers;

/// <summary>
/// Builds the complete litigation dossier PDF (identification, actions, events, attached
/// documents and lease letters) using the same DocIO + DocIORenderer stack as the
/// contract/letter documents. Fixed labels follow the requested UI culture (pt/en/es/fr,
/// falling back to pt-PT) and dates/numbers use that culture.
/// </summary>
public static class LitigationDossierPdfBuilder
{
    private const float PageMargin = 45f;
    private const float UsableWidth = 505f;
    private const string FontName = "Arial";

    private static readonly Color HeaderShading = Color.FromArgb(236, 239, 244);
    private static readonly Color HeaderTextColor = Color.FromArgb(25, 35, 55);
    private static readonly Color MutedTextColor = Color.FromArgb(95, 105, 120);
    private static readonly Color BorderColor = Color.FromArgb(185, 190, 198);
    private static readonly Color LabelShading = Color.FromArgb(247, 248, 250);

    /// <summary>
    /// UI culture names supported by the dossier labels.
    /// </summary>
    public static readonly IReadOnlyList<string> SupportedLanguages = new[] { "pt", "en", "es", "fr" };

    /// <summary>
    /// Returns the fixed labels (key → text) for a culture. Unknown cultures fall back to Portuguese.
    /// </summary>
    public static IReadOnlyDictionary<string, string> GetLabels(string? cultureName)
    {
        var language = DocumentCulture.GetCultureInfo(cultureName).TwoLetterISOLanguageName;
        return LabelSets.TryGetValue(language, out var labels) ? labels : LabelSets["pt"];
    }

    /// <summary>
    /// Generates the dossier PDF as a byte array.
    /// </summary>
    public static byte[] Build(
        DisputaVM dossier,
        IEnumerable<DisputaPassoVM>? passos,
        IEnumerable<DisputaAcaoVM>? acoes,
        IEnumerable<DisputaDocumentoVM>? documentos,
        ArrendamentoVM? lease,
        string? cultureName)
    {
        ArgumentNullException.ThrowIfNull(dossier);

        var culture = DocumentCulture.GetCultureInfo(cultureName);
        var labels = GetLabels(culture.Name);
        var now = DateTime.Now;

        var steps = (passos ?? Enumerable.Empty<DisputaPassoVM>())
            .OrderBy(p => p.Data)
            .ThenBy(p => p.Id)
            .ToList();
        var actions = (acoes ?? Enumerable.Empty<DisputaAcaoVM>()).ToList();
        var documents = (documentos ?? Enumerable.Empty<DisputaDocumentoVM>()).ToList();

        using var document = new WordDocument();
        document.EnsureMinimal();
        var section = document.Sections[0];
        ConfigurePage(section, labels, culture, now);

        AddTitle(section, dossier, labels, culture, now);
        AddIdentification(section, dossier, lease, labels, culture);

        AddHeading(section, labels["actions"]);
        if (actions.Count == 0)
        {
            AddMutedParagraph(section, labels["noActions"]);
        }
        else
        {
            AddActionsTable(section, actions, labels, culture);
        }

        AddHeading(section, labels["events"]);
        if (steps.Count == 0)
        {
            AddMutedParagraph(section, labels["noEvents"]);
        }
        else
        {
            AddEventsTable(section, steps, labels, culture);
        }

        AddHeading(section, labels["documents"]);
        if (documents.Count == 0)
        {
            AddMutedParagraph(section, labels["noDocuments"]);
        }
        else
        {
            AddDocumentsTable(section, documents, labels, culture);
        }

        AddHeading(section, labels["leaseLetters"]);
        AddLeaseLetters(section, lease, labels, culture);

        using DocIORenderer renderer = new();
        using PdfDocument pdfDocument = renderer.ConvertToPDF(document);
        using MemoryStream stream = new();
        pdfDocument.Save(stream);
        return stream.ToArray();
    }

    private static void ConfigurePage(IWSection section, IReadOnlyDictionary<string, string> labels, CultureInfo culture, DateTime now)
    {
        section.PageSetup.PageSize = PageSize.A4;
        section.PageSetup.Orientation = PageOrientation.Portrait;
        section.PageSetup.Margins.Top = PageMargin;
        section.PageSetup.Margins.Bottom = PageMargin + 10f;
        section.PageSetup.Margins.Left = PageMargin;
        section.PageSetup.Margins.Right = PageMargin;
        section.PageSetup.FooterDistance = 20f;

        var footer = section.HeadersFooters.Footer.AddParagraph();
        footer.ParagraphFormat.HorizontalAlignment = HorizontalAlignment.Center;

        var generated = string.Format(culture, labels["generatedOn"], now.ToString("g", culture));
        ApplyStyle(footer.AppendText($"{generated}   |   "), false, 8, MutedTextColor);

        var partsPage = labels["pageOf"].Split("{0}");
        ApplyStyle(footer.AppendText(partsPage[0]), false, 8, MutedTextColor);
        footer.AppendField("Page", FieldType.FieldPage);
        var rest = partsPage.Length > 1 ? partsPage[1] : string.Empty;
        var partsTotal = rest.Split("{1}");
        ApplyStyle(footer.AppendText(partsTotal[0]), false, 8, MutedTextColor);
        footer.AppendField("NumPages", FieldType.FieldNumPages);
        if (partsTotal.Length > 1)
        {
            ApplyStyle(footer.AppendText(partsTotal[1]), false, 8, MutedTextColor);
        }
    }

    private static void AddTitle(
        IWSection section,
        DisputaVM dossier,
        IReadOnlyDictionary<string, string> labels,
        CultureInfo culture,
        DateTime now)
    {
        var header = section.AddParagraph();
        header.ParagraphFormat.AfterSpacing = 2f;

        var title = string.IsNullOrWhiteSpace(dossier.Referencia)
            ? labels["title"]
            : $"{labels["title"]} — {dossier.Referencia}";
        ApplyStyle(header.AppendText(title), true, 16, HeaderTextColor);

        var subtitle = section.AddParagraph();
        subtitle.ParagraphFormat.AfterSpacing = 10f;
        var generated = string.Format(culture, labels["generatedOn"], now.ToString("g", culture));
        ApplyStyle(subtitle.AppendText(generated), false, 9, MutedTextColor);
    }

    private static void AddIdentification(
        IWSection section,
        DisputaVM dossier,
        ArrendamentoVM? lease,
        IReadOnlyDictionary<string, string> labels,
        CultureInfo culture)
    {
        AddHeading(section, labels["identification"]);

        var rows = new List<(string Label, string Value)>
        {
            (labels["reference"], Display(dossier.Referencia)),
            (labels["status"], EstadoText(dossier.Estado, labels)),
            (labels["category"], Display(dossier.CategoriaDescricao)),
            (labels["tenant"], Display(dossier.NomeInquilino)),
            (labels["propertyUnit"], PropertyUnitText(dossier)),
            (labels["lease"], LeaseText(dossier, lease, labels, culture)),
            (labels["startDate"], FormatDate(dossier.DataInicio, culture, "—")),
            (labels["closingDate"], FormatDate(dossier.DataResolucao, culture, "—")),
            (labels["outcome"], ResultadoText(dossier.Resultado, labels)),
            (labels["reason"], Display(dossier.Motivo))
        };

        if (!string.IsNullOrWhiteSpace(dossier.Notas))
        {
            rows.Add((labels["notes"], dossier.Notas!.Trim()));
        }

        if (!string.IsNullOrWhiteSpace(dossier.NotasFecho))
        {
            rows.Add((labels["closingNotes"], dossier.NotasFecho!.Trim()));
        }

        var table = (WTable)section.AddTable();
        table.ResetCells(rows.Count, 2);
        StyleTable(table);
        for (var i = 0; i < rows.Count; i++)
        {
            var row = table.Rows[i];
            SetCell(row.Cells[0], 145f, rows[i].Label, bold: true, background: LabelShading);
            SetCell(row.Cells[1], UsableWidth - 145f, rows[i].Value);
        }

        AddSpacer(section);
    }

    private static void AddActionsTable(
        IWSection section,
        IReadOnlyList<DisputaAcaoVM> actions,
        IReadOnlyDictionary<string, string> labels,
        CultureInfo culture)
    {
        float[] widths = { 230f, 75f, 95f, 105f };
        var table = CreateTable(section, actions.Count, widths,
            labels["description"], labels["dueDate"], labels["status"], labels["linkedEvent"]);

        for (var i = 0; i < actions.Count; i++)
        {
            var action = actions[i];
            var row = table.Rows[i + 1];
            var status = AcaoEstadoText(action.Estado, labels);
            if (action.EmAtraso)
            {
                status = $"{status} ({labels["overdue"]})";
            }

            SetCell(row.Cells[0], widths[0], action.Descricao);
            SetCell(row.Cells[1], widths[1], FormatDate(action.DataLimite, culture, "—"));
            SetCell(row.Cells[2], widths[2], status);
            SetCell(row.Cells[3], widths[3], Display(action.PassoDescricao));
        }

        AddSpacer(section);
    }

    private static void AddEventsTable(
        IWSection section,
        IReadOnlyList<DisputaPassoVM> steps,
        IReadOnlyDictionary<string, string> labels,
        CultureInfo culture)
    {
        float[] widths = { 65f, 90f, 255f, 95f };
        var table = CreateTable(section, steps.Count, widths,
            labels["date"], labels["type"], labels["description"], labels["annulment"]);

        for (var i = 0; i < steps.Count; i++)
        {
            var step = steps[i];
            var row = table.Rows[i + 1];
            var annulment = step.Anulado
                ? string.Format(culture, labels["annulled"], string.IsNullOrWhiteSpace(step.MotivoAnulacao)
                    ? "—"
                    : step.MotivoAnulacao!.Trim())
                : "—";

            SetCell(row.Cells[0], widths[0], FormatDate(step.Data, culture, "—"));
            SetCell(row.Cells[1], widths[1], PassoTipoText(step.Tipo, labels));
            SetCell(row.Cells[2], widths[2], step.Descricao);
            SetCell(row.Cells[3], widths[3], annulment);
        }

        AddSpacer(section);
    }

    private static void AddDocumentsTable(
        IWSection section,
        IReadOnlyList<DisputaDocumentoVM> documents,
        IReadOnlyDictionary<string, string> labels,
        CultureInfo culture)
    {
        float[] widths = { 170f, 195f, 65f, 75f };
        var table = CreateTable(section, documents.Count, widths,
            labels["docName"], labels["docDescription"], labels["docSize"], labels["docDate"]);

        for (var i = 0; i < documents.Count; i++)
        {
            var doc = documents[i];
            var row = table.Rows[i + 1];
            var sizeKb = (doc.Tamanho ?? 0) / 1024;
            var description = string.IsNullOrWhiteSpace(doc.Descricao) || doc.Descricao == doc.NomeFicheiro
                ? "—"
                : doc.Descricao!;

            SetCell(row.Cells[0], widths[0], doc.NomeFicheiro);
            SetCell(row.Cells[1], widths[1], description);
            SetCell(row.Cells[2], widths[2], $"{sizeKb.ToString("N0", culture)} KB");
            SetCell(row.Cells[3], widths[3], FormatDate(doc.DataCriacao, culture, "—"));
        }

        AddSpacer(section);
    }

    private static void AddLeaseLetters(
        IWSection section,
        ArrendamentoVM? lease,
        IReadOnlyDictionary<string, string> labels,
        CultureInfo culture)
    {
        if (lease is null)
        {
            AddMutedParagraph(section, labels["noLease"]);
            return;
        }

        var hasLetters = lease.EnvioCartaAtrasoRenda || lease.EnvioCartaRevogacao ||
                         lease.RespostaCartaAtrasoRenda || lease.RespostaCartaRevogacao;
        if (!hasLetters)
        {
            AddMutedParagraph(section, labels["noLetters"]);
            return;
        }

        var rows = new List<(string Label, string Value)>
        {
            (labels["lateLetter"], LetterStatusText(
                lease.EnvioCartaAtrasoRenda,
                lease.DataEnvioCartaAtrasoRenda,
                lease.RespostaCartaAtrasoRenda,
                lease.DataRespostaCartaAtrasoRenda,
                labels,
                culture)),
            (labels["revocationLetter"], LetterStatusText(
                lease.EnvioCartaRevogacao,
                lease.DataEnvioCartaRevogacao,
                lease.RespostaCartaRevogacao,
                lease.DataRespostaCartaRevogacao,
                labels,
                culture))
        };

        var table = (WTable)section.AddTable();
        table.ResetCells(rows.Count, 2);
        StyleTable(table);
        for (var i = 0; i < rows.Count; i++)
        {
            var row = table.Rows[i];
            SetCell(row.Cells[0], 190f, rows[i].Label, bold: true, background: LabelShading);
            SetCell(row.Cells[1], UsableWidth - 190f, rows[i].Value);
        }
    }

    private static string LetterStatusText(
        bool sent,
        DateTime sentDate,
        bool replied,
        DateTime replyDate,
        IReadOnlyDictionary<string, string> labels,
        CultureInfo culture)
    {
        if (!sent)
        {
            return labels["notSent"];
        }

        var text = $"{labels["sentOn"]} {FormatDate(sentDate, culture, "—")}";
        if (replied)
        {
            return $"{text} · {labels["replyOn"]} {FormatDate(replyDate, culture, "—")}";
        }

        return $"{text} · {labels["noReply"]}";
    }

    private static WTable CreateTable(
        IWSection section,
        int dataRowCount,
        float[] widths,
        params string[] headers)
    {
        var table = (WTable)section.AddTable();
        table.ResetCells(dataRowCount + 1, widths.Length);
        StyleTable(table);

        var headerRow = table.Rows[0];
        for (var c = 0; c < headers.Length; c++)
        {
            SetCell(headerRow.Cells[c], widths[c], headers[c], bold: true, background: HeaderShading, color: HeaderTextColor);
        }

        // Keep data cells at the same widths when rows are added by ResetCells.
        for (var r = 1; r <= dataRowCount; r++)
        {
            for (var c = 0; c < widths.Length; c++)
            {
                table.Rows[r].Cells[c].Width = widths[c];
            }
        }

        return table;
    }

    private static void StyleTable(WTable table)
    {
        table.TableFormat.Borders.BorderType = BorderStyle.Single;
        table.TableFormat.Borders.LineWidth = 0.5f;
        table.TableFormat.Borders.Color = BorderColor;
    }

    private static void SetCell(
        WTableCell cell,
        float width,
        string text,
        bool bold = false,
        Color? background = null,
        Color? color = null)
    {
        cell.Width = width;
        cell.CellFormat.Paddings.All = 4f;
        cell.CellFormat.VerticalAlignment = VerticalAlignment.Top;
        if (background.HasValue)
        {
            cell.CellFormat.BackColor = background.Value;
        }

        var paragraph = cell.Paragraphs.Count > 0
            ? cell.Paragraphs[0]
            : cell.AddParagraph();
        paragraph.ParagraphFormat.AfterSpacing = 0f;
        paragraph.ParagraphFormat.BeforeSpacing = 0f;
        var range = paragraph.AppendText(text ?? string.Empty);
        ApplyStyle(range, bold, 9, color ?? Color.Black);
    }

    private static void AddHeading(IWSection section, string text)
    {
        var heading = section.AddParagraph();
        heading.ParagraphFormat.BeforeSpacing = 10f;
        heading.ParagraphFormat.AfterSpacing = 4f;
        heading.ParagraphFormat.KeepFollow = true;
        ApplyStyle(heading.AppendText(text), true, 11, HeaderTextColor);
    }

    private static void AddMutedParagraph(IWSection section, string text)
    {
        var paragraph = section.AddParagraph();
        paragraph.ParagraphFormat.AfterSpacing = 4f;
        ApplyStyle(paragraph.AppendText(text), false, 9, MutedTextColor);
    }

    private static void AddSpacer(IWSection section)
    {
        var paragraph = section.AddParagraph();
        paragraph.ParagraphFormat.AfterSpacing = 2f;
        ApplyStyle(paragraph.AppendText(string.Empty), false, 4, Color.Black);
    }

    private static void ApplyStyle(IWTextRange range, bool bold, float fontSize, Color color)
    {
        range.CharacterFormat.FontName = FontName;
        range.CharacterFormat.FontSize = fontSize;
        range.CharacterFormat.Bold = bold;
        range.CharacterFormat.TextColor = color;
    }

    private static string Display(string? text) =>
        string.IsNullOrWhiteSpace(text) ? "—" : text.Trim();

    private static string FormatDate(DateTime? date, CultureInfo culture, string fallback) =>
        date is null || date.Value == default ? fallback : date.Value.ToString("d", culture);

    private static string PropertyUnitText(DisputaVM dossier)
    {
        var property = (dossier.ImovelDescricao ?? string.Empty).Trim();
        var unit = (dossier.FracaoDescricao ?? string.Empty).Trim();

        if (property.Length == 0 && unit.Length == 0) return "—";
        if (property.Length == 0) return unit;
        if (unit.Length == 0) return property;
        return $"{property} / {unit}";
    }

    private static string LeaseText(
        DisputaVM dossier,
        ArrendamentoVM? lease,
        IReadOnlyDictionary<string, string> labels,
        CultureInfo culture)
    {
        if (dossier.Id_Arrendamento is null or <= 0)
        {
            return labels["noLease"];
        }

        if (lease is null)
        {
            return $"#{dossier.Id_Arrendamento}";
        }

        var start = FormatDate(lease.Data_Inicio, culture, "—");
        var end = FormatDate(lease.Data_Fim, culture, "—");
        return $"#{dossier.Id_Arrendamento} ({start} – {end})";
    }

    private static string EstadoText(byte estado, IReadOnlyDictionary<string, string> labels) => estado switch
    {
        1 => labels["stateOpen"],
        2 => labels["stateNegotiation"],
        3 => labels["stateInProgress"],
        4 => labels["stateCourt"],
        5 => labels["stateResolved"],
        6 => labels["stateUnresolved"],
        _ => "—"
    };

    private static string AcaoEstadoText(byte estado, IReadOnlyDictionary<string, string> labels) => estado switch
    {
        1 => labels["statusPending"],
        2 => labels["statusCompleted"],
        _ => labels["statusCancelled"]
    };

    private static string PassoTipoText(byte tipo, IReadOnlyDictionary<string, string> labels) => tipo switch
    {
        1 => labels["typeNote"],
        2 => labels["typeCommunication"],
        3 => labels["typeCourt"],
        4 => labels["typePayment"],
        _ => labels["typeOther"]
    };

    private static string ResultadoText(byte? resultado, IReadOnlyDictionary<string, string> labels) => resultado switch
    {
        1 => labels["outcomeRemainsRented"],
        2 => labels["outcomeUnitAvailable"],
        _ => "—"
    };

    private static readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> LabelSets =
        new Dictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.OrdinalIgnoreCase)
        {
            ["pt"] = new Dictionary<string, string>
            {
                ["title"] = "DOSSIÊ DE LITÍGIO",
                ["generatedOn"] = "Gerado em {0}",
                ["pageOf"] = "Página {0} de {1}",
                ["identification"] = "Identificação",
                ["reference"] = "Referência",
                ["status"] = "Estado",
                ["category"] = "Categoria",
                ["tenant"] = "Inquilino",
                ["propertyUnit"] = "Imóvel / Fração",
                ["lease"] = "Arrendamento",
                ["startDate"] = "Data de início",
                ["closingDate"] = "Data de fecho",
                ["outcome"] = "Resultado",
                ["reason"] = "Motivo",
                ["notes"] = "Notas",
                ["closingNotes"] = "Notas de fecho",
                ["noLease"] = "Sem arrendamento associado",
                ["actions"] = "Ações",
                ["events"] = "Acontecimentos",
                ["documents"] = "Documentos anexados",
                ["leaseLetters"] = "Cartas do arrendamento",
                ["description"] = "Descrição",
                ["dueDate"] = "Data limite",
                ["linkedEvent"] = "Acontecimento associado",
                ["date"] = "Data",
                ["type"] = "Tipo",
                ["annulment"] = "Anulação",
                ["statusPending"] = "Pendente",
                ["statusCompleted"] = "Concluída",
                ["statusCancelled"] = "Cancelada",
                ["overdue"] = "em atraso",
                ["typeNote"] = "Nota",
                ["typeCommunication"] = "Comunicação",
                ["typeCourt"] = "Tribunal",
                ["typePayment"] = "Pagamento",
                ["typeOther"] = "Outro",
                ["annulled"] = "Anulado — {0}",
                ["docName"] = "Nome",
                ["docDescription"] = "Descrição",
                ["docSize"] = "Tamanho",
                ["docDate"] = "Data",
                ["lateLetter"] = "Carta de atraso no pagamento de renda",
                ["revocationLetter"] = "Carta de revogação do contrato",
                ["sentOn"] = "Enviada em",
                ["replyOn"] = "Resposta em",
                ["noReply"] = "Sem resposta registada",
                ["notSent"] = "Não enviada",
                ["noLetters"] = "Sem cartas de atraso de renda ou de revogação registadas neste arrendamento.",
                ["noActions"] = "Sem ações registadas.",
                ["noEvents"] = "Sem acontecimentos registados.",
                ["noDocuments"] = "Sem documentos anexados.",
                ["stateOpen"] = "Aberto",
                ["stateNegotiation"] = "Em negociação",
                ["stateInProgress"] = "Em tratamento",
                ["stateCourt"] = "Em fase judicial",
                ["stateResolved"] = "Resolvido",
                ["stateUnresolved"] = "Sem resolução",
                ["outcomeRemainsRented"] = "Situação mantém-se (alugada)",
                ["outcomeUnitAvailable"] = "Fração ficou livre"
            },
            ["en"] = new Dictionary<string, string>
            {
                ["title"] = "LITIGATION DOSSIER",
                ["generatedOn"] = "Generated on {0}",
                ["pageOf"] = "Page {0} of {1}",
                ["identification"] = "Identification",
                ["reference"] = "Reference",
                ["status"] = "Status",
                ["category"] = "Category",
                ["tenant"] = "Tenant",
                ["propertyUnit"] = "Property / Unit",
                ["lease"] = "Lease",
                ["startDate"] = "Start date",
                ["closingDate"] = "Closing date",
                ["outcome"] = "Outcome",
                ["reason"] = "Reason",
                ["notes"] = "Notes",
                ["closingNotes"] = "Closing notes",
                ["noLease"] = "No associated lease",
                ["actions"] = "Actions",
                ["events"] = "Events",
                ["documents"] = "Attached documents",
                ["leaseLetters"] = "Lease letters",
                ["description"] = "Description",
                ["dueDate"] = "Due date",
                ["linkedEvent"] = "Linked event",
                ["date"] = "Date",
                ["type"] = "Type",
                ["annulment"] = "Annulment",
                ["statusPending"] = "Pending",
                ["statusCompleted"] = "Completed",
                ["statusCancelled"] = "Cancelled",
                ["overdue"] = "overdue",
                ["typeNote"] = "Note",
                ["typeCommunication"] = "Communication",
                ["typeCourt"] = "Court",
                ["typePayment"] = "Payment",
                ["typeOther"] = "Other",
                ["annulled"] = "Annulled — {0}",
                ["docName"] = "Name",
                ["docDescription"] = "Description",
                ["docSize"] = "Size",
                ["docDate"] = "Date",
                ["lateLetter"] = "Late rent payment letter",
                ["revocationLetter"] = "Contract revocation letter",
                ["sentOn"] = "Sent on",
                ["replyOn"] = "Reply on",
                ["noReply"] = "No reply recorded",
                ["notSent"] = "Not sent",
                ["noLetters"] = "No overdue-rent or termination letters recorded for this lease.",
                ["noActions"] = "No actions recorded.",
                ["noEvents"] = "No events recorded.",
                ["noDocuments"] = "No attached documents.",
                ["stateOpen"] = "Open",
                ["stateNegotiation"] = "In negotiation",
                ["stateInProgress"] = "In progress",
                ["stateCourt"] = "In court",
                ["stateResolved"] = "Resolved",
                ["stateUnresolved"] = "Unresolved",
                ["outcomeRemainsRented"] = "Remains rented",
                ["outcomeUnitAvailable"] = "Unit became available"
            },
            ["es"] = new Dictionary<string, string>
            {
                ["title"] = "DOSSIER DE LITIGIO",
                ["generatedOn"] = "Generado el {0}",
                ["pageOf"] = "Página {0} de {1}",
                ["identification"] = "Identificación",
                ["reference"] = "Referencia",
                ["status"] = "Estado",
                ["category"] = "Categoría",
                ["tenant"] = "Inquilino",
                ["propertyUnit"] = "Propiedad / Fracción",
                ["lease"] = "Arrendamiento",
                ["startDate"] = "Fecha de inicio",
                ["closingDate"] = "Fecha de cierre",
                ["outcome"] = "Resultado",
                ["reason"] = "Motivo",
                ["notes"] = "Notas",
                ["closingNotes"] = "Notas de cierre",
                ["noLease"] = "Sin arrendamiento asociado",
                ["actions"] = "Acciones",
                ["events"] = "Acontecimientos",
                ["documents"] = "Documentos adjuntos",
                ["leaseLetters"] = "Cartas del arrendamiento",
                ["description"] = "Descripción",
                ["dueDate"] = "Fecha límite",
                ["linkedEvent"] = "Acontecimiento asociado",
                ["date"] = "Fecha",
                ["type"] = "Tipo",
                ["annulment"] = "Anulación",
                ["statusPending"] = "Pendiente",
                ["statusCompleted"] = "Completada",
                ["statusCancelled"] = "Cancelada",
                ["overdue"] = "en atraso",
                ["typeNote"] = "Nota",
                ["typeCommunication"] = "Comunicación",
                ["typeCourt"] = "Tribunal",
                ["typePayment"] = "Pago",
                ["typeOther"] = "Otro",
                ["annulled"] = "Anulado — {0}",
                ["docName"] = "Nombre",
                ["docDescription"] = "Descripción",
                ["docSize"] = "Tamaño",
                ["docDate"] = "Fecha",
                ["lateLetter"] = "Carta de demora en el pago del alquiler",
                ["revocationLetter"] = "Carta de revocación del contrato",
                ["sentOn"] = "Enviada el",
                ["replyOn"] = "Respuesta el",
                ["noReply"] = "Sin respuesta registrada",
                ["notSent"] = "No enviada",
                ["noLetters"] = "Sin cartas de rentas impagadas o de revocación registradas en este arrendamiento.",
                ["noActions"] = "Sin acciones registradas.",
                ["noEvents"] = "Sin acontecimientos registrados.",
                ["noDocuments"] = "Sin documentos adjuntos.",
                ["stateOpen"] = "Abierto",
                ["stateNegotiation"] = "En negociación",
                ["stateInProgress"] = "En tramitación",
                ["stateCourt"] = "En fase judicial",
                ["stateResolved"] = "Resuelto",
                ["stateUnresolved"] = "Sin resolución",
                ["outcomeRemainsRented"] = "Se mantiene alquilada",
                ["outcomeUnitAvailable"] = "La fracción quedó libre"
            },
            ["fr"] = new Dictionary<string, string>
            {
                ["title"] = "DOSSIER DE LITIGE",
                ["generatedOn"] = "Généré le {0}",
                ["pageOf"] = "Page {0} sur {1}",
                ["identification"] = "Identification",
                ["reference"] = "Référence",
                ["status"] = "Statut",
                ["category"] = "Catégorie",
                ["tenant"] = "Locataire",
                ["propertyUnit"] = "Propriété / Fraction",
                ["lease"] = "Bail",
                ["startDate"] = "Date de début",
                ["closingDate"] = "Date de clôture",
                ["outcome"] = "Résultat",
                ["reason"] = "Motif",
                ["notes"] = "Notes",
                ["closingNotes"] = "Notes de clôture",
                ["noLease"] = "Aucun bail associé",
                ["actions"] = "Actions",
                ["events"] = "Événements",
                ["documents"] = "Documents joints",
                ["leaseLetters"] = "Lettres du bail",
                ["description"] = "Description",
                ["dueDate"] = "Date limite",
                ["linkedEvent"] = "Événement lié",
                ["date"] = "Date",
                ["type"] = "Type",
                ["annulment"] = "Annulation",
                ["statusPending"] = "En attente",
                ["statusCompleted"] = "Terminée",
                ["statusCancelled"] = "Annulée",
                ["overdue"] = "en retard",
                ["typeNote"] = "Note",
                ["typeCommunication"] = "Communication",
                ["typeCourt"] = "Tribunal",
                ["typePayment"] = "Paiement",
                ["typeOther"] = "Autre",
                ["annulled"] = "Annulé — {0}",
                ["docName"] = "Nom",
                ["docDescription"] = "Description",
                ["docSize"] = "Taille",
                ["docDate"] = "Date",
                ["lateLetter"] = "Lettre de retard de paiement de loyer",
                ["revocationLetter"] = "Lettre de résiliation de contrat",
                ["sentOn"] = "Envoyée le",
                ["replyOn"] = "Réponse le",
                ["noReply"] = "Aucune réponse enregistrée",
                ["notSent"] = "Non envoyée",
                ["noLetters"] = "Aucune lettre de loyers impayés ou de résiliation enregistrée pour ce bail.",
                ["noActions"] = "Aucune action enregistrée.",
                ["noEvents"] = "Aucun événement enregistré.",
                ["noDocuments"] = "Aucun document joint.",
                ["stateOpen"] = "Ouvert",
                ["stateNegotiation"] = "En négociation",
                ["stateInProgress"] = "En traitement",
                ["stateCourt"] = "En phase judiciaire",
                ["stateResolved"] = "Résolu",
                ["stateUnresolved"] = "Sans résolution",
                ["outcomeRemainsRented"] = "Reste loué",
                ["outcomeUnitAvailable"] = "Le lot est devenu libre"
            }
        };
}
