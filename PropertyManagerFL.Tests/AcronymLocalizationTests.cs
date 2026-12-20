using System.Globalization;
using System.Resources;
using System.Xml.Linq;

namespace PropertyManagerFL.Tests;

/// <summary>
/// The application is Portugal-specific: IRS, IMI and VPT are Portuguese taxes/values.
/// Translations must keep the Portuguese acronyms instead of substituting the local
/// equivalents (PIT, IRPF, IR, IBI, taxe foncière, valor catastral), which name
/// different taxes in other jurisdictions.
/// </summary>
public class AcronymLocalizationTests
{
    [Fact]
    public void English_KeepsPortugueseTaxAcronyms()
    {
        var resources = Load("App.en.resx");

        Assert.Equal("IRS", resources["TituloIRS"]);
        Assert.Contains("IRS", resources["TituloIrsAnual"]);
        Assert.Contains("IRS", resources["TituloTaxaIRS"]);
        Assert.Contains("IRS", resources["TituloIRSRetido"]);
        Assert.Contains("IMI", resources["TituloIMI"]);
        Assert.Contains("VPT", resources["TituloVPT"]);
        Assert.DoesNotMatch(@"\bPIT\b", AllValues(resources));
        Assert.DoesNotMatch(@"\bIRPF\b", AllValues(resources));
        Assert.DoesNotMatch(@"\bIBI\b", AllValues(resources));
    }

    [Fact]
    public void Spanish_KeepsPortugueseTaxAcronyms()
    {
        var resources = Load("App.es.resx");

        Assert.Equal("IRS", resources["TituloIRS"]);
        Assert.Contains("IRS", resources["TituloIrsAnual"]);
        Assert.Contains("IRS", resources["TituloTaxaIRS"]);
        Assert.Contains("IRS", resources["TituloIRSRetido"]);
        Assert.Contains("IMI", resources["TituloIMI"]);
        Assert.Contains("VPT", resources["TituloVPT"]);
        Assert.DoesNotMatch(@"\bIRPF\b", AllValues(resources));
        Assert.DoesNotMatch(@"\bIBI\b", AllValues(resources));
        Assert.DoesNotContain("Valor catastral", resources["TituloVPT"]);
    }

