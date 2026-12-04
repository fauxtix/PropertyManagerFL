using Markdig;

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
        var path = FindOperationsGuide();
        Assert.NotNull(path);

        var markdown = File.ReadAllText(path!);
        var html = Markdown.ToHtml(
            markdown.Replace("\r\n", "\n"),
            new MarkdownPipelineBuilder().UseAdvancedExtensions().Build());

        Assert.Contains("id=\"mes-rendas\"", html);
        Assert.Contains("id=\"notificacoes\"", html);
        Assert.Contains("id=\"perguntas\"", html);
    }

    private static string? FindOperationsGuide()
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
                    "GuiaOperacoes.md");

                if (File.Exists(candidate))
                {
                    return candidate;
                }

                directory = directory.Parent;
            }
        }

        return null;
    }
}
