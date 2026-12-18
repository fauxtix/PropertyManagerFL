using ClosedXML.Excel;
using Microsoft.Extensions.Logging;
using PropertyManagerFL.Application.Interfaces.Repositories;
using PropertyManagerFL.Application.Interfaces.Services.Reporting;
using PropertyManagerFL.Application.ViewModels.Contabilidade;
using PropertyManagerFL.Infrastructure.Services.Reporting;

namespace PropertyManagerFL.Infrastructure.Services.Reporting;

public class ContabilidadeExportService : IContabilidadeExportService
{
    private readonly IContabilidadeExportRepository _repo;
    private readonly ILogger<ContabilidadeExportService> _logger;

    public ContabilidadeExportService(
        IContabilidadeExportRepository repo,
        ILogger<ContabilidadeExportService> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public Task<List<ExportacaoContabilPerfilVM>> GetPerfis() => _repo.GetPerfisAsync();

    public async Task<int> SavePerfil(ExportacaoContabilPerfilVM perfil)
    {
        ValidatePerfil(perfil);

        var others = await _repo.GetPerfisAsync();
        if (others.Any(p => p.Id != perfil.Id && string.Equals(p.Nome.Trim(), perfil.Nome.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Já existe um perfil com esse nome.");

        perfil.Nome = perfil.Nome.Trim();
        perfil.Formato = perfil.Formato.Trim().ToUpperInvariant();
        perfil.DecimalSeparador = perfil.DecimalSeparador.Trim();
        perfil.Codificacao = perfil.Codificacao.Trim().ToLowerInvariant();
        perfil.FormatoData = perfil.FormatoData.Trim();

        return await _repo.SavePerfilAsync(perfil);
    }

    public Task DeletePerfil(int id) => _repo.DeletePerfilAsync(id);

    public Task<List<OrigemMapeamentoVM>> GetOpcoesMapeamento() => _repo.GetOpcoesMapeamentoAsync();

    public Task<List<ExportacaoContabilLoteVM>> GetLotes(int take = 50) => _repo.GetLotesAsync(take);

    public async Task<ExportacaoContabilPreviewVM> PreviewAsync(ContabilidadeExportFiltro filtro)
    {
        var (perfil, lines, totalAppRendimentos, totalAppDespesas) = await BuildLinesAsync(filtro);
        _ = perfil;
        return AccountingExportLogic.BuildPreview(
            lines, totalAppRendimentos, totalAppDespesas, filtro.DataInicio.Date, filtro.DataFim.Date);
    }

    public async Task<ContabilidadeExportResultadoVM> ExportarAsync(ContabilidadeExportFiltro filtro)
    {
        try
        {
            var (perfil, lines, totalAppRendimentos, totalAppDespesas) = await BuildLinesAsync(filtro);
            var preview = AccountingExportLogic.BuildPreview(
                lines, totalAppRendimentos, totalAppDespesas, filtro.DataInicio.Date, filtro.DataFim.Date);

            if (!preview.PodeExportar)
            {
                return new ContabilidadeExportResultadoVM
                {
                    Erro = preview.MensagemBloqueio ?? "Não é possível exportar com os dados atuais."
                };
            }

            var formato = NormalizeFormato(filtro.Formato) ?? NormalizeFormato(perfil.Formato) ?? ContabilidadeExportFormatos.Csv;
            var agora = DateTime.Now;
            var ficheiroNome = AccountingExportLogic.BuildExportFileName(formato, filtro.DataInicio, filtro.DataFim, agora);

            byte[] conteudo;
            string contentType;
            if (formato == ContabilidadeExportFormatos.Xlsx)
            {
                conteudo = BuildXlsx(lines, preview, perfil);
                contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            }
            else
            {
                conteudo = AccountingExportLogic.BuildCsvBytes(lines, perfil);
                contentType = "text/csv; charset=utf-8";
            }

            var lote = new ExportacaoContabilLoteVM
            {
                PerfilId = perfil.Id > 0 ? perfil.Id : null,
                PerfilNome = perfil.Nome,
                DataInicio = filtro.DataInicio.Date,
                DataFim = filtro.DataFim.Date,
                IncluirRendas = filtro.IncluirRendas,
                IncluirDespesas = filtro.IncluirDespesas,
                Formato = formato,
                FicheiroNome = ficheiroNome,
                NumeroLinhas = lines.Count,
                TotalRendimentos = preview.TotalRendimentos,
                TotalDespesas = preview.TotalDespesas,
                TotalGeral = preview.TotalGeral,
                Utilizador = filtro.Utilizador
            };

            try
            {
                await _repo.InsertLoteAsync(lote);
            }
            catch (Exception ex)
            {
                // The file is still valid for the user; log the audit failure without hiding the export.
                _logger.LogWarning(ex, "Could not record the accounting export batch.");
            }

            _logger.LogInformation(
                "Accounting export generated: {FileName} ({Lines} lines, period {Inicio:yyyy-MM-dd}..{Fim:yyyy-MM-dd})",
                ficheiroNome, lines.Count, filtro.DataInicio, filtro.DataFim);

            return new ContabilidadeExportResultadoVM
            {
                FileName = ficheiroNome,
                ContentType = contentType,
                Conteudo = conteudo
            };
        }
        catch (InvalidOperationException ex)
        {
            return new ContabilidadeExportResultadoVM { Erro = ex.Message };
        }
    }

    private async Task<(ExportacaoContabilPerfilVM Perfil, List<ExportacaoContabilLinhaVM> Lines, decimal TotalAppRendimentos, decimal TotalAppDespesas)> BuildLinesAsync(
        ContabilidadeExportFiltro filtro)
    {
        if (filtro is null)
            throw new InvalidOperationException("Pedido de exportação inválido.");
        if (filtro.DataInicio == default || filtro.DataFim == default)
            throw new InvalidOperationException("Indique o período da exportação.");
        if (filtro.DataInicio.Date > filtro.DataFim.Date)
            throw new InvalidOperationException("A data de início não pode ser posterior à data de fim.");
        if (!filtro.IncluirRendas && !filtro.IncluirDespesas)
            throw new InvalidOperationException("Selecione rendas e/ou despesas.");
        if (filtro.Formato is not null && NormalizeFormato(filtro.Formato) is null)
            throw new InvalidOperationException("Formato de exportação inválido.");

        var perfis = await _repo.GetPerfisAsync();
        var perfil = perfis.FirstOrDefault(p => p.Id == filtro.PerfilId);
        if (perfil is null)
            throw new InvalidOperationException("Selecione um perfil de exportação.");

        // A profile stored directly in the database could still be malformed: validate it again
        // before previewing/exporting instead of producing a file with invalid separators/dates.
        ValidatePerfil(perfil);

        var dados = await _repo.GetMovimentosAsync(
            filtro.DataInicio, filtro.DataFim, filtro.IncluirRendas, filtro.IncluirDespesas);

        var lines = AccountingExportLogic.ApplyMappings(dados.Linhas, perfil.Mapeamentos);
        return (perfil, lines, dados.TotalAppRendimentos, dados.TotalAppDespesas);
    }

    private static void ValidatePerfil(ExportacaoContabilPerfilVM perfil)
    {
        if (perfil is null)
            throw new InvalidOperationException("Perfil inválido.");
        if (string.IsNullOrWhiteSpace(perfil.Nome))
            throw new InvalidOperationException("Indique o nome do perfil.");
        if (perfil.Nome.Trim().Length > 100)
            throw new InvalidOperationException("O nome do perfil não pode exceder 100 caracteres.");
        if (!ContabilidadeExportRules.IsValidFormato(perfil.Formato))
            throw new InvalidOperationException("Formato de exportação inválido.");
        if (!ContabilidadeExportRules.IsValidSeparador(perfil.Separador))
            throw new InvalidOperationException("O separador de campos tem de ter exatamente um carácter (sem aspas nem mudança de linha).");
        if (!ContabilidadeExportRules.IsValidDecimalSeparador(perfil.DecimalSeparador))
            throw new InvalidOperationException("O separador decimal tem de ser vírgula (,) ou ponto (.).");
        if (perfil.Separador == perfil.DecimalSeparador)
            throw new InvalidOperationException("O separador de campos e o separador decimal têm de ser diferentes.");
        if (!ContabilidadeExportRules.IsValidCodificacao(perfil.Codificacao))
            throw new InvalidOperationException("A codificação indicada é inválida.");
        if (!ContabilidadeExportRules.IsValidFormatoData(perfil.FormatoData))
            throw new InvalidOperationException("O formato de data indicado é inválido.");

        foreach (var mapping in perfil.Mapeamentos)
        {
            if (!IsValidOrigemTipo(mapping.OrigemTipo))
                throw new InvalidOperationException("Mapeamento com origem inválida.");
            if (string.Equals(mapping.OrigemTipo, ContabilidadeExportOrigemTipos.Renda, StringComparison.OrdinalIgnoreCase))
            {
                if (mapping.OrigemId != 0)
                    throw new InvalidOperationException("Mapeamento com origem inválida.");
            }
            else if (mapping.OrigemId <= 0)
            {
                throw new InvalidOperationException("Mapeamento com origem inválida.");
            }

            if (string.IsNullOrWhiteSpace(mapping.ContaDestino))
                throw new InvalidOperationException("Indique a conta destino em todos os mapeamentos guardados.");
            if (mapping.ContaDestino.Trim().Length > 60)
                throw new InvalidOperationException("A conta destino não pode exceder 60 caracteres.");
            if (mapping.DescricaoDestino is not null && mapping.DescricaoDestino.Trim().Length > 200)
                throw new InvalidOperationException("A descrição da conta não pode exceder 200 caracteres.");
        }
    }

    private static bool IsValidOrigemTipo(string? origemTipo) =>
        !string.IsNullOrWhiteSpace(origemTipo) &&
        origemTipo.Trim() is ContabilidadeExportOrigemTipos.Renda
            or ContabilidadeExportOrigemTipos.TipoRecebimento
            or ContabilidadeExportOrigemTipos.CategoriaDespesa
            or ContabilidadeExportOrigemTipos.TipoDespesa;

    private static string? NormalizeFormato(string? formato)
    {
        if (string.IsNullOrWhiteSpace(formato))
            return null;
        var normalized = formato.Trim().ToUpperInvariant();
        return normalized is ContabilidadeExportFormatos.Csv or ContabilidadeExportFormatos.Xlsx ? normalized : null;
    }

    private static byte[] BuildXlsx(
        List<ExportacaoContabilLinhaVM> lines,
        ExportacaoContabilPreviewVM preview,
        ExportacaoContabilPerfilVM perfil)
    {
        using var workbook = new XLWorkbook();
        var moves = workbook.Worksheets.Add("Movimentos");
        var headers = AccountingExportLogic.CsvHeaders;
        for (var i = 0; i < headers.Length; i++)
        {
            var cell = moves.Cell(1, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
        }

        var dateFormat = string.IsNullOrWhiteSpace(perfil.FormatoData) ? "dd/MM/yyyy" : perfil.FormatoData;
        var rowIndex = 2;
        foreach (var line in lines)
        {
            moves.Cell(rowIndex, 1).Value = line.Data;
            moves.Cell(rowIndex, 1).Style.DateFormat.Format = dateFormat;
            moves.Cell(rowIndex, 2).Value = line.Tipo;
            moves.Cell(rowIndex, 3).Value = line.Documento;
            moves.Cell(rowIndex, 4).Value = line.Entidade ?? string.Empty;
            moves.Cell(rowIndex, 5).Value = line.NIF ?? string.Empty;
            moves.Cell(rowIndex, 6).Value = line.Fracao ?? string.Empty;
            moves.Cell(rowIndex, 7).Value = line.Localizacao ?? string.Empty;
            moves.Cell(rowIndex, 8).Value = line.Categoria ?? string.Empty;
            moves.Cell(rowIndex, 9).Value = line.Descricao ?? string.Empty;
            moves.Cell(rowIndex, 10).Value = line.FormaPagamento ?? string.Empty;
            moves.Cell(rowIndex, 11).Value = line.ContaDestino ?? string.Empty;
            moves.Cell(rowIndex, 12).Value = line.DescricaoConta ?? string.Empty;
            moves.Cell(rowIndex, 13).Value = line.Valor;
            moves.Cell(rowIndex, 13).Style.NumberFormat.Format = "#,##0.00";
            if (line.ValorPrevisto.HasValue)
            {
                moves.Cell(rowIndex, 14).Value = line.ValorPrevisto.Value;
                moves.Cell(rowIndex, 14).Style.NumberFormat.Format = "#,##0.00";
            }
            if (line.ValorEmFalta.HasValue)
            {
                moves.Cell(rowIndex, 15).Value = line.ValorEmFalta.Value;
                moves.Cell(rowIndex, 15).Style.NumberFormat.Format = "#,##0.00";
            }
            moves.Cell(rowIndex, 16).Value = line.Notas ?? string.Empty;
            rowIndex++;
        }

        moves.Columns().AdjustToContents(1, Math.Min(rowIndex, 200));

        var summary = workbook.Worksheets.Add("Resumo");
        summary.Cell(1, 1).Value = "Período";
        summary.Cell(1, 1).Style.Font.Bold = true;
        summary.Cell(1, 2).Value = $"{preview.DataInicio:dd/MM/yyyy} a {preview.DataFim:dd/MM/yyyy}";

        summary.Cell(3, 1).Value = "Totais do ficheiro";
        summary.Cell(3, 1).Style.Font.Bold = true;
        summary.Cell(4, 1).Value = "Rendimentos";
        summary.Cell(4, 2).Value = preview.TotalRendimentos;
        summary.Cell(5, 1).Value = "Despesas";
        summary.Cell(5, 2).Value = preview.TotalDespesas;
        summary.Cell(6, 1).Value = "Total geral";
        summary.Cell(6, 1).Style.Font.Bold = true;
        summary.Cell(6, 2).Value = preview.TotalGeral;
        summary.Cell(6, 2).Style.Font.Bold = true;

        summary.Cell(8, 1).Value = "Controlo";
        summary.Cell(8, 1).Style.Font.Bold = true;
        summary.Cell(9, 1).Value = "Total na aplicação (rendimentos + despesas)";
        summary.Cell(9, 2).Value = preview.TotalAppGeral;
        summary.Cell(10, 1).Value = "Fechamento";
        summary.Cell(10, 2).Value = preview.FechamentoOk ? "OK" : "DIFERENÇA";

        var r = 12;
        summary.Cell(r, 1).Value = "Totais por tipo";
        summary.Cell(r, 1).Style.Font.Bold = true;
        r++;
        summary.Cell(r, 1).Value = "Tipo";
        summary.Cell(r, 2).Value = "Total";
        summary.Range(r, 1, r, 2).Style.Font.Bold = true;
        r++;
        foreach (var tipo in preview.TotaisPorTipo)
        {
            summary.Cell(r, 1).Value = tipo.Descricao;
            summary.Cell(r, 2).Value = tipo.Total;
            r++;
        }

        r += 1;
        summary.Cell(r, 1).Value = "Totais por conta";
        summary.Cell(r, 1).Style.Font.Bold = true;
        r++;
        summary.Cell(r, 1).Value = "Tipo";
        summary.Cell(r, 2).Value = "Conta";
        summary.Cell(r, 3).Value = "Descrição";
        summary.Cell(r, 4).Value = "Total";
        summary.Range(r, 1, r, 4).Style.Font.Bold = true;
        r++;
        foreach (var conta in preview.TotaisPorConta)
        {
            summary.Cell(r, 1).Value = conta.Tipo;
            summary.Cell(r, 2).Value = conta.Conta;
            summary.Cell(r, 3).Value = conta.Descricao ?? string.Empty;
            summary.Cell(r, 4).Value = conta.Total;
            r++;
        }
        summary.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}
