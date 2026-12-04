using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using PropertyManagerFL.Application.Interfaces.Services.AppManager;
using PropertyManagerFL.Application.Interfaces.Services.Contract;
using PropertyManagerFL.Application.ViewModels.Arrendamentos;
using PropertyManagerFL.Application.ViewModels.Inquilinos;
using PropertyManagerFL.Core.Entities;
using PropertyManagerFL.UI;
using PropertyManagerFL.UI.Pages.ComponentsBase;
using static PropertyManagerFL.Application.Shared.Enums.AppDefinitions;

namespace PropertyManagerFL.Tests;

/// <summary>
/// Exercises the contract-issue orchestration without a renderer or database.
/// Covers the bug where an empty/failed document used to be treated as a generated contract,
/// and the success/failure result dialog plus the step labels of the blocking spinner.
/// </summary>
public class ContractIssueFlowTests
{
    private const int LeaseId = 10;

    // Path.Combine em vez de "C:\Docs\..." para o teste correr igual em Windows e Linux:
    // no Linux a barra invertida não é separador e Path.GetFileName devolveria o caminho todo.
    private static readonly string GeneratedDoc = Path.Combine("Docs", "ContratoArrendamento_10.docx");

    [Fact]
    public async Task Success_MarksContract_RegistersTenantDocument_AndShowsSuccessDialog()
    {
        var harness = CreateHarness(
            Lease(),
            () => Task.FromResult(GeneratedDoc),
            out var tenantDocument);

        await harness.IssueAsync();

        harness.Leases.Verify(x => x.MarcaContratoComoEmitido(LeaseId, GeneratedDoc), Times.Once);
        harness.Tenants.Verify(x => x.CriaDocumentoInquilino(It.IsAny<DocumentoInquilinoVM>()), Times.Once);

        Assert.NotNull(tenantDocument.Value);
        Assert.Equal("ContratoArrendamento_10.pdf", tenantDocument.Value!.DocumentPath);
        Assert.Equal(7, tenantDocument.Value.TenantId);

        Assert.True(harness.AlertVisible);
        Assert.Equal(AlertMessageType.Success, harness.Type);
        Assert.Equal(OpcoesRegisto.Inserir, harness.Operation);
        Assert.Contains("#10", harness.Message!);
        Assert.False(harness.Issuing);
        Assert.False(harness.SpinnerVisible);
        Assert.Equal("A registar o contrato...", harness.SpinnerText);
    }

