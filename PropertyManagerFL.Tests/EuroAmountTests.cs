using System.Globalization;
using System.IO.Compression;
using PropertyManagerFL.Api.Helpers;
using PropertyManagerFL.Application.Formatting;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocIORenderer;
using Syncfusion.Pdf;

namespace PropertyManagerFL.Tests;

public class EuroAmountTests
{
    [Theory]
    [InlineData("pt-PT")]
    [InlineData("en-US")]
    [InlineData("es-ES")]
    [InlineData("fr-FR")]
    public void Format_AlwaysUsesEuroSymbol(string cultureName)
    {
        var formatted = EuroAmount.Format(650m, cultureName);

        Assert.Contains("€", formatted);
        Assert.DoesNotContain("$", formatted);
    }

    [Fact]
    public void Format_UsesCultureSeparatorsButKeepsEuro()
    {
        Assert.Equal("650,00 €", EuroAmount.Format(650m, "pt-PT"));
        Assert.Equal("€650.00", EuroAmount.Format(650m, "en-US"));
        Assert.Contains("650,00", EuroAmount.Format(650m, "es-ES"));
        Assert.Contains("650,00", EuroAmount.Format(650m, "fr-FR"));
    }
}

public class CourtesyTranslationTests
{
    [Fact]
    public void Apply_DoesNotMarkPortugueseDocuments()
    {
        using var document = NewDocument();

        CourtesyTranslation.Apply(document, "pt-PT");

        Assert.IsNotType<TextWatermark>(document.Watermark);
        Assert.DoesNotContain("cortesia", FooterText(document), StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("en-US", "COURTESY TRANSLATION", "Portuguese version prevails")]
    [InlineData("es-ES", "TRADUCCIÓN DE CORTESÍA", "prevalece la versión portuguesa")]
    [InlineData("fr-FR", "TRADUCTION DE COURTOISIE", "la version portugaise prévaut")]
    public void Apply_MarksForeignDocumentsAsCourtesyTranslations(
        string cultureName,
        string watermark,
        string footer)
    {
        using var document = NewDocument();

        CourtesyTranslation.Apply(document, cultureName);

        var textWatermark = Assert.IsType<TextWatermark>(document.Watermark);
        Assert.Equal(watermark, textWatermark.Text);
        Assert.Contains(footer, FooterText(document), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Apply_IsIdempotentForTheFooter()
    {
        using var document = NewDocument();

        CourtesyTranslation.Apply(document, "en-US");
        CourtesyTranslation.Apply(document, "en-US");

        Assert.Equal(1, CountOccurrences(FooterText(document), "Portuguese version prevails"));
    }

    [Fact]
    public void Apply_PersistsWatermarkAndFooterInTheSavedDocument()
    {
        using var document = NewDocument();
        CourtesyTranslation.Apply(document, "en-US");

        using var stream = new MemoryStream();
        document.Save(stream, FormatType.Docx);
        stream.Position = 0;

        using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
        var header = ReadParts(archive, "word/header");
        var footer = ReadParts(archive, "word/footer");

        Assert.Contains("COURTESY TRANSLATION", header, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Portuguese version prevails", footer, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Apply_DocumentStillRendersToPdf()
    {
        using var document = NewDocument();
        CourtesyTranslation.Apply(document, "en-US");

        using var renderer = new DocIORenderer();
        using var pdf = renderer.ConvertToPDF(document);

        Assert.True(pdf.Pages.Count > 0);
    }

    private static WordDocument NewDocument()
    {
        var document = new WordDocument();
        document.EnsureMinimal();
        return document;
    }

    private static string FooterText(WordDocument document)
    {
        var section = document.Sections[0];
        var text = new List<string>();
        foreach (WParagraph paragraph in section.HeadersFooters.Footer.Paragraphs)
        {
            text.Add(paragraph.Text);
        }

        return string.Join(" ", text);
    }

    private static int CountOccurrences(string text, string value)
    {
        var count = 0;
        var index = 0;
        while ((index = text.IndexOf(value, index, StringComparison.OrdinalIgnoreCase)) >= 0)
        {
            count++;
            index += value.Length;
        }

        return count;
    }

    private static string ReadParts(ZipArchive archive, string prefix)
    {
        var text = new List<string>();
        foreach (var entry in archive.Entries)
        {
            if (!entry.FullName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ||
                !entry.FullName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            using var reader = new StreamReader(entry.Open());
            text.Add(reader.ReadToEnd());
        }

        return string.Join("\n", text);
    }
}
