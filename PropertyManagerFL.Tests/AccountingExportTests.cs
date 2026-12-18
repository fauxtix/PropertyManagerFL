using System.Text;
using ClosedXML.Excel;
using Microsoft.Extensions.Logging.Abstractions;
using PropertyManagerFL.Application.Interfaces.Repositories;
using PropertyManagerFL.Application.ViewModels.Contabilidade;
using PropertyManagerFL.Infrastructure.Services.Reporting;

namespace PropertyManagerFL.Tests;

public class AccountingExportLogicTests
{
    private static ExportacaoContabilLinhaVM Line(
        string tipo,
        decimal valor,
        string origemTipo,
        int origemId,
        string? fallbackTipo = null,
        int? fallbackId = null) => new()
    {
        Data = new DateTime(2026, 3, 15),
        Tipo = tipo,
        Documento = "DOC-1",
        Entidade = "Inquilino",
        Fracao = "Fração A",
        Localizacao = "Edifício A",
        Categoria = "Categoria",
        Descricao = "Descrição",
        Valor = valor,
        OrigemTipo = origemTipo,
        OrigemId = origemId,
        OrigemFallbackTipo = fallbackTipo,
        OrigemFallbackId = fallbackId
    };

    [Fact]
    public void ApplyMappings_PrefersExpenseType_ThenFallsBackToCategory_AndLeavesOthersUnmapped()
    {
        var lines = new List<ExportacaoContabilLinhaVM>
        {
            Line("Rendimento", 1000m, ContabilidadeExportOrigemTipos.Renda, 0),
            Line("Despesa", 200m, ContabilidadeExportOrigemTipos.TipoDespesa, 3,
                ContabilidadeExportOrigemTipos.CategoriaDespesa, 1),
            Line("Despesa", 50m, ContabilidadeExportOrigemTipos.TipoDespesa, 4,
                ContabilidadeExportOrigemTipos.CategoriaDespesa, 1),
            Line("Despesa", 25m, ContabilidadeExportOrigemTipos.TipoDespesa, 5,
                ContabilidadeExportOrigemTipos.CategoriaDespesa, 2)
        };
        var mappings = new List<ExportacaoContabilMapeamentoVM>
        {
            new() { OrigemTipo = "Renda", OrigemId = 0, ContaDestino = "7.1", DescricaoDestino = "Rendas" },
            new() { OrigemTipo = "TipoDespesa", OrigemId = 3, ContaDestino = "6.2.1", DescricaoDestino = "IMI" },
            new() { OrigemTipo = "CategoriaDespesa", OrigemId = 1, ContaDestino = "6.2", DescricaoDestino = "Impostos" }
        };

        var mapped = AccountingExportLogic.ApplyMappings(lines, mappings);

        Assert.True(mapped[0].Mapeado);
        Assert.Equal("7.1", mapped[0].ContaDestino);
        Assert.Equal("Rendas", mapped[0].DescricaoConta);

        Assert.True(mapped[1].Mapeado);
        Assert.Equal("6.2.1", mapped[1].ContaDestino);

        Assert.True(mapped[2].Mapeado);
        Assert.Equal("6.2", mapped[2].ContaDestino);
        Assert.Equal("Impostos", mapped[2].DescricaoConta);

        Assert.False(mapped[3].Mapeado);
        Assert.Equal(string.Empty, mapped[3].ContaDestino);
    }