    [Fact]
    public async Task EmptyDocument_DoesNotMarkContract_AndShowsErrorWithLogReference()
    {
        var harness = CreateHarness(
            Lease(),
            () => Task.FromResult(string.Empty),
            out _);

        await harness.IssueAsync();

        harness.Leases.Verify(x => x.MarcaContratoComoEmitido(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        harness.Tenants.Verify(x => x.CriaDocumentoInquilino(It.IsAny<DocumentoInquilinoVM>()), Times.Never);

        Assert.True(harness.AlertVisible);
        Assert.Equal(AlertMessageType.Error, harness.Type);
        Assert.Equal(OpcoesRegisto.Error, harness.Operation);
        Assert.Matches(new Regex(@"Ref\. [0-9a-f]{8}"), harness.Message!);
        Assert.False(harness.Issuing);
        Assert.False(harness.SpinnerVisible);
        Assert.Equal("A gerar o documento do contrato...", harness.SpinnerText);
    }

    [Fact]
    public async Task MailMergeException_DoesNotMarkContract_AndShowsErrorWithLogReference()
    {
        var harness = CreateHarness(
            Lease(),
            () => Task.FromException<string>(new InvalidOperationException("mail merge failed")),
            out _);

        await harness.IssueAsync();

        harness.Leases.Verify(x => x.MarcaContratoComoEmitido(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        harness.Tenants.Verify(x => x.CriaDocumentoInquilino(It.IsAny<DocumentoInquilinoVM>()), Times.Never);

        Assert.True(harness.AlertVisible);
        Assert.Equal(AlertMessageType.Error, harness.Type);
        Assert.Matches(new Regex(@"Ref\. [0-9a-f]{8}"), harness.Message!);
        Assert.False(harness.Issuing);
        Assert.False(harness.SpinnerVisible);
    }

    [Fact]
    public async Task ContractAlreadyIssuedWithDocument_IsNotRegenerated()
    {
        var harness = CreateHarness(
            Lease(issued: true, document: "ContratoArrendamento_10.pdf"),
            () => Task.FromResult(GeneratedDoc),
            out _);

        await harness.IssueAsync();

        harness.Contracts.Verify(x => x.EmiteContrato(It.IsAny<Contrato>()), Times.Never);
        harness.Leases.Verify(x => x.MarcaContratoComoEmitido(It.IsAny<int>(), It.IsAny<string>()), Times.Never);

        Assert.True(harness.AlertVisible);
        Assert.Equal(AlertMessageType.Error, harness.Type);
        Assert.False(harness.Issuing);
        Assert.False(harness.SpinnerVisible);
    }

    private static Harness CreateHarness(
        ArrendamentoVM lease,
        Func<Task<string>> generateDocument,
        out StrongBox<DocumentoInquilinoVM?> tenantDocument)
    {
        var box = new StrongBox<DocumentoInquilinoVM?>(null);
        tenantDocument = box;

        var leases = new Mock<IArrendamentoService>();
        leases.Setup(x => x.GetArrendamento_ById(lease.Id)).ReturnsAsync(lease);
        leases.Setup(x => x.GetAll()).ReturnsAsync(Array.Empty<ArrendamentoVM>());
        leases.Setup(x => x.MarcaContratoComoEmitido(It.IsAny<int>(), It.IsAny<string>()))
              .Returns(Task.CompletedTask);

        var contracts = new Mock<IContratoService>();
        contracts.Setup(x => x.GetDadosContrato(It.IsAny<ArrendamentoVM>()))
                 .ReturnsAsync(new Contrato
                 {
                     Inquilino = new DadosOutorgante { Id = 7, Nome = "Inquilino Teste" }
                 });
        contracts.Setup(x => x.EmiteContrato(It.IsAny<Contrato>()))
                 .Returns(generateDocument);

        var tenants = new Mock<IInquilinoService>();
        tenants.Setup(x => x.CriaDocumentoInquilino(It.IsAny<DocumentoInquilinoVM>()))
               .Callback<DocumentoInquilinoVM>(d => box.Value = d)
               .ReturnsAsync(1);

        var harness = new Harness();
        harness.Wire(leases, contracts, tenants);
        harness.UseLease(lease.Id);
        return harness;
    }

    private static ArrendamentoVM Lease(bool issued = false, string? document = null) => new()
    {
        Id = LeaseId,
        NomeInquilino = "Inquilino Teste",
        Fracao = "A1",
        ID_Inquilino = 7,
        ID_Fracao = 3,
        Ativo = true,
        ContratoEmitido = issued,
        DocumentoGerado = document
    };

    private sealed class Harness : ArrendamentosBase
    {
        public Mock<IArrendamentoService> Leases { get; private set; } = null!;
        public Mock<IContratoService> Contracts { get; private set; } = null!;
        public Mock<IInquilinoService> Tenants { get; private set; } = null!;

        public void Wire(
            Mock<IArrendamentoService> leases,
            Mock<IContratoService> contracts,
            Mock<IInquilinoService> tenants)
        {
            Leases = leases;
            Contracts = contracts;
            Tenants = tenants;

            arrendamentosService = leases.Object;
            contratosService = contracts.Object;
            inquilinosService = tenants.Object;
            L = new FakeLocalizer();
            _logger = NullLogger<ArrendamentosBase>.Instance;
        }

        public void UseLease(int id) => LeaseId = id;
        public Task IssueAsync() => Emite_Contrato();

        public bool Issuing => IsIssuingContract;
        public string SpinnerText => SpinnerLabel;
        public bool SpinnerVisible => SpinnerVisibility;
        public bool AlertVisible => AlertVisibility;
        public string? Message => WarningMessage;
        public AlertMessageType Type => alertMessageType;
        public OpcoesRegisto Operation => alertOperationType;

        // StateHasChanged lança fora de um renderer; o teste só valida o estado dos campos.
        protected override void NotifyStateChanged() { }
    }

    private sealed class FakeLocalizer : IStringLocalizer<App>
    {
        private static readonly Dictionary<string, string> Values = new()
        {
            ["MSG_PreparandoDados"] = "Preparando dados...",
            ["MsgGerandoContrato"] = "A gerar o documento do contrato...",
            ["MsgRegistandoContrato"] = "A registar o contrato...",
            ["TituloErroEmissaoContrato"] = "Erro ao emitir contrato",
            ["MsgErroEmissaoContrato"] = "Não foi possível emitir o contrato #{0} — {1} ({2}). {3}",
            ["ErroGeracaoContrato"] = "Não foi possível gerar o contrato.",
            ["TituloVerificarLog"] = "Verifique Log, por favor.",
            ["FalhaCriacaoRegisto"] = "Falha ao criar o registo.",
            ["TituloContratoEmitidoSucesso"] = "Contrato emitido",
            ["MsgContratoEmitidoSucesso"] = "Contrato #{0} — {1} ({2}) emitido com sucesso.",
            ["Contrato de arrendamento"] = "Contrato de arrendamento",
            ["Contrato já foi emitido.\r\n\r\nVerifique, p.f"] = "Contrato já foi emitido."
        };

        public LocalizedString this[string name]
            => new(name, Values.TryGetValue(name, out var value) ? value : name);

        public LocalizedString this[string name, params object[] arguments]
            => new(name, string.Format(
                CultureInfo.InvariantCulture,
                Values.TryGetValue(name, out var value) ? value : name,
                arguments));

        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures)
            => Values.Select(kv => new LocalizedString(kv.Key, kv.Value));
    }
}
