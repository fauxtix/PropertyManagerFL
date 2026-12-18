using System.Data;
using System.Globalization;
using Dapper;
using Microsoft.Extensions.Logging;
using PropertyManagerFL.Application.Interfaces.Repositories;
using PropertyManagerFL.Application.ViewModels.Dashboard;
using PropertyManagerFL.Application.ViewModels.Relatorios;
using PropertyManagerFL.Infrastructure.Context;
using PropertyManagerFL.Infrastructure.Services.Reporting;

namespace PropertyManagerFL.Infrastructure.Repositories;

public class RelatoriosRepository : IRelatoriosRepository
{
    private readonly DapperContext _context;
    private readonly ILogger<RelatoriosRepository> _logger;

    public RelatoriosRepository(DapperContext context, ILogger<RelatoriosRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<RentRollVM>> GetRentRollAsync()
    {
        using var connection = _context.CreateConnection();
        var rows = await connection.QueryAsync<RentRollRow>(
            "SELECT A.Id, A.ID_Fracao, F.Descricao AS Fracao, F.Andar, F.Lado, " +
            "I.Descricao AS Imovel, I.Morada, I.Numero, I.Freguesia, I.Concelho, " +
            "Q.Nome AS Inquilino, Q.NIF AS NIF, Q.Contacto1 AS Contacto, " +
            "A.Valor_Renda AS Renda, A.Caucao AS Caucao, A.Data_Inicio AS DataInicio, A.Data_Fim AS DataFim, " +
            "A.EstadoPagamento AS EstadoPagamento, A.Notas AS Notas, " +
            "(SELECT MAX(H.ReferenceYear) FROM dbo.HistoricoAtualizacaoRendas H WHERE H.UnitId = F.Id) AS UltimoAumentoAno " +
            "FROM dbo.Arrendamentos A " +
            "INNER JOIN dbo.Fracoes F ON F.Id = A.ID_Fracao " +
            "INNER JOIN dbo.Imoveis I ON I.Id = F.Id_Imovel " +
            "LEFT JOIN dbo.Inquilinos Q ON Q.Id = A.ID_Inquilino " +
            "WHERE A.Ativo = 1 " +
            "ORDER BY I.Descricao, F.Descricao, A.Id");

        return rows.Select(row => new RentRollVM
        {
            Id = row.Id,
            ID_Fracao = row.ID_Fracao,
            Fracao = row.Fracao,
            Andar = row.Andar,
            Lado = row.Lado,
            Imovel = row.Imovel,
            Localizacao = BuildLocalizacao(row.Morada, row.Numero, row.Freguesia, row.Concelho),
            Inquilino = row.Inquilino,
            NIF = row.NIF,
            Contacto = row.Contacto,
            Renda = row.Renda,
            Caucao = row.Caucao,
            DataInicio = row.DataInicio,
            DataFim = row.DataFim,
            EstadoPagamento = row.EstadoPagamento,
            UltimoAumentoAno = row.UltimoAumentoAno,
            Notas = row.Notas
        }).ToList();
    }

    public async Task<MapaAnualResultadoVM> GetMapaAnualAsync(int ano)
    {
        var inicio = new DateTime(ano, 1, 1);
        var fim = inicio.AddYears(1);

        using var connection = _context.CreateConnection();
        var rendimentos = await connection.QueryAsync<MapaAnualRendimentoRaw>(
            "SELECT F.Id AS ID_Fracao, F.Descricao AS Fracao, I.Descricao AS Localizacao, " +
            "MONTH(R.DataMovimento) AS Mes, SUM(R.ValorRecebido) AS Valor " +
            "FROM dbo.Recebimentos R " +
            "INNER JOIN dbo.Fracoes F ON F.Id = R.ID_Propriedade " +
            "INNER JOIN dbo.Imoveis I ON I.Id = F.Id_Imovel " +
            "WHERE R.DataMovimento >= @Inicio AND R.DataMovimento < @Fim " +
            "GROUP BY F.Id, F.Descricao, I.Descricao, MONTH(R.DataMovimento) " +
            "ORDER BY I.Descricao, F.Descricao",
            new { Inicio = inicio, Fim = fim });

        var despesas = await connection.QueryAsync<MapaAnualDespesaRaw>(
            "SELECT ISNULL(C.Id, 0) AS ID_Categoria, ISNULL(C.Descricao, N'Sem categoria') AS Categoria, " +
            "MONTH(D.DataMovimento) AS Mes, SUM(D.Valor_Pago) AS Valor " +
            "FROM dbo.Despesas D " +
            "LEFT JOIN dbo.CategoriaDespesa C ON C.Id = D.ID_CategoriaDespesa " +
            "WHERE D.DataMovimento >= @Inicio AND D.DataMovimento < @Fim " +
            "GROUP BY C.Id, C.Descricao, MONTH(D.DataMovimento) " +
            "ORDER BY C.Descricao",
            new { Inicio = inicio, Fim = fim });

        return ReportLogic.BuildMapaAnual(ano, rendimentos, despesas);
    }

    public async Task<List<FracaoAvaliacaoVM>> GetAvaliacoesAsync(int? idFracao = null)
    {
        using var connection = _context.CreateConnection();
        const string baseSql =
            "SELECT A.Id, A.ID_Fracao, F.Descricao AS Fracao, I.Descricao AS Imovel, " +
            "A.DataAvaliacao, A.Valor, A.Avaliador, A.Notas, A.RegistadoEm " +
            "FROM dbo.FracoesAvaliacoes A " +
            "INNER JOIN dbo.Fracoes F ON F.Id = A.ID_Fracao " +
            "INNER JOIN dbo.Imoveis I ON I.Id = F.Id_Imovel ";

        var rows = idFracao.HasValue
            ? await connection.QueryAsync<FracaoAvaliacaoVM>(
                baseSql + "WHERE A.ID_Fracao = @ID_Fracao ORDER BY A.DataAvaliacao DESC, A.Id DESC",
                new { ID_Fracao = idFracao.Value })
            : await connection.QueryAsync<FracaoAvaliacaoVM>(
                baseSql + "ORDER BY A.DataAvaliacao DESC, A.Id DESC");

        return rows.ToList();
    }

    public async Task<int> InsertAvaliacaoAsync(FracaoAvaliacaoInputVM input)
    {
        using var connection = _context.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        try
        {
            await EnsureFractionEligibleAsync(connection, transaction, input.ID_Fracao);

            var id = await connection.QuerySingleAsync<int>(
                "INSERT INTO dbo.FracoesAvaliacoes (ID_Fracao, DataAvaliacao, Valor, Avaliador, Notas) " +
                "OUTPUT INSERTED.Id VALUES (@ID_Fracao, @DataAvaliacao, @Valor, @Avaliador, @Notas)",
                new
                {
                    input.ID_Fracao,
                    DataAvaliacao = input.DataAvaliacao.Date,
                    input.Valor,
                    Avaliador = Normalize(input.Avaliador),
                    Notas = Normalize(input.Notas)
                }, transaction);

            await ApplyLatestValuationAsync(connection, transaction, input.ID_Fracao, force: false);
            transaction.Commit();
            return id;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task<bool> UpdateAvaliacaoAsync(int id, FracaoAvaliacaoInputVM input)
    {
        using var connection = _context.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        try
        {
            var existing = await connection.QueryFirstOrDefaultAsync<ExistingValuationRow>(
                "SELECT Id, ID_Fracao FROM dbo.FracoesAvaliacoes WHERE Id = @Id",
                new { Id = id }, transaction);
            if (existing is null)
            {
                transaction.Rollback();
                return false;
            }

            if (existing.ID_Fracao != input.ID_Fracao)
                await EnsureFractionEligibleAsync(connection, transaction, input.ID_Fracao);

            var latestBeforeId = await connection.QueryFirstOrDefaultAsync<int?>(
                "SELECT TOP 1 Id FROM dbo.FracoesAvaliacoes WHERE ID_Fracao = @ID_Fracao " +
                "ORDER BY DataAvaliacao DESC, Id DESC",
                new { existing.ID_Fracao }, transaction);
            var wasLatest = latestBeforeId == id;

            var affected = await connection.ExecuteAsync(
                "UPDATE dbo.FracoesAvaliacoes SET ID_Fracao = @ID_Fracao, DataAvaliacao = @DataAvaliacao, " +
                "Valor = @Valor, Avaliador = @Avaliador, Notas = @Notas WHERE Id = @Id",
                new
                {
                    Id = id,
                    input.ID_Fracao,
                    DataAvaliacao = input.DataAvaliacao.Date,
                    input.Valor,
                    Avaliador = Normalize(input.Avaliador),
                    Notas = Normalize(input.Notas)
                }, transaction);

            if (affected <= 0)
            {
                transaction.Rollback();
                return false;
            }

            if (existing.ID_Fracao != input.ID_Fracao)
            {
                await ApplyLatestValuationAsync(connection, transaction, existing.ID_Fracao, force: wasLatest);
                await ApplyLatestValuationAsync(connection, transaction, input.ID_Fracao, force: false);
            }
            else
            {
                await ApplyLatestValuationAsync(connection, transaction, input.ID_Fracao, force: wasLatest);
            }

            transaction.Commit();
            return true;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task<bool> DeleteAvaliacaoAsync(int id)
    {
        using var connection = _context.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        try
        {
            var existing = await connection.QueryFirstOrDefaultAsync<ExistingValuationRow>(
                "SELECT Id, ID_Fracao FROM dbo.FracoesAvaliacoes WHERE Id = @Id",
                new { Id = id }, transaction);
            if (existing is null)
            {
                transaction.Rollback();
                return false;
            }

            var latestBeforeId = await connection.QueryFirstOrDefaultAsync<int?>(
                "SELECT TOP 1 Id FROM dbo.FracoesAvaliacoes WHERE ID_Fracao = @ID_Fracao " +
                "ORDER BY DataAvaliacao DESC, Id DESC",
                new { existing.ID_Fracao }, transaction);
            var wasLatest = latestBeforeId == id;

            await connection.ExecuteAsync(
                "DELETE FROM dbo.FracoesAvaliacoes WHERE Id = @Id",
                new { Id = id }, transaction);

            // When the removed row was the latest valuation, the history's new latest takes over
            // (if there is still one). With no history left, the fraction's current value is kept.
            await ApplyLatestValuationAsync(connection, transaction, existing.ID_Fracao, force: wasLatest);
            transaction.Commit();
            return true;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task<PortfolioDashboardVM> GetDashboardAsync(int ano)
    {
        using var connection = _context.CreateConnection();
        var dashboard = new PortfolioDashboardVM { Ano = ano };

        var occupancy = await connection.QueryFirstAsync<OccupancyRow>(
            "SELECT " +
            "(SELECT COUNT(*) FROM dbo.Fracoes F WHERE F.Ativa = 1 " +
            "  AND NOT EXISTS (SELECT 1 FROM dbo.Alienacoes AL WHERE AL.ID_Fracao = F.Id)) AS TotalFracoes, " +
            "(SELECT COUNT(DISTINCT A.ID_Fracao) FROM dbo.Arrendamentos A " +
            "  INNER JOIN dbo.Fracoes F ON F.Id = A.ID_Fracao " +
            "  WHERE A.Ativo = 1 AND F.Ativa = 1 " +
            "  AND NOT EXISTS (SELECT 1 FROM dbo.Alienacoes AL WHERE AL.ID_Fracao = F.Id)) AS FracoesOcupadas");
        dashboard.TotalFracoes = occupancy.TotalFracoes;
        dashboard.FracoesOcupadas = occupancy.FracoesOcupadas;

        var agingRows = await connection.QueryAsync<AgingRaw>(
            "SELECT R.DataMovimento, R.ValorEmFalta FROM dbo.Recebimentos R WHERE R.ValorEmFalta > 0");
        dashboard.Aging = ReportLogic.BuildAging(agingRows, DateTime.Today);

        var topDevedores = await connection.QueryAsync<TopDevedorVM>(
            "SELECT TOP 5 R.ID_Inquilino, Q.Nome AS Inquilino, SUM(R.ValorEmFalta) AS ValorEmFalta " +
            "FROM dbo.Recebimentos R " +
            "LEFT JOIN dbo.Inquilinos Q ON Q.Id = R.ID_Inquilino " +
            "WHERE R.ValorEmFalta > 0 " +
            "GROUP BY R.ID_Inquilino, Q.Nome " +
            "ORDER BY SUM(R.ValorEmFalta) DESC");
        dashboard.TopDevedores = topDevedores.ToList();

        var hoje = DateTime.Today;
        var limite10 = hoje.AddDays(10);
        var proximos = await connection.QueryAsync<VencimentoProximoRow>(
            "SELECT A.Id, F.Descricao AS Fracao, I.Descricao AS Imovel, Q.Nome AS Inquilino, " +
            "A.Data_Pagamento AS DataPagamento, A.Valor_Renda AS Renda " +
            "FROM dbo.Arrendamentos A " +
            "INNER JOIN dbo.Fracoes F ON F.Id = A.ID_Fracao " +
            "INNER JOIN dbo.Imoveis I ON I.Id = F.Id_Imovel " +
            "LEFT JOIN dbo.Inquilinos Q ON Q.Id = A.ID_Inquilino " +
            "WHERE A.Ativo = 1 AND A.Data_Pagamento IS NOT NULL " +
            "AND CAST(A.Data_Pagamento AS date) >= @Hoje AND CAST(A.Data_Pagamento AS date) <= @Limite " +
            "ORDER BY A.Data_Pagamento",
            new { Hoje = hoje, Limite = limite10 });
        dashboard.ProximosVencimentos = proximos.Select(p => new VencimentoProximoVM
        {
            Id = p.Id,
            Fracao = p.Fracao,
            Imovel = p.Imovel,
            Inquilino = p.Inquilino,
            DataPagamento = p.DataPagamento,
            Renda = p.Renda
        }).ToList();

        var limite90 = hoje.AddDays(90);
        var aTerminar = await connection.QueryAsync<ContratoATerminarRow>(
            "SELECT A.Id, F.Descricao AS Fracao, I.Descricao AS Imovel, Q.Nome AS Inquilino, " +
            "A.Data_Fim AS DataFim, A.Valor_Renda AS Renda " +
            "FROM dbo.Arrendamentos A " +
            "INNER JOIN dbo.Fracoes F ON F.Id = A.ID_Fracao " +
            "INNER JOIN dbo.Imoveis I ON I.Id = F.Id_Imovel " +
            "LEFT JOIN dbo.Inquilinos Q ON Q.Id = A.ID_Inquilino " +
            "WHERE A.Ativo = 1 " +
            "AND CAST(A.Data_Fim AS date) >= @Hoje AND CAST(A.Data_Fim AS date) <= @Limite " +
            "ORDER BY A.Data_Fim",
            new { Hoje = hoje, Limite = limite90 });
        dashboard.ContratosATerminar = aTerminar.Select(c => new ContratoATerminarVM
        {
            Id = c.Id,
            Fracao = c.Fracao,
            Imovel = c.Imovel,
            Inquilino = c.Inquilino,
            DataFim = c.DataFim,
            Renda = c.Renda,
            DiasRestantes = Math.Max(0, (c.DataFim.Date - hoje).Days)
        }).ToList();

        var inicioAno = new DateTime(ano, 1, 1);
        var inicioAnoSeguinte = inicioAno.AddYears(1);
        var recebidos = (await connection.QueryAsync<MonthTotalRow>(
            "SELECT MONTH(R.DataMovimento) AS Mes, SUM(R.ValorRecebido) AS Total " +
            "FROM dbo.Recebimentos R WHERE R.DataMovimento >= @Inicio AND R.DataMovimento < @Fim " +
            "GROUP BY MONTH(R.DataMovimento)",
            new { Inicio = inicioAno, Fim = inicioAnoSeguinte })).ToDictionary(r => r.Mes, r => r.Total);
        var despesas = (await connection.QueryAsync<MonthTotalRow>(
            "SELECT MONTH(D.DataMovimento) AS Mes, SUM(D.Valor_Pago) AS Total " +
            "FROM dbo.Despesas D WHERE D.DataMovimento >= @Inicio AND D.DataMovimento < @Fim " +
            "GROUP BY MONTH(D.DataMovimento)",
            new { Inicio = inicioAno, Fim = inicioAnoSeguinte })).ToDictionary(r => r.Mes, r => r.Total);

        dashboard.FluxoMensal = Enumerable.Range(1, 12)
            .Select(mes => new FluxoMensalVM
            {
                Mes = mes,
                Recebido = recebidos.TryGetValue(mes, out var r) ? r : 0m,
                Despesas = despesas.TryGetValue(mes, out var d) ? d : 0m
            })
            .ToList();

        _logger.LogInformation("Portfolio dashboard loaded for {Ano}", ano);
        return dashboard;
    }

    private static async Task EnsureFractionEligibleAsync(
        IDbConnection connection,
        IDbTransaction transaction,
        int idFracao)
    {
        var state = await connection.QueryFirstOrDefaultAsync<FractionStateRow>(
            "SELECT F.Ativa, " +
            "CASE WHEN EXISTS (SELECT 1 FROM dbo.Alienacoes AL WHERE AL.ID_Fracao = F.Id) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS Alienada " +
            "FROM dbo.Fracoes F WHERE F.Id = @Id",
            new { Id = idFracao }, transaction);

        if (state is null)
            throw new InvalidOperationException("Fração não encontrada.");

        if (!ReportLogic.IsFractionEligibleForValuation(state.Ativa, state.Alienada))
            throw new InvalidOperationException("Só é possível registar avaliações para frações ativas e não alienadas.");
    }

    private static async Task ApplyLatestValuationAsync(
        IDbConnection connection,
        IDbTransaction transaction,
        int idFracao,
        bool force)
    {
        var latest = await connection.QueryFirstOrDefaultAsync<LatestValuationRow>(
            "SELECT TOP 1 DataAvaliacao, Valor FROM dbo.FracoesAvaliacoes " +
            "WHERE ID_Fracao = @ID_Fracao ORDER BY DataAvaliacao DESC, Id DESC",
            new { ID_Fracao = idFracao }, transaction);
        if (latest is null)
            return;

        var current = await connection.QueryFirstOrDefaultAsync<CurrentValuationRow>(
            "SELECT AnoUltAvaliacao, ValorUltAvaliacao FROM dbo.Fracoes WHERE Id = @Id",
            new { Id = idFracao }, transaction);
        if (current is null)
            return;

        var currentAno = ReportLogic.ParseAno(current.AnoUltAvaliacao);
        var latestAno = latest.DataAvaliacao.Year;
        if (!ReportLogic.ShouldApplyLatestValuation(currentAno, current.ValorUltAvaliacao, latestAno, force))
            return;

        await connection.ExecuteAsync(
            "UPDATE dbo.Fracoes SET ValorUltAvaliacao = @Valor, AnoUltAvaliacao = @Ano WHERE Id = @Id",
            new
            {
                Id = idFracao,
                latest.Valor,
                Ano = latestAno.ToString(CultureInfo.InvariantCulture)
            }, transaction);
    }

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string? BuildLocalizacao(string? morada, string? numero, string? freguesia, string? concelho)
    {
        var rua = string.Join(" ", new[] { morada, numero }.Where(v => !string.IsNullOrWhiteSpace(v))).Trim();
        var parts = new[] { rua, freguesia, concelho }
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .Select(v => v!.Trim())
            .ToList();
        return parts.Count > 0 ? string.Join(", ", parts) : null;
    }

    private sealed class RentRollRow
    {
        public int Id { get; set; }
        public int ID_Fracao { get; set; }
        public string? Fracao { get; set; }
        public string? Andar { get; set; }
        public string? Lado { get; set; }
        public string? Imovel { get; set; }
        public string? Morada { get; set; }
        public string? Numero { get; set; }
        public string? Freguesia { get; set; }
        public string? Concelho { get; set; }
        public string? Inquilino { get; set; }
        public string? NIF { get; set; }
        public string? Contacto { get; set; }
        public decimal Renda { get; set; }
        public bool Caucao { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public string? EstadoPagamento { get; set; }
        public int? UltimoAumentoAno { get; set; }
        public string? Notas { get; set; }
    }

    private sealed class ExistingValuationRow
    {
        public int Id { get; set; }
        public int ID_Fracao { get; set; }
    }

    private sealed class FractionStateRow
    {
        public bool Ativa { get; set; }
        public bool Alienada { get; set; }
    }

    private sealed class LatestValuationRow
    {
        public DateTime DataAvaliacao { get; set; }
        public decimal Valor { get; set; }
    }

    private sealed class CurrentValuationRow
    {
        public string? AnoUltAvaliacao { get; set; }
        public decimal ValorUltAvaliacao { get; set; }
    }

    private sealed class OccupancyRow
    {
        public int TotalFracoes { get; set; }
        public int FracoesOcupadas { get; set; }
    }

    private sealed class VencimentoProximoRow
    {
        public int Id { get; set; }
        public string? Fracao { get; set; }
        public string? Imovel { get; set; }
        public string? Inquilino { get; set; }
        public DateTime DataPagamento { get; set; }
        public decimal Renda { get; set; }
    }

    private sealed class ContratoATerminarRow
    {
        public int Id { get; set; }
        public string? Fracao { get; set; }
        public string? Imovel { get; set; }
        public string? Inquilino { get; set; }
        public DateTime DataFim { get; set; }
        public decimal Renda { get; set; }
    }

    private sealed class MonthTotalRow
    {
        public int Mes { get; set; }
        public decimal Total { get; set; }
    }
}
