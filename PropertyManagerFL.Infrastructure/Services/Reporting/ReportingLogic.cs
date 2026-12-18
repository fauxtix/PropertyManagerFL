using System.Globalization;
using System.Text;
using PropertyManagerFL.Application.ViewModels.Contabilidade;
using PropertyManagerFL.Application.ViewModels.Dashboard;
using PropertyManagerFL.Application.ViewModels.Relatorios;

namespace PropertyManagerFL.Infrastructure.Services.Reporting;

public static class AccountingExportLogic
{
    public static List<ExportacaoContabilLinhaVM> ApplyMappings(
        IEnumerable<ExportacaoContabilLinhaVM> lines,
        IEnumerable<ExportacaoContabilMapeamentoVM> mappings)
    {
        var map = new Dictionary<string, ExportacaoContabilMapeamentoVM>(StringComparer.OrdinalIgnoreCase);
        foreach (var mapping in mappings)
        {
            if (string.IsNullOrWhiteSpace(mapping.OrigemTipo) || string.IsNullOrWhiteSpace(mapping.ContaDestino))
                continue;

            map[MappingKey(mapping.OrigemTipo, mapping.OrigemId)] = mapping;
        }

        foreach (var line in lines)
        {
            ExportacaoContabilMapeamentoVM? found = null;
            if (!string.IsNullOrWhiteSpace(line.OrigemTipo) && line.OrigemId.HasValue &&
                map.TryGetValue(MappingKey(line.OrigemTipo, line.OrigemId.Value), out var primary))
            {
                found = primary;
            }
            else if (!string.IsNullOrWhiteSpace(line.OrigemFallbackTipo) && line.OrigemFallbackId.HasValue &&
                     map.TryGetValue(MappingKey(line.OrigemFallbackTipo, line.OrigemFallbackId.Value), out var fallback))
            {
                found = fallback;
            }

            if (found is not null)
            {
                line.ContaDestino = found.ContaDestino.Trim();
                line.DescricaoConta = string.IsNullOrWhiteSpace(found.DescricaoDestino) ? null : found.DescricaoDestino.Trim();
                line.Mapeado = true;
            }
            else
            {
                line.ContaDestino = string.Empty;
                line.DescricaoConta = null;
                line.Mapeado = false;
            }
        }

        return lines.ToList();
    }

