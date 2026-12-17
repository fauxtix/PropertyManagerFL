using System.Text.RegularExpressions;
using Markdig;
using Markdig.Extensions.AutoIdentifiers;

namespace PropertyManagerFL.Tests;

public class OperationalGuideDocumentTests
{
    [Fact]
    public void OperationsGuide_ExistsAndCoversTheNonObviousFlows()
    {
        var path = FindOperationsGuide();
        Assert.NotNull(path);

        var markdown = File.ReadAllText(path!);

        Assert.Contains("O mês de rendas", markdown);
        Assert.Contains("pagou só parte", markdown, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("não pagou", markdown, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Marcar renda como não paga", markdown, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Acertar", markdown);
        Assert.Contains("Concluir", markdown);
        Assert.Contains("não volta a aparecer", markdown, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void OperationsGuide_RendersTheInternalAnchors()
    {
        AssertAllIndexLinksResolve(FindOperationsGuide());
    }

    [Fact]
    public void HelpDocuments_RenderTheInternalAnchors()
    {
        foreach (var fileName in new[] { "Help.md", "Help.en.md", "Help.es.md", "Help.fr.md" })
        {
            AssertAllIndexLinksResolve(FindDocument(fileName));
        }
    }

    private static void AssertAllIndexLinksResolve(string? path)
    {
        Assert.NotNull(path);

        var markdown = File.ReadAllText(path!);
        var builder = new MarkdownPipelineBuilder().UseAdvancedExtensions();
        builder.Extensions.RemoveAll(extension => extension is AutoIdentifierExtension);
        builder.UseAutoIdentifiers(AutoIdentifierOptions.GitHub);
        var html = Markdown.ToHtml(markdown.Replace("\r\n", "\n"), builder.Build());

        var ids = Regex.Matches(html, "id=\"([^\"]+)\"")
            .Select(match => match.Groups[1].Value)
            .ToHashSet();
        var links = Regex.Matches(html, "href=\"#([^\"]+)\"")
            .Select(match => Uri.UnescapeDataString(match.Groups[1].Value))
            .ToList();

        Assert.NotEmpty(links);
        Assert.All(links, link => Assert.Contains(link, ids));
    }

    private static string? FindDocument(string fileName)
    {
        var roots = new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory };

        foreach (var root in roots)
        {
            var directory = new DirectoryInfo(root);
            for (var depth = 0; directory is not null && depth < 8; depth++)
            {
                var candidate = Path.Combine(
                    directory.FullName,
                    "PropertyManagerFL.UI",
                    "docs",
                    fileName);

                if (File.Exists(candidate))
                {
                    return candidate;
                }

                directory = directory.Parent;
            }
        }

        return null;
    }

    private static string? FindOperationsGuide() => FindDocument("GuiaOperacoes.md");
}