    [Fact]
    public void French_KeepsPortugueseTaxAcronyms()
    {
        var resources = Load("App.fr.resx");

        Assert.Equal("IRS", resources["TituloIRS"]);
        Assert.Contains("IRS", resources["TituloIrsAnual"]);
        Assert.Contains("IRS", resources["TituloTaxaIRS"]);
        Assert.Contains("IRS", resources["TituloIRSRetido"]);
        Assert.Contains("IMI", resources["TituloIMI"]);
        Assert.Contains("VPT", resources["TituloVPT"]);
        Assert.DoesNotMatch(@"\bIR\b", AllValues(resources));
        Assert.DoesNotContain("taxe foncière", AllValues(resources), StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("es")]
    [InlineData("fr")]
    public void CompiledResources_UsePortugueseAcronyms(string cultureName)
    {
        var resourceManager = new ResourceManager(
            "PropertyManagerFL.UI.Resources.App",
            typeof(PropertyManagerFL.UI.Resources.App).Assembly);
        var culture = CultureInfo.GetCultureInfo(cultureName);

        Assert.Equal("IRS", resourceManager.GetString("TituloIRS", culture));
        Assert.Contains("IRS", resourceManager.GetString("TituloTaxaIRS", culture));
        Assert.Contains("IMI", resourceManager.GetString("TituloIMI", culture));
        Assert.Contains("VPT", resourceManager.GetString("TituloVPT", culture));
    }

    [Fact]
    public void ContractIssueDialogKeys_ExistInEveryCulture()
    {
        var files = new[] { "App.resx", "App.en.resx", "App.es.resx", "App.fr.resx" };
        var keys = new[]
        {
            "TituloEmitirContrato",
            "ErroGeracaoContrato",
            "MsgConfirmarEmissaoContrato",
            "TituloContratoEmitidoSucesso",
            "MsgContratoEmitidoSucesso",
            "TituloErroEmissaoContrato",
            "MsgErroEmissaoContrato",
            "MsgSelecioneContrato",
            "MsgGerandoContrato",
            "MsgRegistandoContrato"
        };

        foreach (var file in files)
        {
            var resources = Load(file);
            foreach (var key in keys)
            {
                Assert.True(resources.ContainsKey(key), $"{file}: missing key '{key}'");
                Assert.False(string.IsNullOrWhiteSpace(resources[key]), $"{file}: empty key '{key}'");
            }
        }
    }

    [Fact]
    public void ArchiveReactivateDialogKeys_ExistInEveryCulture()
    {
        var files = new[] { "App.resx", "App.en.resx", "App.es.resx", "App.fr.resx" };
        var keys = new[]
        {
            "Reactivate",
            "ReactivateTenantConfirmText",
            "ReactivateGuarantorConfirmText",
            "ReactivateSuccessTenant",
            "ReactivateSuccessGuarantor",
            "ArchiveAlreadyArchivedTenant",
            "ArchiveAlreadyArchivedGuarantor",
            "ReactivateAlreadyActiveTenant",
            "ReactivateAlreadyActiveGuarantor",
            "TenantFilterActive",
            "TenantFilterAll",
            "NenhumInquilinoAtivo"
        };

        foreach (var file in files)
        {
            var resources = Load(file);
            foreach (var key in keys)
            {
                Assert.True(resources.ContainsKey(key), $"{file}: missing key '{key}'");
                Assert.False(string.IsNullOrWhiteSpace(resources[key]), $"{file}: empty key '{key}'");
            }
        }
    }

    [Fact]
    public void AlienationKeys_ExistInEveryCulture()
    {
        var files = new[] { "App.resx", "App.en.resx", "App.es.resx", "App.fr.resx" };
        var keys = new[]
        {
            "Alienar", "Venda", "Doacao", "Permuta", "Outro",
            "DataAlienacao", "TipoAlienacao", "ValorAlienacao", "Comprador",
            "AlienacaoAviso", "AlienacaoCartasConfirmadas", "AlienacaoSemRetorno",
            "AlienacaoUltimaFracao", "AlienacaoEscreverNome", "AlienacaoResumo",
            "AlienacaoSucesso", "AlienacaoContratoAtivo", "AlienacaoLoteTemporario",
            "AlienacaoComDivida", "AlienacaoDataInvalida", "AlienacaoTipoInvalido",
            "AlienacaoFalhou", "FracaoNaoEncontrada", "FracaoAlienadaReadOnly",
            "ImovelHistoricoReadOnly", "ImovelComFracoesNaoApagavel",
            "FracaoComHistoricoNaoApagavel", "NenhumImovelAlugado",
            "ImoveisAlugados", "MostrarTodos", "FracaoAlugada", "FracoesAtivas",
            "FracoesAlienadas", "Historico", "SemFracoes", "Alugado", "Vago",
            "SituacaoAlienada", "SituacaoLivreEmFalta", "PagamentosAtuais",
            "PagamentoFracaoAlienadaReadOnly", "SituacaoFracaoSemNovosRegistos",
            "SituacaoFracaoSemApagarRegistos",
            "TipoRecebimentoSistemaSemApagar",
            "Vendida", "Doada", "Permutada", "Transferida", "ForaDoPatrimonio"
        };

        foreach (var file in files)
        {
            var resources = Load(file);
            foreach (var key in keys)
            {
                Assert.True(resources.ContainsKey(key), $"{file}: missing key '{key}'");
                Assert.False(string.IsNullOrWhiteSpace(resources[key]), $"{file}: empty key '{key}'");
            }
        }
    }

    [Fact]
    public void LitigiosKeys_ExistInEveryCulture()
    {
        var files = new[] { "App.resx", "App.en.resx", "App.es.resx", "App.fr.resx" };
        var keys = new[]
        {
            "ValLitigioFracaoObrigatoria",
            "ValLitigioArrendamentoObrigatorio",
            "ValLitigioMotivoObrigatorio",
            "ValLitigioMotivoMaximo",
            "ValLitigioNotasMaximo",
            "ValLitigioDataObrigatoria",
            "ValLitigioDataFutura",
            "ValLitigioDataAntesArrendamento",
            "ValLitigioDepoisPrimeiroPasso",
            "ValPassoDisputaObrigatoria",
            "ValPassoDescricaoObrigatoria",
            "ValPassoDescricaoMaximo",
            "ValPassoDataObrigatoria",
            "ValPassoDataAntesInicio",
            "ValResolucaoDataObrigatoria",
            "ValResolucaoDataFutura",
            "ValResolucaoAntesInicio",
            "ValResolucaoAntesUltimoPasso",
            "AvisoCartasLitigio",
            "CartasDoArrendamento",
            "CartaEnviadaEm",
            "CartaRespondidaEm",
            "CartaSemResposta",
            "CartaNaoEnviada",
            "SemCartasArrendamento",
            "LitigioSemArrendamento",
            "AvisoFicouLivre",
            "LitigioEstadoAberto",
            "LitigioEstadoNegociacao",
            "LitigioEstadoTratamento",
            "LitigioEstadoJudicial",
            "LitigioSemResolucao",
            "LitigioCategorias",
            "LitigioAcoes",
            "LitigioAcontecimentos",
            "LitigioDocumentos",
            "LitigioNovaAcao",
            "LitigioAnexarDocumento",
            "LitigioFechadoReadOnly",
            "LitigioEmAtraso",
            "Referencia",
            "DataFecho",
            "DataLimite",
            "NotasFecho",
            "TipoAcontecimento",
            "PassoTipoNota",
            "PassoTipoComunicacao",
            "PassoTipoTribunal",
            "PassoTipoPagamento",
            "PassoTipoOutro",
            "PassoAnulado",
            "AcaoPendente",
            "AcaoConcluida",
            "AcaoCancelada",
            "ValAcaoDescricaoObrigatoria",
            "ValLitigioCategoriaObrigatoria",
            "ValLitigioEstadoInvalido",
            "ValPassoTipoInvalido",
            "LitigioFiltroFracao",
            "LitigioFiltroInquilino",
            "LitigioExportarPdf",
            "LitigioExportPdfTitulo",
            "LitigioExportPdfErro",
            "AvisoCategoriasPortugues",
            "CategoriaAtiva",
            "CategoriaInativa",
            "CategoriaEmUso",
            "CategoriaGuardada",
            "ValCategoriaDescricaoObrigatoria",
            "AvisoFechoLitigioIrreversivel",
            "LitigioAcoesPendentesBloqueiamFecho",
            "LitigioUploadErro",
            "SemAcontecimentoAssociado",
            "SemAcontecimentosDisponiveis"
        };

        foreach (var file in files)
        {
            var resources = Load(file);
            foreach (var key in keys)
            {
                Assert.True(resources.ContainsKey(key), $"{file}: missing key '{key}'");
                Assert.False(string.IsNullOrWhiteSpace(resources[key]), $"{file}: empty key '{key}'");
            }
        }
    }

    [Fact]
    public void OwnerValidationAndLetterFieldKeys_ExistInEveryCulture()
    {
        var files = new[] { "App.resx", "App.en.resx", "App.es.resx", "App.fr.resx" };
        var keys = new[]
        {
            "ValProprietarioNomeObrigatorio",
            "ValProprietarioNomeTamanho",
            "ValProprietarioNomeCaracteresInvalidos",
            "ValProprietarioNifObrigatorio",
            "ValProprietarioNifTamanho",
            "ValProprietarioNifInvalido",
            "ValProprietarioMoradaObrigatoria",
            "ValProprietarioMoradaMax",
            "ValProprietarioCodPostalObrigatorio",
            "TituloConfirmarDadosSenhorio",
            "MSG_ConfirmaCriacaoSenhorio",
            "MSG_ConfirmaAlteracaoSenhorio",
            "MSG_CodigoPostalSenhorioConfirmacao",
            "ValProprietarioIdentificacaoObrigatoria",
            "ValProprietarioIdentificacaoMax",
            "ValProprietarioEmailInvalido",
            "ValProprietarioEmailMax",
            "ValProprietarioContactoMax",
            "ValProprietarioNaturalidadeObrigatoria",
            "ValProprietarioNaturalidadeMax",
            "ValProprietarioDataNascimentoObrigatoria",
            "ValProprietarioDataNascimentoInvalida",
            "ValProprietarioDataNascimentoFutura",
            "ValProprietarioEstadoCivilObrigatorio",
            "ValProprietarioValidadeCCObrigatoria",
            "ValProprietarioValidadeCCInvalida",
            "ValProprietarioIbanInvalido",
            "mf-CodigoPostalSenhorio",
            "mf-AnoPublicacao"
        };

        foreach (var file in files)
        {
            var resources = Load(file);
            foreach (var key in keys)
            {
                Assert.True(resources.ContainsKey(key), $"{file}: missing key '{key}'");
                Assert.False(string.IsNullOrWhiteSpace(resources[key]), $"{file}: empty key '{key}'");
            }
        }
    }

    private static string AllValues(Dictionary<string, string> resources)
        => string.Join("\n", resources.Values);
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
                Value = element.Elements()
                    .FirstOrDefault(child => child.Name.LocalName == "value")?.Value ?? string.Empty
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
                var candidate = Path.Combine(
                    directory.FullName,
                    "PropertyManagerFL.UI",
                    "Resources",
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
}