    [Fact]
    public void BuildPreview_TotalsReconciliationAndUnmappedDetection()
    {
        var lines = new List<ExportacaoContabilLinhaVM>
        {
            Line("Rendimento", 1000m, "Renda", 0),
            Line("Despesa", 200m, "TipoDespesa", 3, "CategoriaDespesa", 1),
            Line("Despesa", 50m, "TipoDespesa", 5, "CategoriaDespesa", 2)
        };
        lines[0].Mapeado = true;
        lines[0].ContaDestino = "7.1";
        lines[0].DescricaoConta = "Rendas";
        lines[1].Mapeado = true;
        lines[1].ContaDestino = "6.2";
        lines[1].DescricaoConta = "Impostos";
        lines[2].Mapeado = false;
        lines[2].ContaDestino = string.Empty;

        var preview = AccountingExportLogic.BuildPreview(
            lines, 1000m, 250m, new DateTime(2026, 3, 1), new DateTime(2026, 3, 31));

        Assert.Equal(3, preview.TotalLinhas);
        Assert.Equal(1000m, preview.TotalRendimentos);
        Assert.Equal(250m, preview.TotalDespesas);
        Assert.Equal(1250m, preview.TotalGeral);
        Assert.Equal(1000m, preview.TotalAppRendimentos);
        Assert.Equal(250m, preview.TotalAppDespesas);
        Assert.Equal(1250m, preview.TotalAppGeral);
        Assert.True(preview.FechamentoOk);
        Assert.False(preview.PodeExportar);
        Assert.Contains("mapeamento", preview.MensagemBloqueio, StringComparison.OrdinalIgnoreCase);

        Assert.Equal(2, preview.TotaisPorConta.Count);
        var despesaConta = Assert.Single(preview.TotaisPorConta, c => c.Conta == "6.2");
        Assert.Equal(200m, despesaConta.Total);
        var rendimentoConta = Assert.Single(preview.TotaisPorConta, c => c.Conta == "7.1");
        Assert.Equal(1000m, rendimentoConta.Total);

        var unmapped = Assert.Single(preview.NaoMapeados);
        Assert.Equal("TipoDespesa", unmapped.OrigemTipo);
        Assert.Equal(5, unmapped.OrigemId);
        Assert.Equal(1, unmapped.Quantidade);
        Assert.Equal(50m, unmapped.Valor);
    }

    [Fact]
    public void BuildPreview_BlocksWhenTotalsDoNotReconcile()
    {
        var lines = new List<ExportacaoContabilLinhaVM>
        {
            Line("Rendimento", 1000m, "Renda", 0)
        };
        lines[0].Mapeado = true;
        lines[0].ContaDestino = "7.1";

        var preview = AccountingExportLogic.BuildPreview(
            lines, 999m, 0m, new DateTime(2026, 3, 1), new DateTime(2026, 3, 31));

        Assert.False(preview.FechamentoOk);
        Assert.False(preview.PodeExportar);
        Assert.Contains("coincidem", preview.MensagemBloqueio, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void BuildPreview_AllowsExportWhenMappedAndReconciled()
    {
        var lines = new List<ExportacaoContabilLinhaVM>
        {
            Line("Rendimento", 1000m, "Renda", 0),
            Line("Despesa", 250m, "TipoDespesa", 3)
        };
        lines[0].Mapeado = true;
        lines[0].ContaDestino = "7.1";
        lines[1].Mapeado = true;
        lines[1].ContaDestino = "6.2";

        var preview = AccountingExportLogic.BuildPreview(
            lines, 1000m, 250m, new DateTime(2026, 3, 1), new DateTime(2026, 3, 31));

        Assert.True(preview.FechamentoOk);
        Assert.True(preview.PodeExportar);
        Assert.Null(preview.MensagemBloqueio);
        Assert.Equal(2, preview.TotaisPorConta.Count);
        Assert.Equal(2, preview.TotaisPorTipo.Count);
    }

    [Fact]
    public void BuildCsvText_FormatsFieldsEscapesAndUsesProfileSeparators()
    {
        var line = new ExportacaoContabilLinhaVM
        {
            Data = new DateTime(2026, 3, 15, 14, 30, 0),
            Tipo = "Rendimento",
            Documento = "REC-1",
            Entidade = "Inquilino; com ponto e vírgula",
            NIF = "123456789",
            Fracao = "Fração A",
            Localizacao = "Edifício A",
            Categoria = "Renda",
            Descricao = "Renda",
            Valor = 1234.5m,
            ValorPrevisto = 1300m,
            ValorEmFalta = 65.5m,
            Notas = "Texto \"citado\"\nsegunda linha",
            ContaDestino = "7.1",
            DescricaoConta = "Rendas"
        };
        var perfil = new ExportacaoContabilPerfilVM
        {
            Separador = ";",
            DecimalSeparador = ",",
            FormatoData = "dd/MM/yyyy",
            Codificacao = "utf-8-nobom"
        };

        var text = AccountingExportLogic.BuildCsvText(new[] { line }, perfil);
        var lines = text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(2, lines.Length);
        Assert.StartsWith("Data;Tipo;Documento;Entidade;NIF;Fracao;Localizacao;Categoria;Descricao;FormaPagamento;Conta;DescricaoConta;Valor;ValorPrevisto;ValorEmFalta;Notas", lines[0]);
        Assert.Contains("15/03/2026;Rendimento;REC-1;\"Inquilino; com ponto e vírgula\";123456789;Fração A;Edifício A;Renda;Renda;;7.1;Rendas;1234,50;1300,00;65,50;\"Texto \"\"citado\"\"\nsegunda linha\"", lines[1]);

        var bytes = AccountingExportLogic.BuildCsvBytes(new[] { line }, perfil);
        Assert.Equal((byte)'D', bytes[0]);

        var withBom = AccountingExportLogic.BuildCsvBytes(new[] { line }, new ExportacaoContabilPerfilVM
        {
            Separador = ";",
            DecimalSeparador = ",",
            FormatoData = "dd/MM/yyyy",
            Codificacao = "utf-8"
        });
        Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF }, withBom.Take(3).ToArray());
        Assert.Equal("Data", Encoding.UTF8.GetString(withBom.Skip(3).ToArray()).Split(';')[0]);
    }

