using System.Xml.Linq;
using PropertyManagerFL.Application.ViewModels.Contabilidade;
using PropertyManagerFL.Application.ViewModels.Dashboard;
using PropertyManagerFL.Infrastructure.Services.Reporting;

namespace PropertyManagerFL.Tests;

public class ReportingLogicTests
{
    [Fact]
    public void BuildAging_UsesInclusiveDayBoundariesAndIgnoresZeroOrNegativeDebt()
    {
        var today = new DateTime(2026, 6, 30);
        var rows = new[]
        {
            new AgingRaw { DataMovimento = today, ValorEmFalta = 10m },
            new AgingRaw { DataMovimento = today.AddDays(-30), ValorEmFalta = 20m },
            new AgingRaw { DataMovimento = today.AddDays(-31), ValorEmFalta = 30m },
            new AgingRaw { DataMovimento = today.AddDays(-60), ValorEmFalta = 40m },
            new AgingRaw { DataMovimento = today.AddDays(-61), ValorEmFalta = 50m },
            new AgingRaw { DataMovimento = today.AddDays(-90), ValorEmFalta = 60m },
            new AgingRaw { DataMovimento = today.AddDays(-91), ValorEmFalta = 70m },
            new AgingRaw { DataMovimento = today.AddDays(5), ValorEmFalta = 80m },
            new AgingRaw { DataMovimento = today.AddDays(-200), ValorEmFalta = 0m }
        };

        var result = ReportLogic.BuildAging(rows, today);

        Assert.Equal(4, result.Count);
        Assert.Equal(0, result[0].Escalao);
        Assert.Equal(3, result[0].Quantidade);
        Assert.Equal(110m, result[0].Valor);
        Assert.Equal(2, result[1].Quantidade);
        Assert.Equal(70m, result[1].Valor);
        Assert.Equal(2, result[2].Quantidade);
        Assert.Equal(110m, result[2].Valor);
        Assert.Equal(1, result[3].Quantidade);
        Assert.Equal(70m, result[3].Valor);
    }

    [Fact]
    public void BuildMapaAnual_GroupsRowsFillsMissingMonthsAndComputesTotals()
    {
        var rendimentos = new[]
        {
            new MapaAnualRendimentoRaw { ID_Fracao = 1, Fracao = "A", Localizacao = "Edifício 1", Mes = 1, Valor = 100m },
            new MapaAnualRendimentoRaw { ID_Fracao = 1, Fracao = "A", Localizacao = "Edifício 1", Mes = 1, Valor = 50m },
            new MapaAnualRendimentoRaw { ID_Fracao = 1, Fracao = "A", Localizacao = "Edifício 1", Mes = 12, Valor = 200m },
            new MapaAnualRendimentoRaw { ID_Fracao = 2, Fracao = "B", Localizacao = "Edifício 1", Mes = 6, Valor = 300m }
        };
        var despesas = new[]
        {
            new MapaAnualDespesaRaw { ID_Categoria = 4, Categoria = "Correntes", Mes = 2, Valor = 25m },
            new MapaAnualDespesaRaw { ID_Categoria = 4, Categoria = "Correntes", Mes = 2, Valor = 25m },
            new MapaAnualDespesaRaw { ID_Categoria = 1, Categoria = "Impostos", Mes = 12, Valor = 80m }
        };

        var result = ReportLogic.BuildMapaAnual(2026, rendimentos, despesas);

        Assert.Equal(2026, result.Ano);
        Assert.Equal(2, result.RendimentosPorFracao.Count);
        var fracA = Assert.Single(result.RendimentosPorFracao, r => r.ID_Fracao == 1);
        Assert.Equal(150m, fracA.Janeiro);
        Assert.Equal(0m, fracA.Fevereiro);
        Assert.Equal(200m, fracA.Dezembro);
        Assert.Equal(350m, fracA.Total);

        var fracB = Assert.Single(result.RendimentosPorFracao, r => r.ID_Fracao == 2);
        Assert.Equal(300m, fracB.Junho);
        Assert.Equal(300m, fracB.Total);

        Assert.Equal(150m, result.TotaisRendimentosMes[0]);
        Assert.Equal(300m, result.TotaisRendimentosMes[5]);
        Assert.Equal(200m, result.TotaisRendimentosMes[11]);
        Assert.Equal(650m, result.TotalRendimentos);

        Assert.Equal(2, result.DespesasPorCategoria.Count);
        var correntes = Assert.Single(result.DespesasPorCategoria, d => d.ID_Categoria == 4);
        Assert.Equal(50m, correntes.Fevereiro);
        Assert.Equal(50m, correntes.Total);
        var impostos = Assert.Single(result.DespesasPorCategoria, d => d.ID_Categoria == 1);
        Assert.Equal(80m, impostos.Dezembro);
        Assert.Equal(50m, result.TotaisDespesasMes[1]);
        Assert.Equal(80m, result.TotaisDespesasMes[11]);
        Assert.Equal(130m, result.TotalDespesas);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("", null)]
    [InlineData("0", null)]
    [InlineData("-2020", null)]
    [InlineData("abc", null)]
    [InlineData("2026", 2026)]
    [InlineData(" 2024 ", 2024)]
    public void ParseAno_ParsesOnlyPositiveYears(string? raw, int? expected)
    {
        Assert.Equal(expected, ReportLogic.ParseAno(raw));
    }