    public static ExportacaoContabilPreviewVM BuildPreview(
        List<ExportacaoContabilLinhaVM> lines,
        decimal totalAppRendimentos,
        decimal totalAppDespesas,
        DateTime dataInicio,
        DateTime dataFim)
    {
        var totalRendimentos = RoundMoney(lines.Where(l => IsTipo(l, "Rendimento")).Sum(l => l.Valor));
        var totalDespesas = RoundMoney(lines.Where(l => IsTipo(l, "Despesa")).Sum(l => l.Valor));
        var totalGeral = RoundMoney(totalRendimentos + totalDespesas);
        var totalAppRendimentosRounded = RoundMoney(totalAppRendimentos);
        var totalAppDespesasRounded = RoundMoney(totalAppDespesas);
        var totalAppGeral = RoundMoney(totalAppRendimentosRounded + totalAppDespesasRounded);

        var totaisPorConta = lines
            .Where(l => l.Mapeado)
            .GroupBy(l => new { Conta = l.ContaDestino, Descricao = l.DescricaoConta ?? string.Empty, Tipo = l.Tipo })
            .Select(g => new ExportacaoContabilResumoContaVM
            {
                Conta = g.Key.Conta,
                Descricao = string.IsNullOrEmpty(g.Key.Descricao) ? null : g.Key.Descricao,
                Tipo = g.Key.Tipo,
                Total = RoundMoney(g.Sum(l => l.Valor))
            })
            .OrderBy(c => c.Tipo)
            .ThenBy(c => c.Conta, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var totaisPorTipo = new List<ExportacaoContabilTotalVM>();
        if (lines.Any(l => IsTipo(l, "Rendimento")))
            totaisPorTipo.Add(new ExportacaoContabilTotalVM { Descricao = "Rendimento", Total = totalRendimentos });
        if (lines.Any(l => IsTipo(l, "Despesa")))
            totaisPorTipo.Add(new ExportacaoContabilTotalVM { Descricao = "Despesa", Total = totalDespesas });

        var naoMapeados = lines
            .Where(l => !l.Mapeado)
            .GroupBy(l => new { Tipo = l.OrigemTipo ?? l.Tipo, Id = l.OrigemId ?? 0, Descricao = DescribeOrigin(l) })
            .Select(g => new ExportacaoContabilNaoMapeadoVM
            {
                OrigemTipo = g.Key.Tipo,
                OrigemId = g.Key.Id,
                Descricao = g.Key.Descricao,
                Quantidade = g.Count(),
                Valor = RoundMoney(g.Sum(l => l.Valor))
            })
            .OrderBy(n => n.OrigemTipo, StringComparer.OrdinalIgnoreCase)
            .ThenBy(n => n.Descricao, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var fechamentoOk = totalRendimentos == totalAppRendimentosRounded &&
                           totalDespesas == totalAppDespesasRounded;

        var preview = new ExportacaoContabilPreviewVM
        {
            DataInicio = dataInicio,
            DataFim = dataFim,
            TotalLinhas = lines.Count,
            Linhas = lines.Take(50).ToList(),
            TotaisPorConta = totaisPorConta,
            TotaisPorTipo = totaisPorTipo,
            TotalRendimentos = totalRendimentos,
            TotalDespesas = totalDespesas,
            TotalGeral = totalGeral,
            TotalAppRendimentos = totalAppRendimentosRounded,
            TotalAppDespesas = totalAppDespesasRounded,
            TotalAppGeral = totalAppGeral,
            FechamentoOk = fechamentoOk,
            NaoMapeados = naoMapeados
        };

        if (lines.Count == 0)
        {
            preview.PodeExportar = false;
            preview.MensagemBloqueio = "Não existem movimentos no período selecionado.";
        }
        else if (naoMapeados.Count > 0)
        {
            preview.PodeExportar = false;
            preview.MensagemBloqueio = "Existem origens sem mapeamento. Defina a conta destino antes de exportar.";
        }
        else if (!fechamentoOk)
        {
            preview.PodeExportar = false;
            preview.MensagemBloqueio = "Os totais do ficheiro não coincidem com os totais da aplicação.";
        }
        else
        {
            preview.PodeExportar = true;
            preview.MensagemBloqueio = null;
        }

        return preview;
    }

    public static string[] CsvHeaders => new[]
    {
        "Data", "Tipo", "Documento", "Entidade", "NIF", "Fracao", "Localizacao", "Categoria",
        "Descricao", "FormaPagamento", "Conta", "DescricaoConta", "Valor", "ValorPrevisto",
        "ValorEmFalta", "Notas"
    };

    public static string BuildCsvText(IEnumerable<ExportacaoContabilLinhaVM> lines, ExportacaoContabilPerfilVM perfil)
    {
        var separator = string.IsNullOrEmpty(perfil.Separador) ? ";" : perfil.Separador;
        var decimalSeparator = string.IsNullOrEmpty(perfil.DecimalSeparador) ? "," : perfil.DecimalSeparador;
        var dateFormat = string.IsNullOrWhiteSpace(perfil.FormatoData) ? "dd/MM/yyyy" : perfil.FormatoData;

        var sb = new StringBuilder();
        sb.Append(string.Join(separator, CsvHeaders.Select(h => EscapeCsv(h, separator, neutralizeFormula: false))));
        sb.Append("\r\n");

        foreach (var line in lines)
        {
            var textFields = new[]
            {
                FormatDate(line.Data, dateFormat),
                line.Tipo,
                line.Documento,
                line.Entidade ?? string.Empty,
                line.NIF ?? string.Empty,
                line.Fracao ?? string.Empty,
                line.Localizacao ?? string.Empty,
                line.Categoria ?? string.Empty,
                line.Descricao ?? string.Empty,
                line.FormaPagamento ?? string.Empty,
                line.ContaDestino ?? string.Empty,
                line.DescricaoConta ?? string.Empty
            };
            var numericFields = new[]
            {
                FormatDecimal(line.Valor, decimalSeparator),
                line.ValorPrevisto.HasValue ? FormatDecimal(line.ValorPrevisto.Value, decimalSeparator) : string.Empty,
                line.ValorEmFalta.HasValue ? FormatDecimal(line.ValorEmFalta.Value, decimalSeparator) : string.Empty
            };
            var notas = line.Notas ?? string.Empty;

            sb.Append(string.Join(separator, textFields.Select(f => EscapeCsv(f, separator))
                .Concat(numericFields.Select(f => EscapeCsv(f, separator, neutralizeFormula: false)))
                .Append(EscapeCsv(notas, separator))));
            sb.Append("\r\n");
        }

        return sb.ToString();
    }

    public static byte[] BuildCsvBytes(IEnumerable<ExportacaoContabilLinhaVM> lines, ExportacaoContabilPerfilVM perfil)
    {
        var text = BuildCsvText(lines, perfil);
        var useBom = !IsUtf8WithoutBom(perfil.Codificacao);
        var encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        var content = encoding.GetBytes(text);
        if (!useBom)
            return content;

        var preamble = Encoding.UTF8.GetPreamble();
        var result = new byte[preamble.Length + content.Length];
        Buffer.BlockCopy(preamble, 0, result, 0, preamble.Length);
        Buffer.BlockCopy(content, 0, result, preamble.Length, content.Length);
        return result;
    }

    public static string BuildExportFileName(string formato, DateTime dataInicio, DateTime dataFim, DateTime agora)
    {
        var ext = string.Equals(formato, ContabilidadeExportFormatos.Xlsx, StringComparison.OrdinalIgnoreCase)
            ? "xlsx"
            : "csv";
        return $"contabilidade_{dataInicio:yyyyMMdd}_{dataFim:yyyyMMdd}_{agora:yyyyMMddHHmmss}.{ext}";
    }

    private static bool IsUtf8WithoutBom(string? codificacao)
    {
        if (string.IsNullOrWhiteSpace(codificacao)) return false;
        var normalized = codificacao.Trim().ToLowerInvariant().Replace("_", "-").Replace(" ", "-");
        return normalized is "utf-8-nobom" or "utf-8-sem-bom" or "utf8-nobom" or "utf8-sem-bom";
    }

    private static string MappingKey(string origemTipo, int origemId) =>
        $"{origemTipo.Trim()}|{origemId}";

    private static bool IsTipo(ExportacaoContabilLinhaVM line, string tipo) =>
        string.Equals(line.Tipo, tipo, StringComparison.OrdinalIgnoreCase);

    private static decimal RoundMoney(decimal value) =>
        Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private static string DescribeOrigin(ExportacaoContabilLinhaVM line)
    {
        if (string.Equals(line.OrigemTipo, ContabilidadeExportOrigemTipos.Renda, StringComparison.OrdinalIgnoreCase))
            return "Renda";
        if (string.Equals(line.OrigemTipo, ContabilidadeExportOrigemTipos.TipoRecebimento, StringComparison.OrdinalIgnoreCase))
            return string.IsNullOrWhiteSpace(line.Categoria) ? $"Tipo de recebimento #{line.OrigemId}" : line.Categoria!;
        if (string.Equals(line.OrigemTipo, ContabilidadeExportOrigemTipos.TipoDespesa, StringComparison.OrdinalIgnoreCase))
        {
            var tipo = string.IsNullOrWhiteSpace(line.Descricao) ? $"Tipo de despesa #{line.OrigemId}" : line.Descricao!;
            return string.IsNullOrWhiteSpace(line.Categoria) ? tipo : $"{tipo} ({line.Categoria})";
        }
        if (string.Equals(line.OrigemTipo, ContabilidadeExportOrigemTipos.CategoriaDespesa, StringComparison.OrdinalIgnoreCase))
            return string.IsNullOrWhiteSpace(line.Categoria) ? $"Categoria de despesa #{line.OrigemId}" : line.Categoria!;
        return string.IsNullOrWhiteSpace(line.Descricao) ? $"Origem #{line.OrigemId}" : line.Descricao!;
    }

    private static string FormatDate(DateTime date, string format)
    {
        try
        {
            return date.ToString(format, CultureInfo.InvariantCulture);
        }
        catch (FormatException)
        {
            return date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        }
    }

    private static string FormatDecimal(decimal value, string decimalSeparator)
    {
        var text = value.ToString("0.00", CultureInfo.InvariantCulture);
        return decimalSeparator is "." or "" ? text : text.Replace(".", decimalSeparator);
    }

    private static string EscapeCsv(string? value, string separator, bool neutralizeFormula = true)
    {
        var text = value ?? string.Empty;
        if (neutralizeFormula && text.Length > 0 && IsFormulaStart(text[0]))
            text = "'" + text;

        var needsQuotes = text.Contains(separator, StringComparison.Ordinal) ||
                          text.Contains('"') || text.Contains('\r') || text.Contains('\n');
        if (!needsQuotes)
            return text;
        return $"\"{text.Replace("\"", "\"\"")}\"";
    }

