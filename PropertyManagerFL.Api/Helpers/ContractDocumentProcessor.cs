using System.IO.Compression;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;

namespace PropertyManagerFL.Api.Helpers;

/// <summary>
/// Prepares contract documents in memory before they are saved as DOCX/PDF.
/// The guarantor (third party) is optional: when the lease has no guarantor, every
/// block that mentions the guarantor is removed. The method works on the loaded
/// WordDocument, so the .dotx templates stay unchanged.
/// </summary>
public static class ContractDocumentProcessor
{
    private static readonly string[] GuarantorHeadings =
    [
        "Terceiro Outorgante",
        "Tercera Parte",
        "Troisième Partie",
        "Third Party"
    ];

    private static readonly string[] GuarantorClauses =
    [
        "O Terceiro Outorgante",
        "El Tercer Otorgante",
        "Le Troisième Signataire",
        "The Third Party,"
    ];

    private static readonly string[] GuarantorDeclarations =
    [
        "O fiador declara",
        "El fiador declara",
        "Le garant déclare",
        "The guarantor declares"
    ];

    private static readonly string[] GuarantorSignatures =
    [
        "O TERCEIRO OUTORGANTE",
        "EL TERCER OTORGANTE",
        "LE TROISIÈME SIGNATAIRE",
        "THE THIRD PARTY"
    ];

    private static readonly string[] GuarantorPreamblePhrases =
    [
        ", com fiador",
        ", con fiador",
        ", avec un garant",
        ", with a guarantor"
    ];

    /// <summary>
    /// Removes the heading, identification, preamble reference, clause, declaration
    /// and signature of the guarantor from a contract document.
    /// </summary>
    public static void RemoveGuarantorContent(WordDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);

        var paragraphs = EnumerateParagraphs(document).ToList();
        var toRemove = new HashSet<WParagraph>();

        for (var index = 0; index < paragraphs.Count; index++)
        {
            var paragraph = paragraphs[index];
            var text = Normalize(paragraph.Text);

            if (HasField(paragraph, "NomeOutorgante_3"))
            {
                toRemove.Add(paragraph);

                if (index > 0)
                {
                    var previous = paragraphs[index - 1];
                    if (ReferenceEquals(previous.OwnerTextBody, paragraph.OwnerTextBody) &&
                        IsGuarantorHeading(previous.Text))
                    {
                        toRemove.Add(previous);
                    }
                }
            }

            if (IsGuarantorClause(text) ||
                IsGuarantorDeclaration(text) ||
                IsGuarantorSignature(text) ||
                IsFrenchGuaranteeHeading(text))
            {
                toRemove.Add(paragraph);
            }
        }

        foreach (var paragraph in toRemove)
        {
            paragraph.OwnerTextBody.ChildEntities.Remove(paragraph);
        }

        // The preamble is inline text, not a separate paragraph. DocIO replaces
        // the phrase across runs and leaves the rest of the sentence untouched.
        foreach (var phrase in GuarantorPreamblePhrases)
        {
            document.Replace(phrase, string.Empty, false, false);
        }
    }

    /// <summary>
    /// Replaces any remaining literal merge placeholders (for example
    /// <c>«NIF_Outorgante_3»</c>) in the generated DOCX. Some templates contain
    /// the field as plain text/malformed field instructions, so mail merge alone
    /// does not replace them. This runs before the PDF is generated.
    /// </summary>
    public static int ReplaceUnresolvedPlaceholders(
        string docxPath,
        IReadOnlyList<string>? fields,
        IReadOnlyList<string>? values)
    {
        if (string.IsNullOrWhiteSpace(docxPath) ||
            fields is null || values is null || fields.Count == 0)
        {
            return 0;
        }

        var replaced = 0;
        using var archive = ZipFile.Open(docxPath, ZipArchiveMode.Update);

        foreach (var entry in archive.Entries.Where(IsDocumentPart).ToList())
        {
            string xml;
            using (var readStream = entry.Open())
            using (var reader = new StreamReader(readStream, Encoding.UTF8, true, 1024, leaveOpen: true))
            {
                xml = reader.ReadToEnd();
            }

            var changed = false;
            var count = Math.Min(fields.Count, values.Count);
            for (var index = 0; index < count; index++)
            {
                var field = fields[index];
                if (string.IsNullOrWhiteSpace(field))
                {
                    continue;
                }

                var placeholder = $"«{field}»";
                if (!xml.Contains(placeholder, StringComparison.Ordinal))
                {
                    continue;
                }

                var value = SecurityElement.Escape(values[index] ?? string.Empty) ?? string.Empty;
                xml = xml.Replace(placeholder, value, StringComparison.Ordinal);
                changed = true;
                replaced++;
            }

            if (!changed)
            {
                continue;
            }

            using var writeStream = entry.Open();
            writeStream.SetLength(0);
            using var writer = new StreamWriter(writeStream, new UTF8Encoding(false));
            writer.Write(xml);
        }

        return replaced;
    }

    private static IEnumerable<WParagraph> EnumerateParagraphs(WordDocument document)
    {
        foreach (IWSection section in document.Sections)
        {
            foreach (var paragraph in EnumerateTextBody(section.Body))
            {
                yield return paragraph;
            }
        }
    }

    private static IEnumerable<WParagraph> EnumerateTextBody(WTextBody textBody)
    {
        foreach (var item in textBody.ChildEntities)
        {
            if (item is WParagraph paragraph)
            {
                yield return paragraph;
                continue;
            }

            if (item is WTable table)
            {
                foreach (WTableRow row in table.Rows)
                {
                    foreach (WTableCell cell in row.Cells)
                    {
                        foreach (var cellParagraph in EnumerateTextBody(cell))
                        {
                            yield return cellParagraph;
                        }
                    }
                }
            }
        }
    }

    private static bool HasField(WParagraph paragraph, string fieldName)
        => paragraph.ChildEntities
            .OfType<WField>()
            .Any(field => (field.FieldCode ?? string.Empty)
                .Contains(fieldName, StringComparison.OrdinalIgnoreCase));

    private static bool IsGuarantorHeading(string? text)
        => GuarantorHeadings.Any(heading =>
            string.Equals(Normalize(text), heading, StringComparison.OrdinalIgnoreCase));

    private static bool IsGuarantorClause(string text)
        => GuarantorClauses.Any(clause =>
            text.StartsWith(clause, StringComparison.OrdinalIgnoreCase));

    private static bool IsGuarantorDeclaration(string text)
        => GuarantorDeclarations.Any(declaration =>
            text.StartsWith(declaration, StringComparison.OrdinalIgnoreCase));

    private static bool IsGuarantorSignature(string text)
        => GuarantorSignatures.Any(signature =>
            string.Equals(text, signature, StringComparison.OrdinalIgnoreCase));

    private static bool IsFrenchGuaranteeHeading(string text)
        => string.Equals(text, "Article 6 (Garantie)", StringComparison.OrdinalIgnoreCase);

    private static string Normalize(string? text)
        => Regex.Replace(text ?? string.Empty, @"\s+", " ").Trim();

    private static bool IsDocumentPart(ZipArchiveEntry entry)
        => entry.FullName.Equals("word/document.xml", StringComparison.OrdinalIgnoreCase) ||
           (entry.FullName.StartsWith("word/header", StringComparison.OrdinalIgnoreCase) &&
            entry.FullName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase)) ||
           (entry.FullName.StartsWith("word/footer", StringComparison.OrdinalIgnoreCase) &&
            entry.FullName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase));
}
