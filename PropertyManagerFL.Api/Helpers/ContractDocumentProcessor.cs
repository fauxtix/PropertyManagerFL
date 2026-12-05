using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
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
    private static readonly XNamespace W = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";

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
    /// the field as plain text or malformed field instructions, and Word/DocIO
    /// may split a placeholder across several runs, so mail merge alone does not
    /// replace them. This runs before the PDF is generated.
    /// </summary>
    public static int ReplaceUnresolvedPlaceholders(
        string docxPath,
        IReadOnlyList<string>? fields,
        IReadOnlyList<string>? values)
    {
        if (string.IsNullOrWhiteSpace(docxPath) || !HasReplaceableFields(fields, values))
        {
            return 0;
        }

        using var stream = new FileStream(docxPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        return ReplaceUnresolvedPlaceholders(stream, fields, values);
    }

    /// <summary>
    /// Stream overload used by the letter/contract preview, so the preview and
    /// the generated document show the same merge-field content.
    /// </summary>
    public static int ReplaceUnresolvedPlaceholders(
        Stream docxStream,
        IReadOnlyList<string>? fields,
        IReadOnlyList<string>? values)
    {
        if (docxStream is null || !docxStream.CanRead || !docxStream.CanWrite ||
            !HasReplaceableFields(fields, values))
        {
            return 0;
        }

        using var archive = new ZipArchive(docxStream, ZipArchiveMode.Update, leaveOpen: true);
        var replaced = 0;

        foreach (var entry in archive.Entries.Where(IsDocumentPart).ToList())
        {
            string xml;
            using (var readStream = entry.Open())
            using (var reader = new StreamReader(readStream, Encoding.UTF8, true, 1024, leaveOpen: true))
            {
                xml = reader.ReadToEnd();
            }

            var (updatedXml, count) = ReplaceInPart(xml, fields!, values!);
            if (count == 0)
            {
                continue;
            }

            replaced += count;
            using var writeStream = entry.Open();
            writeStream.SetLength(0);
            using var writer = new StreamWriter(writeStream, new UTF8Encoding(false));
            writer.Write(updatedXml);
        }

        return replaced;
    }

    private static bool HasReplaceableFields(
        IReadOnlyList<string>? fields,
        IReadOnlyList<string>? values)
        => fields is { Count: > 0 } &&
           values is { Count: > 0 } &&
           fields.Any(field => !string.IsNullOrWhiteSpace(field));

    /// <summary>
    /// Replaces <c>«Field»</c> inside text nodes, even when Word split the
    /// placeholder across runs or stored it in a malformed field instruction.
    /// </summary>
    private static (string Xml, int Count) ReplaceInPart(
        string xml,
        IReadOnlyList<string> fields,
        IReadOnlyList<string> values)
    {
        XDocument document;
        try
        {
            document = XDocument.Parse(xml, LoadOptions.PreserveWhitespace);
        }
        catch (XmlException)
        {
            return (xml, 0);
        }

        var replaced = 0;
        var fieldCount = Math.Min(fields.Count, values.Count);

        foreach (var paragraph in document.Descendants(W + "p").ToList())
        {
            for (var index = 0; index < fieldCount; index++)
            {
                var field = fields[index];
                if (string.IsNullOrWhiteSpace(field))
                {
                    continue;
                }

                var placeholder = $"«{field}»";
                var value = values[index] ?? string.Empty;
                if (string.Equals(value, placeholder, StringComparison.Ordinal))
                {
                    continue;
                }

                while (ReplaceFirstOccurrence(paragraph, placeholder, value))
                {
                    replaced++;
                }
            }
        }

        return replaced == 0 ? (xml, 0) : (Serialize(document), replaced);
    }

    private static bool ReplaceFirstOccurrence(XElement paragraph, string placeholder, string value)
    {
        var textNodes = paragraph.Descendants()
            .Where(node => node.Name == W + "t" || node.Name == W + "instrText")
            .ToList();
        if (textNodes.Count == 0)
        {
            return false;
        }

        var texts = textNodes.Select(node => node.Value).ToArray();
        var combined = string.Concat(texts);
        var start = combined.IndexOf(placeholder, StringComparison.Ordinal);
        if (start < 0)
        {
            return false;
        }

        var starts = new int[textNodes.Count];
        var position = 0;
        for (var index = 0; index < textNodes.Count; index++)
        {
            starts[index] = position;
            position += texts[index].Length;
        }

        var end = start + placeholder.Length;
        var first = FindNode(starts, texts, start);
        var last = FindNode(starts, texts, end - 1);
        if (first < 0 || last < 0)
        {
            return false;
        }

        var prefix = texts[first][..(start - starts[first])];
        var suffix = texts[last][(end - starts[last])..];

        if (first == last)
        {
            SetText(textNodes[first], prefix + value + suffix);
        }
        else
        {
            SetText(textNodes[first], prefix + value);
            for (var index = first + 1; index < last; index++)
            {
                SetText(textNodes[index], string.Empty);
            }

            SetText(textNodes[last], suffix);
        }

        return true;
    }

    private static int FindNode(int[] starts, string[] texts, int position)
    {
        for (var index = 0; index < texts.Length; index++)
        {
            if (texts[index].Length > 0 &&
                position >= starts[index] &&
                position < starts[index] + texts[index].Length)
            {
                return index;
            }
        }

        return -1;
    }

    private static void SetText(XElement node, string text)
    {
        if (node.Name == W + "instrText")
        {
            // A leftover field instruction is promoted to normal text so the
            // value becomes visible instead of remaining a field code.
            node.Name = W + "t";
        }

        node.Value = text;
        if (text.Length > 0 && (char.IsWhiteSpace(text[0]) || char.IsWhiteSpace(text[^1])))
        {
            node.SetAttributeValue(XNamespace.Xml + "space", "preserve");
        }
    }

    private static string Serialize(XDocument document)
    {
        using var stream = new MemoryStream();
        var settings = new XmlWriterSettings
        {
            Encoding = new UTF8Encoding(false),
            Indent = false,
            OmitXmlDeclaration = false
        };

        using (var writer = XmlWriter.Create(stream, settings))
        {
            document.Save(writer);
        }

        return Encoding.UTF8.GetString(stream.ToArray());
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