    private static bool IsFormulaStart(char c) => c is '=' or '+' or '-' or '@' or '\t' or '\r';
}

public sealed class MapaAnualRendimentoRaw
{
    public int ID_Fracao { get; set; }
    public string? Fracao { get; set; }
    public string? Localizacao { get; set; }
    public int Mes { get; set; }
    public decimal Valor { get; set; }
}

public sealed class MapaAnualDespesaRaw
{
    public int ID_Categoria { get; set; }
    public string? Categoria { get; set; }
    public int Mes { get; set; }
    public decimal Valor { get; set; }
}

public sealed class AgingRaw
{
    public DateTime DataMovimento { get; set; }
    public decimal ValorEmFalta { get; set; }
}

public static class ReportLogic
{
    public static List<AgingBucketVM> BuildAging(IEnumerable<AgingRaw> rows, DateTime today)
    {
        var buckets = Enumerable.Range(0, 4)
            .Select(i => new AgingBucketVM { Escalao = i })
            .ToList();

        var reference = today.Date;
        foreach (var row in rows)
        {
            if (row.ValorEmFalta <= 0)
                continue;

            var days = (reference - row.DataMovimento.Date).Days;
            if (days < 0) days = 0;

            var index = days <= 30 ? 0 : days <= 60 ? 1 : days <= 90 ? 2 : 3;
            buckets[index].Quantidade++;
            buckets[index].Valor = Math.Round(buckets[index].Valor + row.ValorEmFalta, 2, MidpointRounding.AwayFromZero);
        }

        return buckets;
    }