    [Fact]
    public void BuildCsvText_NeutralizesSpreadsheetFormulasInTextButNotNumbers()
    {
        var line = new ExportacaoContabilLinhaVM
        {
            Data = new DateTime(2026, 3, 15),
            Tipo = "Despesa",
            Documento = "=HYPERLINK(\"x\")",
            Entidade = "=SUM(A1:A2)",
            Categoria = "+cmd",
            Descricao = "-2+3",
            Notas = "@SUM(1,2)",
            Valor = -12.5m,
            ContaDestino = "6.2"
        };
        var perfil = new ExportacaoContabilPerfilVM
        {
            Separador = ";",
            DecimalSeparador = ",",
            FormatoData = "dd/MM/yyyy",
            Codificacao = "utf-8-nobom"
        };

        var text = AccountingExportLogic.BuildCsvText(new[] { line }, perfil);

        Assert.Contains("'=SUM(A1:A2)", text);
        Assert.Contains("'+cmd", text);
        Assert.Contains("'-2+3", text);
        Assert.Contains("'@SUM(1,2)", text);
        Assert.Contains("-12,50", text);
        Assert.DoesNotContain("'-12,50", text);
    }

    [Fact]
    public void BuildExportFileName_UsesFormatAndPeriod()
    {
        var name = AccountingExportLogic.BuildExportFileName("XLSX", new DateTime(2026, 3, 1), new DateTime(2026, 3, 31), new DateTime(2026, 4, 1, 9, 5, 6));
        Assert.Equal("contabilidade_20260301_20260331_20260401090506.xlsx", name);

        var csvName = AccountingExportLogic.BuildExportFileName("CSV", new DateTime(2026, 3, 1), new DateTime(2026, 3, 31), new DateTime(2026, 4, 1, 9, 5, 6));
        Assert.EndsWith(".csv", csvName);
    }
}

public class ContabilidadeExportServiceTests
{
    [Fact]
    public async Task ExportarAsync_GeneratesXlsxWithMovementsAndSummaryAndLogsBatch()
    {
        var repo = new FakeRepository();
        var service = new ContabilidadeExportService(repo, NullLogger<ContabilidadeExportService>.Instance);

        var result = await service.ExportarAsync(new ContabilidadeExportFiltro
        {
            DataInicio = new DateTime(2026, 3, 1),
            DataFim = new DateTime(2026, 3, 31),
            IncluirRendas = true,
            IncluirDespesas = true,
            PerfilId = 1,
            Formato = "XLSX",
            Utilizador = "tester"
        });

        Assert.True(result.Sucesso);
        Assert.NotNull(result.Conteudo);
        Assert.EndsWith(".xlsx", result.FileName);
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", result.ContentType);

        using var stream = new MemoryStream(result.Conteudo!);
        using var workbook = new XLWorkbook(stream);
        var moves = workbook.Worksheet("Movimentos");
        var summary = workbook.Worksheet("Resumo");
        Assert.Equal("Data", moves.Cell(1, 1).GetString());
        Assert.Equal("7.1", moves.Cell(2, 11).GetString());
        Assert.Equal("Rendimento", moves.Cell(2, 2).GetString());
        Assert.NotNull(summary);

        var batch = Assert.Single(repo.Lotes);
        Assert.Equal("tester", batch.Utilizador);
        Assert.Equal("XLSX", batch.Formato);
        Assert.Equal(2, batch.NumeroLinhas);
        Assert.Equal(1000m, batch.TotalRendimentos);
        Assert.Equal(250m, batch.TotalDespesas);
        Assert.Equal(1250m, batch.TotalGeral);
    }