    [Theory]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(false, false, false)]
    [InlineData(false, true, false)]
    public void IsFractionEligibleForValuation_RequiresActiveAndNotAlienated(bool ativa, bool alienada, bool expected)
    {
        Assert.Equal(expected, ReportLogic.IsFractionEligibleForValuation(ativa, alienada));
    }

    [Theory]
    [InlineData(null, 0, null, false, false)]
    [InlineData(null, 0, 2025, false, true)]
    [InlineData(2025, 100000, 2025, false, true)]
    [InlineData(2025, 100000, 2026, false, true)]
    [InlineData(2026, 100000, 2025, false, false)]
    [InlineData(2026, 100000, 2025, true, true)]
    [InlineData(2026, 0, 2025, false, true)]
    public void ShouldApplyLatestValuation_RespectsCurrentYearAndForceFlag(
        int? currentYear, decimal currentValue, int? latestYear, bool force, bool expected)
    {
        Assert.Equal(expected, ReportLogic.ShouldApplyLatestValuation(currentYear, currentValue, latestYear, force));
    }
}

public class ReportingResourcesTests
{
    private static readonly string[] Files = { "App.resx", "App.en.resx", "App.es.resx", "App.fr.resx" };

    [Fact]
    public void AllResourceFiles_HaveTheSameKeysAndNoEmptyValues()
    {
        var loaded = Files.ToDictionary(file => file, Load);
        var referenceKeys = loaded[Files[0]].Keys.OrderBy(k => k, StringComparer.Ordinal).ToList();

        foreach (var file in Files)
        {
            var resources = loaded[file];
            Assert.Equal(referenceKeys, resources.Keys.OrderBy(k => k, StringComparer.Ordinal).ToList());
            foreach (var key in referenceKeys)
            {
                Assert.False(string.IsNullOrWhiteSpace(resources[key]), $"{file}: empty '{key}'");
            }
        }
    }

    [Fact]
    public void ReportingAndAccountingKeys_ExistInEveryCulture()
    {
        var keys = new[]
        {
            "MenuRelatorios", "MenuRelatoriosExportacao", "MenuRelatoriosRentRoll",
            "MenuRelatoriosMapaAnual", "MenuRelatoriosAvaliacoes",
            "ContabTitulo", "ContabPerfil", "ContabMapeamento", "ContabNaoMapeados",
            "ContabExportarCsv", "ContabExportarXlsx", "ContabFechamentoOk", "ContabFechamentoErro",
            "ContabCamposObrigatorios", "ContabSeparadorInvalido", "ContabFormatoDataInvalido",
            "ContabDataObrigatoria", "ContabDataOrdem", "ContabTipoObrigatorio", "ContabAvisoPeriodoJaExportado",
            "RelatoriosRentRoll", "RelatoriosMapaAnual", "RelatoriosAvaliacoes",
            "AvaliacoesData", "AvaliacoesValor", "AvaliacoesAvaliador",
            "AvaliacoesEstadoInativa", "AvaliacoesEstadoAlienada", "AvaliacoesErroFracaoEstado",
            "DashboardResumoCarteira", "DashboardOcupacao", "DashboardAging",
            "DashboardTopDevedores", "DashboardFluxoMensal"
        };

        foreach (var file in Files)
        {
            var resources = Load(file);
            foreach (var key in keys)
            {
                Assert.True(resources.ContainsKey(key), $"{file}: missing key '{key}'");
                Assert.False(string.IsNullOrWhiteSpace(resources[key]), $"{file}: empty key '{key}'");
            }
        }
    }