    public static MapaAnualResultadoVM BuildMapaAnual(
        int ano,
        IEnumerable<MapaAnualRendimentoRaw> rendimentos,
        IEnumerable<MapaAnualDespesaRaw> despesas)
    {
        var rendRows = rendimentos
            .GroupBy(r => new { r.ID_Fracao, r.Fracao, r.Localizacao })
            .Select(g =>
            {
                var row = new MapaAnualRendimentoVM
                {
                    ID_Fracao = g.Key.ID_Fracao,
                    Fracao = g.Key.Fracao,
                    Localizacao = g.Key.Localizacao
                };
                foreach (var item in g)
                {
                    if (item.Mes is >= 1 and <= 12)
                        row.SetMes(item.Mes, Math.Round(row.GetMes(item.Mes) + item.Valor, 2, MidpointRounding.AwayFromZero));
                }
                return row;
            })
            .OrderBy(r => r.Localizacao, StringComparer.OrdinalIgnoreCase)
            .ThenBy(r => r.Fracao, StringComparer.OrdinalIgnoreCase)
            .ThenBy(r => r.ID_Fracao)
            .ToList();

        var despRows = despesas
            .GroupBy(r => new { r.ID_Categoria, r.Categoria })
            .Select(g =>
            {
                var row = new MapaAnualDespesaVM
                {
                    ID_Categoria = g.Key.ID_Categoria,
                    Categoria = g.Key.Categoria
                };
                foreach (var item in g)
                {
                    if (item.Mes is >= 1 and <= 12)
                        row.SetMes(item.Mes, Math.Round(row.GetMes(item.Mes) + item.Valor, 2, MidpointRounding.AwayFromZero));
                }
                return row;
            })
            .OrderBy(r => r.Categoria, StringComparer.OrdinalIgnoreCase)
            .ThenBy(r => r.ID_Categoria)
            .ToList();

        var result = new MapaAnualResultadoVM
        {
            Ano = ano,
            RendimentosPorFracao = rendRows,
            DespesasPorCategoria = despRows
        };

        for (var mes = 1; mes <= 12; mes++)
        {
            result.TotaisRendimentosMes[mes - 1] = RoundMoney(rendRows.Sum(r => r.GetMes(mes)));
            result.TotaisDespesasMes[mes - 1] = RoundMoney(despRows.Sum(r => r.GetMes(mes)));
        }

        result.TotalRendimentos = RoundMoney(rendRows.Sum(r => r.Total));
        result.TotalDespesas = RoundMoney(despRows.Sum(r => r.Total));
        return result;
    }

    public static int? ParseAno(string? ano)
    {
        if (string.IsNullOrWhiteSpace(ano))
            return null;
        return int.TryParse(ano.Trim(), out var parsed) && parsed > 0 ? parsed : null;
    }

    /// <summary>
    /// Decides whether the latest history valuation should replace the fraction's current
    /// valuation. A history row older than the current valuation is not applied unless the
    /// mutated history row was the one that defined the current value (force).
    /// </summary>
    /// <summary>
    /// New valuations are only allowed for active fractions that are still in the portfolio.
    /// Historical valuations may still be edited/deleted after a fraction becomes inactive or alienated.
    /// </summary>
    public static bool IsFractionEligibleForValuation(bool ativa, bool alienada) => ativa && !alienada;

    public static bool ShouldApplyLatestValuation(int? currentAno, decimal currentValor, int? latestAno, bool force)
    {
        if (!latestAno.HasValue)
            return false;
        if (force)
            return true;
        if (!currentAno.HasValue || currentAno.Value <= 0 || currentValor <= 0)
            return true;
        return latestAno.Value >= currentAno.Value;
    }

    private static decimal RoundMoney(decimal value) =>
        Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
