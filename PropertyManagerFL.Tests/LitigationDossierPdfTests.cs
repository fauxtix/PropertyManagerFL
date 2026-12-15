using PropertyManagerFL.Api.Helpers;
using PropertyManagerFL.Application.ViewModels.Arrendamentos;
using PropertyManagerFL.Application.ViewModels.Disputas;

namespace PropertyManagerFL.Tests;

public class LitigationDossierPdfTests
{
    [Fact]
    public void Build_FullDossier_ReturnsPdfWithAccentsAnnulledAndOverdue()
    {
        var dossier = SampleDossier();
        var passos = new[]
        {
            new DisputaPassoVM
            {
                Id = 1,
                Data = new DateTime(2026, 9, 2),
                Tipo = 2,
                Descricao = "Carta enviada ao inquilino com aviso de atraso."
            },
            new DisputaPassoVM
            {
                Id = 2,
                Data = new DateTime(2026, 9, 10),
                Tipo = 1,
                Descricao = "Registo anulado por engano.",
                Anulado = true,
                MotivoAnulacao = "Duplicado"
            }
        };
        var acoes = new[]
        {
            new DisputaAcaoVM
            {
                Id = 1,
                Descricao = "Enviar carta registada",
                DataLimite = new DateTime(2026, 9, 15),
                Estado = 1,
                PassoDescricao = "Carta enviada ao inquilino com aviso de atraso."
            },
            new DisputaAcaoVM
            {
                Id = 2,
                Descricao = "Reunir comprovativos",
                Estado = 2
            }
        };
        var documentos = new[]
        {
            new DisputaDocumentoVM
            {
                Id = 1,
                NomeFicheiro = "carta-atraso.pdf",
                Descricao = "Carta registada",
                Tamanho = 2048,
                DataCriacao = new DateTime(2026, 9, 5)
            }
        };
        var lease = new ArrendamentoVM
        {
            Id = 4,
            Data_Inicio = new DateTime(2025, 1, 1),
            Data_Fim = new DateTime(2027, 1, 1),
            EnvioCartaAtrasoRenda = true,
            DataEnvioCartaAtrasoRenda = new DateTime(2026, 9, 2),
            EnvioCartaRevogacao = true,
            DataEnvioCartaRevogacao = new DateTime(2026, 10, 1)
        };

        var pdf = LitigationDossierPdfBuilder.Build(dossier, passos, acoes, documentos, lease, "pt-PT");

        Assert.True(pdf.Length > 1000);
        Assert.Equal("%PDF", System.Text.Encoding.ASCII.GetString(pdf, 0, 4));
    }

    [Fact]
    public void Build_EmptyDossier_StillProducesPdf()
    {
        var dossier = new DisputaVM
        {
            Id = 1,
            Referencia = "LIT-2026-001",
            Id_Fracao = 1,
            Motivo = "Sem dados adicionais",
            DataInicio = new DateTime(2026, 9, 1),
            Estado = 1
        };

        var pdf = LitigationDossierPdfBuilder.Build(
            dossier,
            Array.Empty<DisputaPassoVM>(),
            Array.Empty<DisputaAcaoVM>(),
            Array.Empty<DisputaDocumentoVM>(),
            lease: null,
            cultureName: "en-US");

        Assert.True(pdf.Length > 1000);
        Assert.Equal("%PDF", System.Text.Encoding.ASCII.GetString(pdf, 0, 4));
    }

    [Theory]
    [InlineData("pt-PT")]
    [InlineData("en-US")]
    [InlineData("es-ES")]
    [InlineData("fr-FR")]
    public void Build_EverySupportedCulture_HasAllLabelsTranslatedAndRendersPdf(string culture)
    {
        var labels = LitigationDossierPdfBuilder.GetLabels(culture);
        Assert.NotEmpty(labels);
        Assert.All(labels, pair => Assert.False(string.IsNullOrWhiteSpace(pair.Value), $"Empty label '{pair.Key}' for {culture}"));

        var pdf = LitigationDossierPdfBuilder.Build(
            SampleDossier(),
            new[]
            {
                new DisputaPassoVM { Id = 1, Data = new DateTime(2026, 9, 2), Tipo = 1, Descricao = "Nota" }
            },
            new[]
            {
                new DisputaAcaoVM { Id = 1, Descricao = "Ação", Estado = 1, DataLimite = new DateTime(2026, 9, 15) }
            },
            new[]
            {
                new DisputaDocumentoVM { Id = 1, NomeFicheiro = "doc.pdf", Descricao = "Documento", Tamanho = 1024 }
            },
            new ArrendamentoVM
            {
                Id = 4,
                Data_Inicio = new DateTime(2025, 1, 1),
                Data_Fim = new DateTime(2027, 1, 1),
                EnvioCartaRevogacao = true,
                DataEnvioCartaRevogacao = new DateTime(2026, 10, 1),
                RespostaCartaRevogacao = true,
                DataRespostaCartaRevogacao = new DateTime(2026, 10, 5)
            },
            culture);

        Assert.True(pdf.Length > 1000);
        Assert.Equal("%PDF", System.Text.Encoding.ASCII.GetString(pdf, 0, 4));
    }

    [Fact]
    public void GetLabels_UnknownCulture_FallsBackToPortuguese()
    {
        var unknown = LitigationDossierPdfBuilder.GetLabels("xx-YY");
        var pt = LitigationDossierPdfBuilder.GetLabels("pt-PT");

        Assert.Equal(pt["title"], unknown["title"]);
    }

    private static DisputaVM SampleDossier() => new()
    {
        Id = 8,
        Referencia = "LIT-2026-001",
        Id_Fracao = 2,
        Id_Arrendamento = 4,
        Id_Inquilino = 1014,
        Id_Categoria = 1,
        CategoriaDescricao = "Rendas em atraso",
        ImovelDescricao = "Prédio Principal",
        FracaoDescricao = "3.º Direito",
        NomeInquilino = "Inquilino de Teste",
        Motivo = "Rendas em atraso há três meses",
        Notas = "Contacto telefónico sem resposta.",
        DataInicio = new DateTime(2026, 9, 1),
        Estado = 1
    };
}
