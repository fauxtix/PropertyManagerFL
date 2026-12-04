using System.IO.Compression;
using System.Text;
using PropertyManagerFL.Api.Helpers;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;

namespace PropertyManagerFL.Tests;

public class ContractGuarantorBlockTests
{
    private static readonly string[] TemplateFiles =
    [
        "ContratoArrendamento_Portugues.dotx",
        "ContratoArrendamento_Ingles.dotx",
        "ContratoArrendamento_Espanhol.dotx",
        "ContratoArrendamento_Frances.dotx"
    ];

    private static readonly string[] GuarantorMarkers =
    [
        "NomeOutorgante_3",
        "Terceiro Outorgante",
        "Tercera Parte",
        "Troisième Partie",
        "Third Party",
        "El Tercer Otorgante",
        "Le Troisième Signataire",
        "The Third Party",
        "O fiador declara",
        "El fiador declara",
        "Le garant déclare",
        "The guarantor declares",
        "O TERCEIRO OUTORGANTE",
        "EL TERCER OTORGANTE",
        "LE TROISIÈME SIGNATAIRE",
        "THE THIRD PARTY",
        "Article 6 (Garantie)",
        "com fiador",
        "con fiador",
        "avec un garant",
        "with a guarantor"
    ];

    [Fact]
    public void RemoveGuarantorContent_RemovesAllGuarantorAreasInEveryTemplate()
    {
        var templatesRoot = FindTemplatesRoot();
        Assert.NotNull(templatesRoot);

        foreach (var fileName in TemplateFiles)
        {
            var path = Path.Combine(templatesRoot!, fileName);
            Assert.True(File.Exists(path), $"Template not found: {path}");

            using var document = new WordDocument(path, FormatType.Dotx);
            var before = AllText(document);
            Assert.Contains("NomeOutorgante_3", before, StringComparison.OrdinalIgnoreCase);

            ContractDocumentProcessor.RemoveGuarantorContent(document);

            var after = AllText(document);
            foreach (var marker in GuarantorMarkers)
            {
                Assert.DoesNotContain(marker, after, StringComparison.OrdinalIgnoreCase);
            }

            Assert.Contains("ValorRenda", after, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public void ReplaceUnresolvedPlaceholders_ReplacesPlainTextPlaceholder()
    {
        var path = Path.Combine(Path.GetTempPath(), $"guarantor-{Guid.NewGuid():N}.docx");
        try
        {
            using (var archive = ZipFile.Open(path, ZipArchiveMode.Create))
            {
                var entry = archive.CreateEntry("word/document.xml");
                using var stream = entry.Open();
                using var writer = new StreamWriter(stream, new UTF8Encoding(false));
                writer.Write(
                    "<w:document xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\">" +
                    "<w:body><w:p><w:r><w:t>NIF: «NIF_Outorgante_3»</w:t></w:r></w:p></w:body></w:document>");
            }

            var replaced = ContractDocumentProcessor.ReplaceUnresolvedPlaceholders(
                path,
                ["NIF_Outorgante_3"],
                ["123456789"]);

            Assert.Equal(1, replaced);

            using var readArchive = ZipFile.OpenRead(path);
            using var readStream = readArchive.GetEntry("word/document.xml")!.Open();
            using var reader = new StreamReader(readStream, Encoding.UTF8);
            var xml = reader.ReadToEnd();

            Assert.Contains("123456789", xml);
            Assert.DoesNotContain("«NIF_Outorgante_3»", xml);
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }

    [Fact]
    public void ReplaceUnresolvedPlaceholders_ReplacesNifInEveryTemplate()
    {
        var templatesRoot = FindTemplatesRoot();
        Assert.NotNull(templatesRoot);

        foreach (var fileName in TemplateFiles)
        {
            var source = Path.Combine(templatesRoot!, fileName);
            var temp = Path.Combine(Path.GetTempPath(), $"nif-{Guid.NewGuid():N}.docx");

            try
            {
                File.Copy(source, temp, overwrite: true);

                var replaced = ContractDocumentProcessor.ReplaceUnresolvedPlaceholders(
                    temp,
                    ["NIF_Outorgante_3"],
                    ["213260891"]);

                Assert.Equal(1, replaced);

                using var archive = ZipFile.OpenRead(temp);
                using var stream = archive.GetEntry("word/document.xml")!.Open();
                using var reader = new StreamReader(stream, Encoding.UTF8);
                var xml = reader.ReadToEnd();

                Assert.Contains("213260891", xml);
                Assert.DoesNotContain("«NIF_Outorgante_3»", xml);
            }
            finally
            {
                if (File.Exists(temp))
                {
                    File.Delete(temp);
                }
            }
        }
    }

    private static string AllText(WordDocument document)
        => string.Join("\n", EnumerateParagraphs(document).Select(paragraph => paragraph.Text));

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
            }
            else if (item is WTable table)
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

    private static string? FindTemplatesRoot()
    {
        var roots = new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory };

        foreach (var root in roots)
        {
            var directory = new DirectoryInfo(root);
            for (var depth = 0; directory is not null && depth < 8; depth++)
            {
                var candidate = Path.Combine(directory.FullName, "PropertyManagerFL.Api", "Reports", "Docs");
                if (Directory.Exists(candidate))
                {
                    return candidate;
                }

                directory = directory.Parent;
            }
        }

        return null;
    }
}
