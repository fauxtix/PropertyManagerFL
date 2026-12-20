using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using PropertyManagerFL.Api.Helpers;
using PropertyManagerFL.Application.Formatting;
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

    [Fact]
    public void ReplaceUnresolvedPlaceholders_ReplacesPlaceholderSplitAcrossRuns()
    {
        var path = TempDocxPath("split");
        try
        {
            WriteDocx(
                path,
                "<w:p><w:r><w:t xml:space=\"preserve\">('«</w:t></w:r>" +
                "<w:r><w:t>RendasEmAtraso</w:t></w:r>" +
                "<w:r><w:t xml:space=\"preserve\">»'), no total.</w:t></w:r></w:p>");

            var replaced = ContractDocumentProcessor.ReplaceUnresolvedPlaceholders(
                path,
                ["RendasEmAtraso"],
                ["Marco e Abril de 2026"]);

            Assert.Equal(1, replaced);

            var xml = ReadDocumentXml(path);
            Assert.DoesNotContain("«", xml);
            Assert.DoesNotContain("RendasEmAtraso", xml);
            var text = PlainText(xml);
            Assert.Contains("('Marco e Abril de 2026'), no total.", text);
        }
        finally
        {
            DeleteIfExists(path);
        }
    }

    [Fact]
    public void ReplaceUnresolvedPlaceholders_ReplacesPlaceholderInMalformedFieldInstruction()
    {
        var path = TempDocxPath("instr");
        try
        {
            WriteDocx(
                path,
                "<w:p><w:r><w:t xml:space=\"preserve\">Guilherme</w:t></w:r>" +
                "<w:r><w:instrText xml:space=\"preserve\">, tax identification No. «NIF_Outorgante_3», residing at </w:instrText></w:r>" +
                "<w:r><w:t>Rua F, 3</w:t></w:r></w:p>");

            var replaced = ContractDocumentProcessor.ReplaceUnresolvedPlaceholders(
                path,
                ["NIF_Outorgante_3"],
                ["900000003"]);

            Assert.Equal(1, replaced);

            var xml = ReadDocumentXml(path);
            Assert.DoesNotContain("instrText", xml);
            Assert.DoesNotContain("«", xml);
            var text = PlainText(xml);
            Assert.Contains("Guilherme, tax identification No. 900000003, residing at Rua F, 3", text);
        }
        finally
        {
            DeleteIfExists(path);
        }
    }

    [Fact]
    public void ReplaceUnresolvedPlaceholders_WorksOnStreamForPreview()
    {
        using var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            var entry = archive.CreateEntry("word/document.xml");
            using var writer = new StreamWriter(entry.Open(), new UTF8Encoding(false));
            writer.Write(
                "<w:document xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\">" +
                "<w:body><w:p><w:r><w:t>Prazo: «PrazoEmDias» dias</w:t></w:r></w:p></w:body></w:document>");
        }

        var replaced = ContractDocumentProcessor.ReplaceUnresolvedPlaceholders(
            stream,
            ["PrazoEmDias"],
            ["10"]);

        Assert.Equal(1, replaced);

        stream.Position = 0;
        using var readArchive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true);
        using var readStream = readArchive.GetEntry("word/document.xml")!.Open();
        using var reader = new StreamReader(readStream, Encoding.UTF8);
        var xml = reader.ReadToEnd();

        Assert.DoesNotContain("«", xml);
        Assert.Contains("Prazo: 10 dias", PlainText(xml));
    }

    [Theory]
    [InlineData("AvisoRendasEmAtraso_Portugues.dotx", "pt-PT")]
    [InlineData("AvisoRendasEmAtraso_Espanhol.dotx", "es-ES")]
    [InlineData("AvisoRendasEmAtraso_Frances.dotx", "fr-FR")]
    [InlineData("AvisoRendasEmAtraso_Ingles.dotx", "en-US")]
    public void ReplaceUnresolvedPlaceholders_ResolvesLateRentFieldsInEveryTemplate(
        string fileName,
        string cultureName)
    {
        var templatesRoot = FindTemplatesRoot();
        Assert.NotNull(templatesRoot);

        var culture = DocumentCulture.GetCultureInfo(cultureName);
        var valorExtenso = ValorPorExtenso.ToEuro(1300m, culture);
        var rendasEmAtraso = LetterText.FormatDueMonths(new DateTime(2026, 3, 1), 2, culture);
        var fields = LateRentSamples.Select(sample => sample.Field).ToArray();
        var values = LateRentSamples.Select(sample => sample.Value).ToArray();
        values[Array.IndexOf(fields, "ValorExtenso")] = valorExtenso;
        values[Array.IndexOf(fields, "RendasEmAtraso")] = rendasEmAtraso;

        var temp = TempDocxPath("aviso");
        try
        {
            File.Copy(Path.Combine(templatesRoot!, fileName), temp);

            var replaced = ContractDocumentProcessor.ReplaceUnresolvedPlaceholders(temp, fields, values);

            Assert.True(replaced > 0, $"{fileName}: nothing replaced");
            var xml = ReadDocumentXml(temp);
            Assert.DoesNotContain("«", xml);
            var text = PlainText(xml);
            Assert.Contains(rendasEmAtraso, text);
            Assert.Contains("1.300,00", text);
            Assert.Contains(valorExtenso, text);
        }
        finally
        {
            DeleteIfExists(temp);
        }
    }

    [Theory]
    [InlineData("ContratoArrendamento_Portugues.dotx", "pt-PT")]
    [InlineData("ContratoArrendamento_Espanhol.dotx", "es-ES")]
    [InlineData("ContratoArrendamento_Frances.dotx", "fr-FR")]
    [InlineData("ContratoArrendamento_Ingles.dotx", "en-US")]
    public void ReplaceUnresolvedPlaceholders_ResolvesRentInWordsInEveryLanguage(
        string fileName,
        string cultureName)
    {
        var templatesRoot = FindTemplatesRoot();
        Assert.NotNull(templatesRoot);

        var valorExtenso = ValorPorExtenso.ToEuro(650m, DocumentCulture.GetCultureInfo(cultureName));
        var temp = TempDocxPath("rent-words");
        try
        {
            File.Copy(Path.Combine(templatesRoot!, fileName), temp);

            var replaced = ContractDocumentProcessor.ReplaceUnresolvedPlaceholders(
                temp,
                ["ValorRendaExtenso"],
                [valorExtenso]);

            Assert.True(replaced >= 1, $"{fileName}: nothing replaced");
            var xml = ReadDocumentXml(temp);
            Assert.DoesNotContain("«ValorRendaExtenso»", xml);
            Assert.Contains(valorExtenso, PlainText(xml));
        }
        finally
        {
            DeleteIfExists(temp);
        }
    }

    [Theory]
    [InlineData("ContratoArrendamento_Portugues.dotx", "O SENHORIO")]
    [InlineData("ContratoArrendamento_Espanhol.dotx", "EL ARRENDADOR")]
    [InlineData("ContratoArrendamento_Frances.dotx", "LE BAILLEUR")]
    [InlineData("ContratoArrendamento_Ingles.dotx", "THE LANDLORD")]
    public void ContractLandlordSignatureLabel_DoesNotUseAWrappingIndent(string fileName, string label)
    {
        var templatesRoot = FindTemplatesRoot();
        Assert.NotNull(templatesRoot);

        var xml = ReadEntry(Path.Combine(templatesRoot!, fileName), "word/document.xml");
        var paragraph = FindParagraphContaining(xml, label);

        Assert.NotNull(paragraph);
        Assert.DoesNotContain("w:left=", paragraph);
        Assert.DoesNotContain("w:right=", paragraph);
    }

    [Theory]
    [InlineData("ContratoArrendamento_Portugues.dotx")]
    [InlineData("ContratoArrendamento_Espanhol.dotx")]
    [InlineData("ContratoArrendamento_Frances.dotx")]
    [InlineData("ContratoArrendamento_Ingles.dotx")]
    public void ContractTemplates_UseLocalEmissaoInsteadOfHardcodedMontijo(string fileName)
    {
        var templatesRoot = FindTemplatesRoot();
        Assert.NotNull(templatesRoot);

        var xml = ReadEntry(Path.Combine(templatesRoot!, fileName), "word/document.xml");

        Assert.DoesNotContain("Montijo", xml, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("«LocalEmissao»", xml);
    }

    [Theory]
    [InlineData("ContratoArrendamento_Portugues.dotx")]
    [InlineData("ContratoArrendamento_Espanhol.dotx")]
    [InlineData("ContratoArrendamento_Frances.dotx")]
    [InlineData("ContratoArrendamento_Ingles.dotx")]
    public void ReplaceUnresolvedPlaceholders_ResolvesLocalEmissaoInEveryContractTemplate(string fileName)
    {
        var templatesRoot = FindTemplatesRoot();
        Assert.NotNull(templatesRoot);

        var temp = TempDocxPath("local-emissao");
        try
        {
            File.Copy(Path.Combine(templatesRoot!, fileName), temp);

            var replaced = ContractDocumentProcessor.ReplaceUnresolvedPlaceholders(
                temp,
                ["LocalEmissao"],
                ["Lisboa"]);

            Assert.Equal(2, replaced);
            var xml = ReadDocumentXml(temp);
            Assert.DoesNotContain("«LocalEmissao»", xml);
            Assert.Contains("Lisboa", PlainText(xml));
        }
        finally
        {
            DeleteIfExists(temp);
        }
    }

    private static readonly (string Field, string Value)[] LateRentSamples =
    [
        ("LocalEmissao", "Lisboa"),
        ("DataEmissao", "1 de dezembro de 2026"),
        ("NomeSenhorio", "Joao Senhorio"),
        ("MoradaSenhorio", "Rua A, 1"),
        ("CodigoPostalSenhorio", "1000-001"),
        ("NomeInquilino", "Ana Inquilina"),
        ("MoradaInquilino", "Rua B, 2"),
        ("MontanteRendasEmAtraso", "1.300,00"),
        ("ValorExtenso", "mil e trezentos euros"),
        ("RendasEmAtraso", "Marco e Abril de 2026"),
        ("PrazoEmDias", "10")
    ];

    private static string TempDocxPath(string prefix)
        => Path.Combine(Path.GetTempPath(), $"{prefix}-{Guid.NewGuid():N}.docx");

    private static void DeleteIfExists(string path)
    {
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }

    private static void WriteDocx(string path, string bodyXml)
    {
        using var archive = ZipFile.Open(path, ZipArchiveMode.Create);
        var entry = archive.CreateEntry("word/document.xml");
        using var writer = new StreamWriter(entry.Open(), new UTF8Encoding(false));
        writer.Write(
            "<w:document xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\">" +
            "<w:body>" + bodyXml + "</w:body></w:document>");
    }

    private static string ReadDocumentXml(string path)
        => ReadEntry(path, "word/document.xml");

    private static string ReadEntry(string path, string entryName)
    {
        using var archive = ZipFile.OpenRead(path);
        using var stream = archive.GetEntry(entryName)!.Open();
        using var reader = new StreamReader(stream, Encoding.UTF8);
        return reader.ReadToEnd();
    }

    private static string PlainText(string xml)
        => Regex.Replace(Regex.Replace(xml, "<[^>]+>", string.Empty), "\\s+", " ").Trim();

    private static string? FindParagraphContaining(string xml, string text)
        => Regex.Matches(xml, "<w:p\\b.*?</w:p>", RegexOptions.Singleline)
            .Select(match => match.Value)
            .FirstOrDefault(paragraph => PlainText(paragraph).Contains(text, StringComparison.Ordinal));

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