    [Fact]
    public async Task ExportarAsync_GeneratesCsvDetailFile()
    {
        var repo = new FakeRepository();
        var service = new ContabilidadeExportService(repo, NullLogger<ContabilidadeExportService>.Instance);

        var result = await service.ExportarAsync(new ContabilidadeExportFiltro
        {
            DataInicio = new DateTime(2026, 3, 1),
            DataFim = new DateTime(2026, 3, 31),
            IncluirRendas = true,
            IncluirDespesas = true,
            PerfilId = 1,
            Formato = "CSV"
        });

        Assert.True(result.Sucesso);
        Assert.NotNull(result.Conteudo);
        Assert.EndsWith(".csv", result.FileName);
        var text = Encoding.UTF8.GetString(result.Conteudo!);
        Assert.Contains("Data;Tipo;Documento", text);
        Assert.Contains("REC-1", text);
        Assert.Contains("7.1", text);
        Assert.Single(repo.Lotes);
    }

    [Fact]
    public async Task ExportarAsync_BlocksWhenAnOriginIsNotMapped()
    {
        var repo = new FakeRepository();
        repo.Perfil.Mapeamentos.RemoveAll(m => m.OrigemTipo == "TipoDespesa");
        var service = new ContabilidadeExportService(repo, NullLogger<ContabilidadeExportService>.Instance);

        var result = await service.ExportarAsync(new ContabilidadeExportFiltro
        {
            DataInicio = new DateTime(2026, 3, 1),
            DataFim = new DateTime(2026, 3, 31),
            PerfilId = 1,
            Formato = "CSV"
        });

        Assert.False(result.Sucesso);
        Assert.Null(result.Conteudo);
        Assert.Contains("mapeamento", result.Erro, StringComparison.OrdinalIgnoreCase);
        Assert.Empty(repo.Lotes);
    }

    [Fact]
    public async Task SavePerfil_RejectsInvalidSeparatorDecimalEncodingAndDateFormat()
    {
        var service = new ContabilidadeExportService(new FakeRepository(), NullLogger<ContabilidadeExportService>.Instance);

        async Task<InvalidOperationException?> Capture(Action<ExportacaoContabilPerfilVM> mutate)
        {
            var perfil = new ExportacaoContabilPerfilVM
            {
                Id = 1,
                Nome = "Padrão",
                Formato = "CSV",
                Separador = ";",
                DecimalSeparador = ",",
                Codificacao = "utf-8",
                FormatoData = "dd/MM/yyyy"
            };
            mutate(perfil);
            try
            {
                await service.SavePerfil(perfil);
                return null;
            }
            catch (InvalidOperationException ex)
            {
                return ex;
            }
        }

        Assert.NotNull(await Capture(p => p.Separador = ";;"));
        Assert.NotNull(await Capture(p => p.Separador = ""));
        Assert.NotNull(await Capture(p => p.Separador = ",")); // same as decimal separator
        Assert.NotNull(await Capture(p => p.DecimalSeparador = "abc"));
        Assert.NotNull(await Capture(p => p.Codificacao = "latin1"));
        Assert.NotNull(await Capture(p => p.FormatoData = "abc"));
        Assert.NotNull(await Capture(p => p.FormatoData = "yyyy"));
        Assert.NotNull(await Capture(p => p.FormatoData = ""));
        Assert.NotNull(await Capture(p => p.Formato = "PDF"));
        Assert.Null(await Capture(p => { }));
    }