    private static Dictionary<string, string> Load(string fileName)
    {
        var path = FindResource(fileName);
        Assert.NotNull(path);
        var document = XDocument.Load(path!);
        return document.Descendants()
            .Where(element => element.Name.LocalName == "data")
            .Select(element => new
            {
                Name = element.Attribute("name")?.Value,
                Value = element.Elements().FirstOrDefault(child => child.Name.LocalName == "value")?.Value ?? string.Empty
            })
            .Where(entry => !string.IsNullOrWhiteSpace(entry.Name))
            .GroupBy(entry => entry.Name!, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First().Value, StringComparer.Ordinal);
    }

    private static string? FindResource(string fileName)
    {
        var roots = new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory };
        foreach (var root in roots)
        {
            var directory = new DirectoryInfo(root);
            for (var depth = 0; directory is not null && depth < 8; depth++)
            {
                var candidate = Path.Combine(directory.FullName, "PropertyManagerFL.UI", "Resources", fileName);
                if (File.Exists(candidate)) return candidate;
                directory = directory.Parent;
            }
        }
        return null;
    }
}

public class ContabilidadeExportRulesTests
{
    [Theory]
    [InlineData(";", true)]
    [InlineData(",", true)]
    [InlineData("|", true)]
    [InlineData("\t", true)]
    [InlineData("", false)]
    [InlineData(";;", false)]
    [InlineData(" ", false)]
    [InlineData("\"", false)]
    [InlineData("\n", false)]
    public void IsValidSeparador_RequiresSingleSafeCharacter(string separador, bool expected)
    {
        Assert.Equal(expected, ContabilidadeExportRules.IsValidSeparador(separador));
    }

    [Theory]
    [InlineData(",", true)]
    [InlineData(".", true)]
    [InlineData(";", false)]
    [InlineData("", false)]
    [InlineData(",,", false)]
    public void IsValidDecimalSeparador_AllowsOnlyCommaOrDot(string decimalSeparador, bool expected)
    {
        Assert.Equal(expected, ContabilidadeExportRules.IsValidDecimalSeparador(decimalSeparador));
    }

    [Theory]
    [InlineData("dd/MM/yyyy", true)]
    [InlineData("yyyy-MM-dd", true)]
    [InlineData("dd-MM-yyyy", true)]
    [InlineData("dd/MM/yy", true)]
    [InlineData("abc", false)]
    [InlineData("yyyy", false)]
    [InlineData("dd/MM", false)]
    [InlineData("", false)]
    [InlineData("dd/MM/yyyy HH:mm:ss.fffffff extra", false)]
    public void IsValidFormatoData_RequiresRoundTripDateFormat(string format, bool expected)
    {
        Assert.Equal(expected, ContabilidadeExportRules.IsValidFormatoData(format));
    }

    [Theory]
    [InlineData("utf-8", true)]
    [InlineData("UTF-8", true)]
    [InlineData("utf-8-nobom", true)]
    [InlineData("latin1", false)]
    [InlineData("", false)]
    public void IsValidCodificacao_AllowsOnlySupportedUtf8Values(string codificacao, bool expected)
    {
        Assert.Equal(expected, ContabilidadeExportRules.IsValidCodificacao(codificacao));
    }

    [Theory]
    [InlineData("CSV", true)]
    [InlineData("xlsx", true)]
    [InlineData("PDF", false)]
    [InlineData("", false)]
    public void IsValidFormato_AllowsCsvOrXlsx(string formato, bool expected)
    {
        Assert.Equal(expected, ContabilidadeExportRules.IsValidFormato(formato));
    }
}

public class ReportExportHelperTests
{
    [Fact]
    public void EscapeCsv_NeutralizesFormulaInTextButPreservesNumbersAndDates()
    {
        Assert.Equal("'=1+2", PropertyManagerFL.UI.Services.ReportExportHelper.EscapeCsv("=1+2"));
        Assert.Equal("'@SUM(1,2)", PropertyManagerFL.UI.Services.ReportExportHelper.EscapeCsv("@SUM(1,2)"));
        Assert.Equal("-12,50", PropertyManagerFL.UI.Services.ReportExportHelper.EscapeCsv("-12,50"));
        Assert.Equal("18/12/2026", PropertyManagerFL.UI.Services.ReportExportHelper.EscapeCsv("18/12/2026"));
        Assert.Equal("18/12/2026 14:30", PropertyManagerFL.UI.Services.ReportExportHelper.EscapeCsv("18/12/2026 14:30"));
        Assert.Equal("\"a;b\"", PropertyManagerFL.UI.Services.ReportExportHelper.EscapeCsv("a;b"));
    }
}
