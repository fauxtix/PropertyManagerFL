using System.Data;
using System.Data.SqlClient;
using Dapper;
using Microsoft.Extensions.Logging;
using PropertyManagerFL.Application.Interfaces.Repositories;
using PropertyManagerFL.Application.ViewModels.Contabilidade;
using PropertyManagerFL.Infrastructure.Context;

namespace PropertyManagerFL.Infrastructure.Repositories;

public class ContabilidadeExportRepository : IContabilidadeExportRepository
{
    private readonly DapperContext _context;
    private readonly ILogger<ContabilidadeExportRepository> _logger;

    public ContabilidadeExportRepository(DapperContext context, ILogger<ContabilidadeExportRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<ExportacaoContabilPerfilVM>> GetPerfisAsync()
    {
        using var connection = _context.CreateConnection();
        var perfis = (await connection.QueryAsync<ExportacaoContabilPerfilVM>(
            "SELECT Id, Nome, Formato, Separador, DecimalSeparador, Codificacao, FormatoData " +
            "FROM dbo.ContabilidadeExportPerfis ORDER BY Nome")).ToList();

        var mappings = (await connection.QueryAsync<ExportacaoContabilMapeamentoVM>(
            "SELECT Id, PerfilId, OrigemTipo, OrigemId, ContaDestino, DescricaoDestino " +
            "FROM dbo.ContabilidadeExportMapeamentos ORDER BY PerfilId, OrigemTipo, OrigemId")).ToList();

        foreach (var perfil in perfis)
        {
            perfil.Mapeamentos = mappings.Where(m => m.PerfilId == perfil.Id).ToList();
        }

        return perfis;
    }

    public async Task<int> SavePerfilAsync(ExportacaoContabilPerfilVM perfil)
    {
        using var connection = _context.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            int perfilId;
            if (perfil.Id <= 0)
            {
                perfilId = await connection.QuerySingleAsync<int>(
                    "INSERT INTO dbo.ContabilidadeExportPerfis (Nome, Formato, Separador, DecimalSeparador, Codificacao, FormatoData) " +
                    "OUTPUT INSERTED.Id VALUES (@Nome, @Formato, @Separador, @DecimalSeparador, @Codificacao, @FormatoData)",
                    new
                    {
                        Nome = perfil.Nome.Trim(),
                        perfil.Formato,
                        perfil.Separador,
                        perfil.DecimalSeparador,
                        perfil.Codificacao,
                        perfil.FormatoData
                    }, transaction);
            }
            else
            {
                perfilId = perfil.Id;
                await connection.ExecuteAsync(
                    "UPDATE dbo.ContabilidadeExportPerfis SET Nome = @Nome, Formato = @Formato, Separador = @Separador, " +
                    "DecimalSeparador = @DecimalSeparador, Codificacao = @Codificacao, FormatoData = @FormatoData, " +
                    "AtualizadoEm = SYSDATETIME() WHERE Id = @Id",
                    new
                    {
                        Id = perfilId,
                        Nome = perfil.Nome.Trim(),
                        perfil.Formato,
                        perfil.Separador,
                        perfil.DecimalSeparador,
                        perfil.Codificacao,
                        perfil.FormatoData
                    }, transaction);
            }

            await connection.ExecuteAsync(
                "DELETE FROM dbo.ContabilidadeExportMapeamentos WHERE PerfilId = @PerfilId",
                new { PerfilId = perfilId }, transaction);

            foreach (var mapping in perfil.Mapeamentos
                         .Where(m => !string.IsNullOrWhiteSpace(m.OrigemTipo) && !string.IsNullOrWhiteSpace(m.ContaDestino)))
            {
                await connection.ExecuteAsync(
                    "INSERT INTO dbo.ContabilidadeExportMapeamentos (PerfilId, OrigemTipo, OrigemId, ContaDestino, DescricaoDestino) " +
                    "VALUES (@PerfilId, @OrigemTipo, @OrigemId, @ContaDestino, @DescricaoDestino)",
                    new
                    {
                        PerfilId = perfilId,
                        OrigemTipo = mapping.OrigemTipo.Trim(),
                        mapping.OrigemId,
                        ContaDestino = mapping.ContaDestino.Trim(),
                        DescricaoDestino = string.IsNullOrWhiteSpace(mapping.DescricaoDestino) ? null : mapping.DescricaoDestino.Trim()
                    }, transaction);
            }

            transaction.Commit();
            return perfilId;
        }
        catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
        {
            transaction.Rollback();
            throw new InvalidOperationException("Já existe um perfil com esse nome.", ex);
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task DeletePerfilAsync(int id)
    {
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(
            "DELETE FROM dbo.ContabilidadeExportPerfis WHERE Id = @Id",
            new { Id = id });
    }

    public async Task<List<OrigemMapeamentoVM>> GetOpcoesMapeamentoAsync()
    {
        using var connection = _context.CreateConnection();
        var options = new List<OrigemMapeamentoVM>
        {
            new()
            {
                OrigemTipo = ContabilidadeExportOrigemTipos.Renda,
                OrigemId = 0,
                Descricao = "Renda"
            }
        };

        var tiposRecebimento = await connection.QueryAsync<IdDescricaoContextoRow>(
            "SELECT Id, Descricao FROM dbo.TipoRecebimento ORDER BY Descricao");
        options.AddRange(tiposRecebimento.Select(r => new OrigemMapeamentoVM
        {
            OrigemTipo = ContabilidadeExportOrigemTipos.TipoRecebimento,
            OrigemId = r.Id,
            Descricao = r.Descricao ?? $"Tipo de recebimento #{r.Id}"
        }));

        var categorias = await connection.QueryAsync<IdDescricaoContextoRow>(
            "SELECT Id, Descricao FROM dbo.CategoriaDespesa ORDER BY Descricao");
        options.AddRange(categorias.Select(c => new OrigemMapeamentoVM
        {
            OrigemTipo = ContabilidadeExportOrigemTipos.CategoriaDespesa,
            OrigemId = c.Id,
            Descricao = c.Descricao ?? $"Categoria #{c.Id}"
        }));

        var tiposDespesa = await connection.QueryAsync<IdDescricaoContextoRow>(
            "SELECT T.Id, T.Descricao, C.Descricao AS Contexto " +
            "FROM dbo.TipoDespesa T LEFT JOIN dbo.CategoriaDespesa C ON C.Id = T.Id_CategoriaDespesa " +
            "ORDER BY C.Descricao, T.Descricao");
        options.AddRange(tiposDespesa.Select(t => new OrigemMapeamentoVM
        {
            OrigemTipo = ContabilidadeExportOrigemTipos.TipoDespesa,
            OrigemId = t.Id,
            Descricao = t.Descricao ?? $"Tipo de despesa #{t.Id}",
            Contexto = t.Contexto
        }));

        return options;
    }

    public async Task<List<ExportacaoContabilLoteVM>> GetLotesAsync(int take = 50)
    {
        if (take <= 0) take = 50;
        if (take > 500) take = 500;

        using var connection = _context.CreateConnection();
        var lotes = await connection.QueryAsync<ExportacaoContabilLoteVM>(
            "SELECT TOP (@Take) Id, PerfilId, PerfilNome, DataInicio, DataFim, IncluirRendas, IncluirDespesas, Formato, " +
            "FicheiroNome, NumeroLinhas, TotalRendimentos, TotalDespesas, TotalGeral, Utilizador, DataExportacao " +
            "FROM dbo.ContabilidadeExportLotes ORDER BY DataExportacao DESC, Id DESC",
            new { Take = take });
        return lotes.ToList();
    }

    public async Task<int> InsertLoteAsync(ExportacaoContabilLoteVM lote)
    {
        using var connection = _context.CreateConnection();
        return await connection.QuerySingleAsync<int>(
            "INSERT INTO dbo.ContabilidadeExportLotes (PerfilId, PerfilNome, DataInicio, DataFim, IncluirRendas, IncluirDespesas, " +
            "Formato, FicheiroNome, NumeroLinhas, TotalRendimentos, TotalDespesas, TotalGeral, Utilizador) " +
            "OUTPUT INSERTED.Id VALUES (@PerfilId, @PerfilNome, @DataInicio, @DataFim, @IncluirRendas, @IncluirDespesas, " +
            "@Formato, @FicheiroNome, @NumeroLinhas, @TotalRendimentos, @TotalDespesas, @TotalGeral, @Utilizador)",
            new
            {
                lote.PerfilId,
                PerfilNome = lote.PerfilNome.Trim(),
                DataInicio = lote.DataInicio.Date,
                DataFim = lote.DataFim.Date,
                lote.IncluirRendas,
                lote.IncluirDespesas,
                lote.Formato,
                FicheiroNome = lote.FicheiroNome.Trim(),
                lote.NumeroLinhas,
                lote.TotalRendimentos,
                lote.TotalDespesas,
                lote.TotalGeral,
                Utilizador = string.IsNullOrWhiteSpace(lote.Utilizador) ? null : lote.Utilizador.Trim()
            });
    }

    public async Task<ExportacaoContabilDadosVM> GetMovimentosAsync(
        DateTime dataInicio,
        DateTime dataFim,
        bool incluirRendas,
        bool incluirDespesas)
    {
        var inicio = dataInicio.Date;
        var fimExclusivo = dataFim.Date.AddDays(1);
        var dados = new ExportacaoContabilDadosVM();

        using var connection = _context.CreateConnection();

        if (incluirRendas)
        {
            var rows = (await connection.QueryAsync<ReceiptMovementRow>(
                "SELECT R.Id, R.DataMovimento, R.Renda, R.ValorPrevisto, R.ValorRecebido, R.ValorEmFalta, R.Notas, " +
                "R.ID_TipoRecebimento, R.ID_Arrendamento, F.Descricao AS Fracao, I.Descricao AS Localizacao, " +
                "Q.Nome AS Inquilino, Q.NIF AS NIF, TR.Descricao AS TipoRecebimento " +
                "FROM dbo.Recebimentos R " +
                "INNER JOIN dbo.Fracoes F ON F.Id = R.ID_Propriedade " +
                "INNER JOIN dbo.Imoveis I ON I.Id = F.Id_Imovel " +
                "LEFT JOIN dbo.Inquilinos Q ON Q.Id = R.ID_Inquilino " +
                "LEFT JOIN dbo.TipoRecebimento TR ON TR.Id = R.ID_TipoRecebimento " +
                "WHERE R.DataMovimento >= @Inicio AND R.DataMovimento < @Fim AND R.ValorRecebido <> 0 " +
                "ORDER BY R.DataMovimento, R.Id",
                new { Inicio = inicio, Fim = fimExclusivo })).ToList();

            foreach (var row in rows)
            {
                var tipoRecebimento = string.IsNullOrWhiteSpace(row.TipoRecebimento)
                    ? (row.Renda ? "Renda" : "Recebimento")
                    : row.TipoRecebimento!;

                dados.Linhas.Add(new ExportacaoContabilLinhaVM
                {
                    Data = row.DataMovimento,
                    Tipo = "Rendimento",
                    Documento = $"REC-{row.Id}",
                    Entidade = row.Inquilino,
                    NIF = row.NIF,
                    Fracao = row.Fracao,
                    Localizacao = row.Localizacao,
                    Categoria = row.Renda ? "Renda" : tipoRecebimento,
                    Descricao = row.Renda ? "Renda" : tipoRecebimento,
                    Valor = row.ValorRecebido,
                    ValorPrevisto = row.ValorPrevisto,
                    ValorEmFalta = row.ValorEmFalta,
                    Notas = row.Notas,
                    OrigemTipo = row.Renda ? ContabilidadeExportOrigemTipos.Renda : ContabilidadeExportOrigemTipos.TipoRecebimento,
                    OrigemId = row.Renda ? 0 : row.ID_TipoRecebimento
                });
            }

            dados.TotalAppRendimentos = await connection.QuerySingleAsync<decimal>(
                "SELECT ISNULL(SUM(R.ValorRecebido), 0) FROM dbo.Recebimentos R " +
                "WHERE R.DataMovimento >= @Inicio AND R.DataMovimento < @Fim",
                new { Inicio = inicio, Fim = fimExclusivo });
        }

        if (incluirDespesas)
        {
            var rows = (await connection.QueryAsync<ExpenseMovementRow>(
                "SELECT D.Id, D.DataMovimento, D.Valor_Pago AS ValorPago, D.NumeroDocumento, D.Notas, " +
                "D.ID_TipoDespesa, D.ID_CategoriaDespesa, T.Descricao AS TipoDespesa, " +
                "C.Descricao AS CategoriaDespesa, FP.Descricao AS FormaPagamento " +
                "FROM dbo.Despesas D " +
                "LEFT JOIN dbo.TipoDespesa T ON T.Id = D.ID_TipoDespesa " +
                "LEFT JOIN dbo.CategoriaDespesa C ON C.Id = D.ID_CategoriaDespesa " +
                "LEFT JOIN dbo.FormaPagamento FP ON FP.Id = D.ID_ModoPagamento " +
                "WHERE D.DataMovimento >= @Inicio AND D.DataMovimento < @Fim AND D.Valor_Pago <> 0 " +
                "ORDER BY D.DataMovimento, D.Id",
                new { Inicio = inicio, Fim = fimExclusivo })).ToList();

            foreach (var row in rows)
            {
                var categoria = row.CategoriaDespesa ?? row.TipoDespesa ?? "Sem categoria";
                var descricao = row.TipoDespesa ?? row.CategoriaDespesa ?? "Despesa";
                dados.Linhas.Add(new ExportacaoContabilLinhaVM
                {
                    Data = row.DataMovimento,
                    Tipo = "Despesa",
                    Documento = string.IsNullOrWhiteSpace(row.NumeroDocumento) ? $"DESP-{row.Id}" : row.NumeroDocumento!.Trim(),
                    Entidade = null,
                    Fracao = null,
                    Localizacao = null,
                    Categoria = categoria,
                    Descricao = descricao,
                    FormaPagamento = row.FormaPagamento,
                    Valor = row.ValorPago,
                    ValorPrevisto = null,
                    ValorEmFalta = null,
                    Notas = row.Notas,
                    OrigemTipo = ContabilidadeExportOrigemTipos.TipoDespesa,
                    OrigemId = row.ID_TipoDespesa,
                    OrigemFallbackTipo = ContabilidadeExportOrigemTipos.CategoriaDespesa,
                    OrigemFallbackId = row.ID_CategoriaDespesa
                });
            }

            dados.TotalAppDespesas = await connection.QuerySingleAsync<decimal>(
                "SELECT ISNULL(SUM(D.Valor_Pago), 0) FROM dbo.Despesas D " +
                "WHERE D.DataMovimento >= @Inicio AND D.DataMovimento < @Fim",
                new { Inicio = inicio, Fim = fimExclusivo });
        }

        dados.Linhas = dados.Linhas
            .OrderBy(l => l.Data)
            .ThenBy(l => l.Tipo)
            .ThenBy(l => l.Documento)
            .ToList();

        _logger.LogInformation(
            "Accounting export movements loaded: {Count} lines between {Inicio:yyyy-MM-dd} and {Fim:yyyy-MM-dd}",
            dados.Linhas.Count, inicio, dataFim.Date);

        return dados;
    }

    private sealed class IdDescricaoContextoRow
    {
        public int Id { get; set; }
        public string? Descricao { get; set; }
        public string? Contexto { get; set; }
    }

    private sealed class ReceiptMovementRow
    {
        public int Id { get; set; }
        public DateTime DataMovimento { get; set; }
        public bool Renda { get; set; }
        public decimal ValorPrevisto { get; set; }
        public decimal ValorRecebido { get; set; }
        public decimal ValorEmFalta { get; set; }
        public string? Notas { get; set; }
        public int ID_TipoRecebimento { get; set; }
        public int? ID_Arrendamento { get; set; }
        public string? Fracao { get; set; }
        public string? Localizacao { get; set; }
        public string? Inquilino { get; set; }
        public string? NIF { get; set; }
        public string? TipoRecebimento { get; set; }
    }

    private sealed class ExpenseMovementRow
    {
        public int Id { get; set; }
        public DateTime DataMovimento { get; set; }
        public decimal ValorPago { get; set; }
        public string? NumeroDocumento { get; set; }
        public string? Notas { get; set; }
        public int ID_TipoDespesa { get; set; }
        public int ID_CategoriaDespesa { get; set; }
        public string? TipoDespesa { get; set; }
        public string? CategoriaDespesa { get; set; }
        public string? FormaPagamento { get; set; }
    }
}
