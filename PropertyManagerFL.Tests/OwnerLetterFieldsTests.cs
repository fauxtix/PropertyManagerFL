using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using PropertyManagerFL.UI.Pages.LetterTemplates;

namespace PropertyManagerFL.Tests;

/// <summary>
/// O Proprietário (senhorio único) é o remetente das cartas: o bloco começa com
/// NomeSenhorio + MoradaSenhorio + CodigoPostalSenhorio nos 4 idiomas, e o catálogo
/// de campos de mesclagem tem de acompanhar os wrappers/templates.
/// </summary>
public class OwnerLetterFieldsTests
{
    private static readonly string[] Languages = ["Portugues", "Ingles", "Espanhol", "Frances"];

    private static readonly string[] LetterFamilies =
    [
        "CartaAtualizacaoRendas",
        "CartaAtualizacaoRendasManual",
        "AvisoRendasEmAtraso",
        "RevogacaoContrato"
    ];

    [Theory]
    [InlineData("CartaAtualizacaoRendas")]
    [InlineData("CartaAtualizacaoRendasManual")]
    [InlineData("AvisoRendasEmAtraso")]
    [InlineData("RevogacaoContrato")]
    public void Catalog_letter_templates_include_sender_postal_code(string templateName)
    {
        var codes = MergeFieldCatalog.GetFieldsForTemplate(templateName)
            .Select(field => field.Code)
            .ToList();

        Assert.Contains("NomeSenhorio", codes);
        Assert.Contains("MoradaSenhorio", codes);
        Assert.Contains("CodigoPostalSenhorio", codes);
    }

    [Fact]
    public void Catalog_automatic_rent_update_includes_publication_year()
    {
        var codes = MergeFieldCatalog.GetFieldsForTemplate("CartaAtualizacaoRendas")
            .Select(field => field.Code)
            .ToList();

        Assert.Contains("AnoPublicacao", codes);
    }

    [Fact]
    public void Catalog_all_fields_include_new_sender_and_year_fields()
    {
        Assert.Contains(MergeFieldCatalog.AllFields, field => field.Code == "CodigoPostalSenhorio");
        Assert.Contains(MergeFieldCatalog.AllFields, field => field.Code == "AnoPublicacao");
    }

    [Fact]
    public void Letter_templates_contain_postal_code_merge_field_in_every_language()
    {
        var root = FindTemplatesRoot();
        Assert.NotNull(root);

        foreach (var family in LetterFamilies)
        {
            foreach (var language in Languages)
            {
                var path = Path.Combine(root!, $"{family}_{language}.dotx");
                Assert.True(File.Exists(path), $"Template not found: {path}");

                var xml = ReadDocumentXml(path);

                Assert.Matches(@"MERGEFIELD\s+NomeSenhorio\b", xml);
                Assert.Matches(@"MERGEFIELD\s+MoradaSenhorio\b", xml);
                Assert.Matches(@"MERGEFIELD\s+CodigoPostalSenhorio\b", xml);
            }
        }
    }

    [Fact]
    public void Runtime_document_assets_are_preserved()
    {
        var root = FindTemplatesRoot();
        Assert.NotNull(root);

        Assert.Equal(20, Directory.GetFiles(root!, "*.dotx").Length);
        Assert.Equal(2, Directory.GetFiles(root!, "*.docx").Length);
    }

    private static string ReadDocumentXml(string path)
    {
        using var archive = ZipFile.OpenRead(path);
        var entry = archive.GetEntry("word/document.xml");
        Assert.NotNull(entry);

        using var reader = new StreamReader(entry!.Open(), Encoding.UTF8);
        return reader.ReadToEnd();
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