    [Fact]
    public async Task PreviewAsync_RejectsStoredProfileWithInvalidSettings()
    {
        var repo = new FakeRepository();
        repo.Perfil.FormatoData = "abc";
        var service = new ContabilidadeExportService(repo, NullLogger<ContabilidadeExportService>.Instance);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.PreviewAsync(new ContabilidadeExportFiltro
        {
            DataInicio = new DateTime(2026, 3, 1),
            DataFim = new DateTime(2026, 3, 31),
            PerfilId = 1
        }));
    }

    [Fact]
    public async Task PreviewAsync_ReturnsPreviewWithoutPersisting()
    {
        var repo = new FakeRepository();
        var service = new ContabilidadeExportService(repo, NullLogger<ContabilidadeExportService>.Instance);

        var preview = await service.PreviewAsync(new ContabilidadeExportFiltro
        {
            DataInicio = new DateTime(2026, 3, 1),
            DataFim = new DateTime(2026, 3, 31),
            PerfilId = 1
        });

        Assert.True(preview.PodeExportar);
        Assert.Equal(2, preview.TotalLinhas);
        Assert.Equal(1250m, preview.TotalGeral);
        Assert.Empty(repo.Lotes);
    }

    private sealed class FakeRepository : IContabilidadeExportRepository
    {
        public ExportacaoContabilPerfilVM Perfil { get; } = new()
        {
            Id = 1,
            Nome = "Padrão",
            Formato = "CSV",
            Separador = ";",
            DecimalSeparador = ",",
            Codificacao = "utf-8",
            FormatoData = "dd/MM/yyyy",
            Mapeamentos = new List<ExportacaoContabilMapeamentoVM>
            {
                new() { OrigemTipo = "Renda", OrigemId = 0, ContaDestino = "7.1", DescricaoDestino = "Rendas" },
                new() { OrigemTipo = "TipoDespesa", OrigemId = 3, ContaDestino = "6.2", DescricaoDestino = "Impostos" }
            }
        };

        public List<ExportacaoContabilLoteVM> Lotes { get; } = new();

        public Task<List<ExportacaoContabilPerfilVM>> GetPerfisAsync() =>
            Task.FromResult(new List<ExportacaoContabilPerfilVM> { Perfil });

        public Task<int> SavePerfilAsync(ExportacaoContabilPerfilVM perfil) => Task.FromResult(perfil.Id);

        public Task DeletePerfilAsync(int id) => Task.CompletedTask;

        public Task<List<OrigemMapeamentoVM>> GetOpcoesMapeamentoAsync() => Task.FromResult(new List<OrigemMapeamentoVM>());

        public Task<List<ExportacaoContabilLoteVM>> GetLotesAsync(int take = 50) => Task.FromResult(Lotes.ToList());

        public Task<int> InsertLoteAsync(ExportacaoContabilLoteVM lote)
        {
            lote.Id = Lotes.Count + 1;
            Lotes.Add(lote);
            return Task.FromResult(lote.Id);
        }

        public Task<ExportacaoContabilDadosVM> GetMovimentosAsync(DateTime dataInicio, DateTime dataFim, bool incluirRendas, bool incluirDespesas)
        {
            var data = new ExportacaoContabilDadosVM { TotalAppRendimentos = 1000m, TotalAppDespesas = 250m };
            if (incluirRendas)
            {
                data.Linhas.Add(new ExportacaoContabilLinhaVM
                {
                    Data = new DateTime(2026, 3, 10),
                    Tipo = "Rendimento",
                    Documento = "REC-1",
                    Entidade = "Inquilino",
                    Fracao = "Fração A",
                    Localizacao = "Edifício A",
                    Categoria = "Renda",
                    Descricao = "Renda",
                    Valor = 1000m,
                    ValorPrevisto = 1000m,
                    ValorEmFalta = 0m,
                    OrigemTipo = "Renda",
                    OrigemId = 0
                });
            }
            if (incluirDespesas)
            {
                data.Linhas.Add(new ExportacaoContabilLinhaVM
                {
                    Data = new DateTime(2026, 3, 12),
                    Tipo = "Despesa",
                    Documento = "DESP-1",
                    Categoria = "Impostos",
                    Descricao = "IMI",
                    Valor = 250m,
                    OrigemTipo = "TipoDespesa",
                    OrigemId = 3,
                    OrigemFallbackTipo = "CategoriaDespesa",
                    OrigemFallbackId = 1
                });
            }
            return Task.FromResult(data);
        }
    }
}
